using Services;
using Services.DTOs;

namespace UI
{
    public partial class GuestForm : Form
    {
        private readonly GuestService _guestService = new GuestService();
        private List<GuestDto> _guests = new();

        public GuestForm()
        {
            InitializeComponent();
            LoadGuests();
        }

        private void LoadGuests()
        {
            try
            {
                _guests = _guestService.GetAll().ToList();
                dgvGuests.DataSource = new BindingSource { DataSource = _guests };
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load guests: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnRefresh_Click(object? sender, EventArgs e)
        {
            LoadGuests();
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            using var edit = new GuestEditForm();
            if (edit.ShowDialog(this) == DialogResult.OK)
            {
                try
                {
                    _guestService.Add(edit.Result);
                    LoadGuests();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to add guest: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnEdit_Click(object? sender, EventArgs e)
        {
            if (dgvGuests.CurrentRow?.DataBoundItem is not GuestDto selected) return;

            using var edit = new GuestEditForm(selected);
            if (edit.ShowDialog(this) == DialogResult.OK)
            {
                try
                {
                    _guestService.Update(edit.Result);
                    LoadGuests();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to update guest: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (dgvGuests.CurrentRow?.DataBoundItem is not GuestDto selected) return;

            var result = MessageBox.Show($"Delete guest {selected.FirstName} {selected.LastName}?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result != DialogResult.Yes) return;

            try
            {
                _guestService.Delete((int)selected.Id);
                LoadGuests();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to delete guest: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvGuests_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            BtnEdit_Click(sender, EventArgs.Empty);
        }

        private void TxtSearch_TextChanged(object? sender, EventArgs e)
        {
            var query = txtSearch.Text.Trim();
            if (string.IsNullOrEmpty(query))
            {
                dgvGuests.DataSource = new BindingSource { DataSource = _guests };
                return;
            }

            var filtered = _guests.Where(g =>
                g.FirstName.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                g.LastName.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                (g.Email ?? string.Empty).Contains(query, StringComparison.OrdinalIgnoreCase)).ToList();

            dgvGuests.DataSource = new BindingSource { DataSource = filtered };
        }
    }
}