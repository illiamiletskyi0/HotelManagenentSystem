using Data.Models;
using Services;
using Services.DTOs;

namespace UI
{
    public partial class KeyCardForm : Form
    {
        private readonly KeyCardService _keyCardService = new KeyCardService();
        private List<KeyCardDto> _keyCards = new();

        public KeyCardForm()
        {
            InitializeComponent();
            LoadKeyCards();
        }

        private void LoadKeyCards()
        {
            try
            {
                _keyCards = _keyCardService.GetAll().ToList();
                dgvKeyCards.DataSource = new BindingSource { DataSource = _keyCards };
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load key cards: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnRefresh_Click(object? sender, EventArgs e)
        {
            LoadKeyCards();
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            using var edit = new KeyCardEditForm();
            if (edit.ShowDialog(this) == DialogResult.OK)
            {
                try
                {
                    _keyCardService.Add(edit.Result);
                    LoadKeyCards();
                    MessageBox.Show("Key card added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to add key card: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnEdit_Click(object? sender, EventArgs e)
        {
            if (dgvKeyCards.CurrentRow?.DataBoundItem is not KeyCardDto selected)
            {
                MessageBox.Show("Please select a key card to edit.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var edit = new KeyCardEditForm(selected);
            if (edit.ShowDialog(this) == DialogResult.OK)
            {
                try
                {
                    _keyCardService.Update(edit.Result);
                    LoadKeyCards();
                    MessageBox.Show("Key card updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to update key card: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (dgvKeyCards.CurrentRow?.DataBoundItem is not KeyCardDto selected)
            {
                MessageBox.Show("Please select a key card to delete.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show($"Delete card {selected.CardCode}? This action cannot be undone.", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result != DialogResult.Yes) return;

            try
            {
                _keyCardService.Delete((int)selected.Id);
                LoadKeyCards();
                MessageBox.Show("Key card deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to delete key card: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnAssignGuest_Click(object? sender, EventArgs e)
        {
            if (dgvKeyCards.CurrentRow?.DataBoundItem is not KeyCardDto selected)
            {
                MessageBox.Show("Please select a key card to assign a guest.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var assignGuest = new GuestAssignmentForm(selected);
            if (assignGuest.ShowDialog(this) == DialogResult.OK)
            {
                try
                {
                    if (assignGuest.SelectedGuestId.HasValue)
                    {
                        _keyCardService.AssignGuest((int)selected.Id, assignGuest.SelectedGuestId.Value);
                        LoadKeyCards();
                        MessageBox.Show("Guest assigned to key card successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to assign guest: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnUnassignGuest_Click(object? sender, EventArgs e)
        {
            if (dgvKeyCards.CurrentRow?.DataBoundItem is not KeyCardDto selected)
            {
                MessageBox.Show("Please select a key card to unassign.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!selected.GuestId.HasValue)
            {
                MessageBox.Show("This key card does not have an assigned guest.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var result = MessageBox.Show($"Unassign guest from card {selected.CardCode}?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result != DialogResult.Yes) return;

            try
            {
                _keyCardService.UnassignGuest((int)selected.Id);
                LoadKeyCards();
                MessageBox.Show("Guest unassigned from key card successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to unassign guest: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvKeyCards_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            BtnEdit_Click(sender, EventArgs.Empty);
        }

        private void DgvKeyCards_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {   
            if (dgvKeyCards.Columns[e.ColumnIndex].DataPropertyName == "GuestId")
            {
                if (e.Value == null || (e.Value is int intValue && intValue == 0))
                {
                    e.Value = "-";
                    e.FormattingApplied = true;
                }
            }
        }

        private void TxtSearch_TextChanged(object? sender, EventArgs e)
        {
            var query = txtSearch.Text.Trim();
            if (string.IsNullOrEmpty(query))
            {
                dgvKeyCards.DataSource = new BindingSource { DataSource = _keyCards };
                return;
            }

            var filtered = _keyCards.Where(k =>
                k.CardCode.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                k.RoomId.ToString().Contains(query, StringComparison.OrdinalIgnoreCase) ||
                (k.GuestId?.ToString() ?? string.Empty).Contains(query, StringComparison.OrdinalIgnoreCase) ||
                (k.Status ?? string.Empty).Contains(query, StringComparison.OrdinalIgnoreCase)).ToList();

            dgvKeyCards.DataSource = new BindingSource { DataSource = filtered };
        }
    }
}