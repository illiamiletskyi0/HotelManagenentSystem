using Services;
using Services.DTOs;

namespace UI
{
    public partial class MaintenanceRequestForm : Form
    {
        private readonly MaintenanceRequestService _maintenanceRequestService = new MaintenanceRequestService();
        private List<MaintenanceRequestDto> _maintenanceRequests = new();

        public MaintenanceRequestForm()
        {
            InitializeComponent();
            LoadMaintenanceRequests();
        }

        private void LoadMaintenanceRequests()
        {
            try
            {
                _maintenanceRequests = _maintenanceRequestService.GetAll().ToList();
                dgvMaintenanceRequests.DataSource = new BindingSource { DataSource = _maintenanceRequests };
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load maintenance requests: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnRefresh_Click(object? sender, EventArgs e)
        {
            LoadMaintenanceRequests();
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            using var edit = new MaintenanceRequestEditForm();
            if (edit.ShowDialog(this) == DialogResult.OK)
            {
                try
                {
                    _maintenanceRequestService.Add(edit.Result);
                    LoadMaintenanceRequests();
                    MessageBox.Show("Maintenance request added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to add maintenance request: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnEdit_Click(object? sender, EventArgs e)
        {
            if (dgvMaintenanceRequests.CurrentRow?.DataBoundItem is not MaintenanceRequestDto selected)
            {
                MessageBox.Show("Please select a maintenance request to edit.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var edit = new MaintenanceRequestEditForm(selected);
            if (edit.ShowDialog(this) == DialogResult.OK)
            {
                try
                {
                    _maintenanceRequestService.Update(edit.Result);
                    LoadMaintenanceRequests();
                    MessageBox.Show("Maintenance request updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to update maintenance request: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (dgvMaintenanceRequests.CurrentRow?.DataBoundItem is not MaintenanceRequestDto selected)
            {
                MessageBox.Show("Please select a maintenance request to delete.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show($"Delete maintenance request for room {selected.RoomId}? This action cannot be undone.", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result != DialogResult.Yes) return;

            try
            {
                _maintenanceRequestService.Delete((int)selected.Id);
                LoadMaintenanceRequests();
                MessageBox.Show("Maintenance request deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to delete maintenance request: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnAssignTechnician_Click(object? sender, EventArgs e)
        {
            if (dgvMaintenanceRequests.CurrentRow?.DataBoundItem is not MaintenanceRequestDto selected)
            {
                MessageBox.Show("Please select a maintenance request to assign a technician.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var selectEmployee = new EmployeeSelectionForm();
            if (selectEmployee.ShowDialog(this) == DialogResult.OK)
            {
                try
                {
                    _maintenanceRequestService.AssignTechnician((int)selected.Id, selectEmployee.SelectedEmployeeId);
                    LoadMaintenanceRequests();
                    MessageBox.Show("Technician assigned successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to assign technician: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnUnassignTechnician_Click(object? sender, EventArgs e)
        {
            if (dgvMaintenanceRequests.CurrentRow?.DataBoundItem is not MaintenanceRequestDto selected)
            {
                MessageBox.Show("Please select a maintenance request to unassign a technician.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!selected.TechnicianId.HasValue)
            {
                MessageBox.Show("This maintenance request does not have an assigned technician.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var result = MessageBox.Show($"Unassign technician from maintenance request?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result != DialogResult.Yes) return;

            try
            {
                _maintenanceRequestService.UnassignTechnician((int)selected.Id);
                LoadMaintenanceRequests();
                MessageBox.Show("Technician unassigned successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to unassign technician: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnAssignGuest_Click(object? sender, EventArgs e)
        {
            if (dgvMaintenanceRequests.CurrentRow?.DataBoundItem is not MaintenanceRequestDto selected)
            {
                MessageBox.Show("Please select a maintenance request to assign a guest.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var selectGuest = new GuestSelectionForm();
            if (selectGuest.ShowDialog(this) == DialogResult.OK)
            {
                try
                {
                    _maintenanceRequestService.AssignGuest((int)selected.Id, selectGuest.SelectedGuestId);
                    LoadMaintenanceRequests();
                    MessageBox.Show("Guest assigned successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to assign guest: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnUnassignGuest_Click(object? sender, EventArgs e)
        {
            if (dgvMaintenanceRequests.CurrentRow?.DataBoundItem is not MaintenanceRequestDto selected)
            {
                MessageBox.Show("Please select a maintenance request to unassign a guest.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!selected.GuestId.HasValue)
            {
                MessageBox.Show("This maintenance request does not have an assigned guest.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var result = MessageBox.Show($"Unassign guest from maintenance request?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result != DialogResult.Yes) return;

            try
            {
                _maintenanceRequestService.UnassignGuest((int)selected.Id);
                LoadMaintenanceRequests();
                MessageBox.Show("Guest unassigned successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to unassign guest: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvMaintenanceRequests_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            BtnEdit_Click(sender, EventArgs.Empty);
        }

        private void TxtSearch_TextChanged(object? sender, EventArgs e)
        {
            var query = txtSearch.Text.Trim();
            if (string.IsNullOrEmpty(query))
            {
                dgvMaintenanceRequests.DataSource = new BindingSource { DataSource = _maintenanceRequests };
                return;
            }

            var filtered = _maintenanceRequests.Where(mr =>
                mr.RoomId.ToString().Contains(query, StringComparison.OrdinalIgnoreCase) ||
                (mr.Priority ?? string.Empty).Contains(query, StringComparison.OrdinalIgnoreCase) ||
                (mr.Status ?? string.Empty).Contains(query, StringComparison.OrdinalIgnoreCase)).ToList();

            dgvMaintenanceRequests.DataSource = new BindingSource { DataSource = filtered };
        }
    }
}