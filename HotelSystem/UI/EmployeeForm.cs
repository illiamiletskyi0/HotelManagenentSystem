using Services;
using Services.DTOs;

namespace UI
{
    public partial class EmployeeForm : Form
    {
        private readonly EmployeeService _employeeService = new EmployeeService();
        private List<EmployeeDto> _employees = new();

        public EmployeeForm()
        {
            InitializeComponent();
            LoadEmployees();
        }

        private void LoadEmployees()
        {
            try
            {
                _employees = _employeeService.GetAll().ToList();
                dgvEmployees.DataSource = new BindingSource { DataSource = _employees };
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load employees: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnRefresh_Click(object? sender, EventArgs e)
        {
            LoadEmployees();
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            using var edit = new EmployeeEditForm();
            if (edit.ShowDialog(this) == DialogResult.OK)
            {
                try
                {
                    _employeeService.Add(edit.Result);
                    LoadEmployees();
                    MessageBox.Show("Employee added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to add employee: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnEdit_Click(object? sender, EventArgs e)
        {
            if (dgvEmployees.CurrentRow?.DataBoundItem is not EmployeeDto selected)
            {
                MessageBox.Show("Please select an employee to edit.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var edit = new EmployeeEditForm(selected);
            if (edit.ShowDialog(this) == DialogResult.OK)
            {
                try
                {
                    _employeeService.Update(edit.Result);
                    LoadEmployees();
                    MessageBox.Show("Employee updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to update employee: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (dgvEmployees.CurrentRow?.DataBoundItem is not EmployeeDto selected)
            {
                MessageBox.Show("Please select an employee to delete.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show($"Delete employee '{selected.FirstName} {selected.LastName}'? This action cannot be undone.", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result != DialogResult.Yes) return;

            try
            {
                _employeeService.Delete((int)selected.Id);
                LoadEmployees();
                MessageBox.Show("Employee deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to delete employee: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvEmployees_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            BtnEdit_Click(sender, EventArgs.Empty);
        }

        private void TxtSearch_TextChanged(object? sender, EventArgs e)
        {
            var query = txtSearch.Text.Trim();
            if (string.IsNullOrEmpty(query))
            {
                dgvEmployees.DataSource = new BindingSource { DataSource = _employees };
                return;
            }

            var filtered = _employees.Where(e =>
                e.FirstName.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                e.LastName.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                (e.Email ?? string.Empty).Contains(query, StringComparison.OrdinalIgnoreCase) ||
                (e.Position ?? string.Empty).Contains(query, StringComparison.OrdinalIgnoreCase)).ToList();

            dgvEmployees.DataSource = new BindingSource { DataSource = filtered };
        }
    }
}