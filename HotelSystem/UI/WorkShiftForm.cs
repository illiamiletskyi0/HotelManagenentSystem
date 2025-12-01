using Services;
using Services.DTOs;

namespace UI
{
    public partial class WorkShiftForm : Form
    {
        private readonly WorkShiftService _workShiftService = new WorkShiftService();
        private List<WorkShiftDto> _workShifts = new();

        public WorkShiftForm()
        {
            InitializeComponent();
            LoadWorkShifts();
        }

        private void LoadWorkShifts()
        {
            try
            {
                _workShifts = _workShiftService.GetAll().ToList();
                dgvWorkShifts.DataSource = new BindingSource { DataSource = FormatWorkShifts(_workShifts) };
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load work shifts: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private List<WorkShiftDto> FormatWorkShifts(List<WorkShiftDto> shifts)
        {
            return shifts.Select(ws => new WorkShiftDto
            {
                Id = ws.Id,
                EmployeeId = ws.EmployeeId,
                ShiftDate = ws.ShiftDate,
                ShiftType = ws.ShiftType,
                StartTime = ws.StartTime,
                EndTime = ws.EndTime,
                Floor = ws.Floor,
                Status = ws.Status
            }).ToList();
        }

        private void BtnRefresh_Click(object? sender, EventArgs e)
        {
            LoadWorkShifts();
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            using var edit = new WorkShiftEditForm();
            if (edit.ShowDialog(this) == DialogResult.OK)
            {
                try
                {
                    _workShiftService.Add(edit.Result);
                    LoadWorkShifts();
                    MessageBox.Show("Work shift added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to add work shift: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private int? GetSelectedIdFromGrid()
        {
            var bound = dgvWorkShifts.CurrentRow?.DataBoundItem as WorkShiftDto;
            if (bound != null) return bound.Id;

            var cell = dgvWorkShifts.CurrentRow?.Cells["colId"].Value;
            if (cell == null || cell == DBNull.Value) return null;

            try
            {
                return Convert.ToInt32(cell);
            }
            catch
            {
                return null;
            }
        }

        private void BtnEdit_Click(object? sender, EventArgs e)
        {
            if (dgvWorkShifts.CurrentRow == null)
            {
                MessageBox.Show("Please select a work shift to edit.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedId = GetSelectedIdFromGrid();
            if (selectedId == null) return;

            var selected = _workShifts.FirstOrDefault(ws => ws.Id == selectedId);
            if (selected == null) return;

            using var edit = new WorkShiftEditForm(selected);
            if (edit.ShowDialog(this) == DialogResult.OK)
            {
                try
                {
                    _workShiftService.Update(edit.Result);
                    LoadWorkShifts();
                    MessageBox.Show("Work shift updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to update work shift: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (dgvWorkShifts.CurrentRow == null)
            {
                MessageBox.Show("Please select a work shift to delete.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedId = (int?)dgvWorkShifts.CurrentRow.Cells["colId"].Value;
            if (selectedId == null) return;

            var selected = _workShifts.FirstOrDefault(ws => ws.Id == selectedId);
            if (selected == null) return;

            var result = MessageBox.Show($"Delete work shift for employee {selected.EmployeeId}? This action cannot be undone.", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result != DialogResult.Yes) return;

            try
            {
                _workShiftService.Delete((int)selected.Id);
                LoadWorkShifts();
                MessageBox.Show("Work shift deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to delete work shift: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvWorkShifts_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            BtnEdit_Click(sender, EventArgs.Empty);
        }

        private void TxtSearch_TextChanged(object? sender, EventArgs e)
        {
            var query = txtSearch.Text.Trim();
            if (string.IsNullOrEmpty(query))
            {
                dgvWorkShifts.DataSource = new BindingSource { DataSource = FormatWorkShifts(_workShifts) };
                return;
            }

            var filtered = _workShifts.Where(ws =>
                ws.EmployeeId.ToString().Contains(query, StringComparison.OrdinalIgnoreCase) ||
                (ws.Floor?.ToString() ?? string.Empty).Contains(query, StringComparison.OrdinalIgnoreCase) ||
                (ws.Status ?? string.Empty).Contains(query, StringComparison.OrdinalIgnoreCase) ||
                (ws.ShiftType ?? string.Empty).Contains(query, StringComparison.OrdinalIgnoreCase) ||
                ws.ShiftDate.ToString("yyyy-MM-dd").Contains(query, StringComparison.OrdinalIgnoreCase)).ToList();

            dgvWorkShifts.DataSource = new BindingSource { DataSource = FormatWorkShifts(filtered) };
        }
    }
}