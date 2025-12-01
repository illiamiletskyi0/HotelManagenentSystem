using Services;
using Services.DTOs;

namespace UI
{
    public partial class GuestSelectionForm : Form
    {
        private readonly GuestService _guestService = new GuestService();
        private List<GuestDto> _allGuests = new();

        public int SelectedGuestId { get; private set; }

        public GuestSelectionForm()
        {
            InitializeComponent();
            LoadGuests();
        }

        private void LoadGuests()
        {
            try
            {
                _allGuests = _guestService.GetAll().ToList();
                RefreshGuestsGrid(_allGuests);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load guests: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefreshGuestsGrid(List<GuestDto> guests)
        {
            dgvGuests.DataSource = null;
            dgvGuests.DataSource = new BindingSource { DataSource = guests };
        }

        private void TxtSearch_TextChanged(object? sender, EventArgs e)
        {
            var query = txtSearch.Text.Trim();
            if (string.IsNullOrEmpty(query))
            {
                RefreshGuestsGrid(_allGuests);
                return;
            }

            var filtered = _allGuests.Where(g =>
                g.FirstName.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                g.LastName.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                (g.Email ?? string.Empty).Contains(query, StringComparison.OrdinalIgnoreCase) ||
                (g.Country ?? string.Empty).Contains(query, StringComparison.OrdinalIgnoreCase)).ToList();

            RefreshGuestsGrid(filtered);
        }

        private void BtnSelect_Click(object? sender, EventArgs e)
        {
            if (dgvGuests.CurrentRow?.DataBoundItem is not GuestDto selected)
            {
                MessageBox.Show("Please select a guest.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SelectedGuestId = (int)selected.Id;
            DialogResult = DialogResult.OK;
        }
    }
}