using Services;
using Services.DTOs;

namespace UI
{
    public partial class CleaningForm : Form
    {
        private readonly CleaningService _cleaningService = new CleaningService();
        private List<CleaningDto> _cleanings = new();

        public CleaningForm()
        {
            InitializeComponent();
            LoadCleanings();
        }

        private void LoadCleanings()
        {
            try
            {
                _cleanings = _cleaningService.GetAll().ToList();
                dgvCleanings.DataSource = new BindingSource { DataSource = _cleanings };
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load cleanings: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnRefresh_Click(object? sender, EventArgs e)
        {
            LoadCleanings();
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            using var edit = new CleaningEditForm();
            if (edit.ShowDialog(this) == DialogResult.OK)
            {
                try
                {
                    _cleaningService.Add(edit.Result);
                    LoadCleanings();
                    MessageBox.Show("Cleaning task added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to add cleaning: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnEdit_Click(object? sender, EventArgs e)
        {
            if (dgvCleanings.CurrentRow?.DataBoundItem is not CleaningDto selected)
            {
                MessageBox.Show("Please select a cleaning task to edit.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var edit = new CleaningEditForm(selected);
            if (edit.ShowDialog(this) == DialogResult.OK)
            {
                try
                {
                    _cleaningService.Update(edit.Result);
                    LoadCleanings();
                    MessageBox.Show("Cleaning task updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to update cleaning: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (dgvCleanings.CurrentRow?.DataBoundItem is not CleaningDto selected)
            {
                MessageBox.Show("Please select a cleaning task to delete.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show($"Delete cleaning task for room {selected.RoomId}? This action cannot be undone.", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result != DialogResult.Yes) return;

            try
            {
                _cleaningService.Delete((int)selected.Id);
                LoadCleanings();
                MessageBox.Show("Cleaning task deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to delete cleaning: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnAssignEmployee_Click(object? sender, EventArgs e)
        {
            if (dgvCleanings.CurrentRow?.DataBoundItem is not CleaningDto selected)
            {
                MessageBox.Show("Please select a cleaning task to assign an employee.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var selectEmployee = new EmployeeSelectionForm();
            if (selectEmployee.ShowDialog(this) == DialogResult.OK)
            {
                try
                {
                    _cleaningService.AssignEmployee((int)selected.Id, selectEmployee.SelectedEmployeeId);
                    LoadCleanings();
                    MessageBox.Show("Employee assigned to cleaning task successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to assign employee: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnUnassignEmployee_Click(object? sender, EventArgs e)
        {
            if (dgvCleanings.CurrentRow?.DataBoundItem is not CleaningDto selected)
            {
                MessageBox.Show("Please select a cleaning task to unassign an employee.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!selected.HousekeeperId.HasValue)
            {
                MessageBox.Show("This cleaning task does not have an assigned employee.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var result = MessageBox.Show($"Unassign employee from cleaning task in room {selected.RoomId}?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result != DialogResult.Yes) return;

            try
            {
                _cleaningService.UnassignEmployee((int)selected.Id);
                LoadCleanings();
                MessageBox.Show("Employee unassigned from cleaning task successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to unassign employee: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvCleanings_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            BtnEdit_Click(sender, EventArgs.Empty);
        }

        private void TxtSearch_TextChanged(object? sender, EventArgs e)
        {
            var query = txtSearch.Text.Trim();
            if (string.IsNullOrEmpty(query))
            {
                dgvCleanings.DataSource = new BindingSource { DataSource = _cleanings };
                return;
            }

            var filtered = _cleanings.Where(c =>
                c.RoomId.ToString().Contains(query, StringComparison.OrdinalIgnoreCase) ||
                (c.Status ?? string.Empty).Contains(query, StringComparison.OrdinalIgnoreCase) ||
                (c.CleaningType ?? string.Empty).Contains(query, StringComparison.OrdinalIgnoreCase)).ToList();

            dgvCleanings.DataSource = new BindingSource { DataSource = filtered };
        }
    }
}