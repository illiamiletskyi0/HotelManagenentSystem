using Services;
using Services.DTOs;

namespace UI
{
    public partial class GuestAssignmentForm : Form
    {
        private readonly GuestService _guestService = new GuestService();
        private KeyCardDto _keyCard;
        private List<GuestDto> _allGuests = new();

        public int? SelectedGuestId { get; private set; }

        public GuestAssignmentForm(KeyCardDto keyCard)
        {
            InitializeComponent();
            _keyCard = keyCard;
            txtKeyCard.Text = keyCard.CardCode;
            SelectedGuestId = keyCard.GuestId;
            LoadGuests();
        }

        private void LoadGuests()
        {
            try
            {
                _allGuests = _guestService.GetAll().ToList();
                RefreshGuestGrid(_allGuests);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load guests: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefreshGuestGrid(List<GuestDto> guests)
        {
            dgvGuests.DataSource = null;
            dgvGuests.DataSource = new BindingSource { DataSource = guests };
        }

        private void TxtSearch_TextChanged(object? sender, EventArgs e)
        {
            var query = txtSearch.Text.Trim();
            if (string.IsNullOrEmpty(query))
            {
                RefreshGuestGrid(_allGuests);
                return;
            }

            var filtered = _allGuests.Where(g =>
                g.FirstName.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                g.LastName.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                (g.Email ?? string.Empty).Contains(query, StringComparison.OrdinalIgnoreCase) ||
                (g.PhoneNumber ?? string.Empty).Contains(query, StringComparison.OrdinalIgnoreCase)).ToList();

            RefreshGuestGrid(filtered);
        }

        private void BtnAssign_Click(object? sender, EventArgs e)
        {
            if (dgvGuests.CurrentRow?.DataBoundItem is not GuestDto selected)
            {
                MessageBox.Show("Please select a guest to assign.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SelectedGuestId = selected.Id;
            DialogResult = DialogResult.OK;
        }

        private void BtnClearAssignment_Click(object? sender, EventArgs e)
        {
            var result = MessageBox.Show("Clear guest assignment from this key card?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result != DialogResult.Yes) return;

            SelectedGuestId = null;
            DialogResult = DialogResult.OK;
        }
    }
}