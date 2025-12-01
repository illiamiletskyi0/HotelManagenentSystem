using Services;
using Services.DTOs;

namespace UI
{
    public partial class EmployeeSelectionForm : Form
    {
        private readonly EmployeeService _employeeService = new EmployeeService();
        private List<EmployeeDto> _allEmployees = new();

        public int SelectedEmployeeId { get; private set; }

        public EmployeeSelectionForm()
        {
            InitializeComponent();
            LoadEmployees();
        }

        private void LoadEmployees()
        {
            try
            {
                _allEmployees = _employeeService.GetAll().ToList();
                RefreshEmployeesGrid(_allEmployees);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load employees: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefreshEmployeesGrid(List<EmployeeDto> employees)
        {
            dgvEmployees.DataSource = null;
            dgvEmployees.DataSource = new BindingSource { DataSource = employees };
        }

        private void TxtSearch_TextChanged(object? sender, EventArgs e)
        {
            var query = txtSearch.Text.Trim();
            if (string.IsNullOrEmpty(query))
            {
                RefreshEmployeesGrid(_allEmployees);
                return;
            }

            var filtered = _allEmployees.Where(e =>
                e.FirstName.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                e.LastName.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                (e.Position ?? string.Empty).Contains(query, StringComparison.OrdinalIgnoreCase)).ToList();

            RefreshEmployeesGrid(filtered);
        }

        private void BtnSelect_Click(object? sender, EventArgs e)
        {
            if (dgvEmployees.CurrentRow?.DataBoundItem is not EmployeeDto selected)
            {
                MessageBox.Show("Please select an employee.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SelectedEmployeeId = (int)selected.Id;
            DialogResult = DialogResult.OK;
        }
    }
}