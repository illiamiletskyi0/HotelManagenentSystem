using Services;
using Services.DTOs;

namespace UI
{
    public partial class ServiceForm : Form
    {
        private readonly ServiceService _serviceService = new ServiceService();
        private List<ServiceDto> _services = new();

        public ServiceForm()
        {
            InitializeComponent();
            LoadServices();
        }

        private void LoadServices()
        {
            try
            {
                _services = _serviceService.GetAll().ToList();
                dgvServices.DataSource = new BindingSource { DataSource = _services };
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load services: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnRefresh_Click(object? sender, EventArgs e)
        {
            LoadServices();
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            using var edit = new ServiceEditForm();
            if (edit.ShowDialog(this) == DialogResult.OK)
            {
                try
                {
                    _serviceService.Add(edit.Result);
                    LoadServices();
                    MessageBox.Show("Service added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to add service: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnEdit_Click(object? sender, EventArgs e)
        {
            if (dgvServices.CurrentRow?.DataBoundItem is not ServiceDto selected)
            {
                MessageBox.Show("Please select a service to edit.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var edit = new ServiceEditForm(selected);
            if (edit.ShowDialog(this) == DialogResult.OK)
            {
                try
                {
                    _serviceService.Update(edit.Result);
                    LoadServices();
                    MessageBox.Show("Service updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to update service: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (dgvServices.CurrentRow?.DataBoundItem is not ServiceDto selected)
            {
                MessageBox.Show("Please select a service to delete.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show($"Delete service '{selected.Name}'? This action cannot be undone.", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result != DialogResult.Yes) return;

            try
            {
                _serviceService.Delete((int)selected.Id);
                LoadServices();
                MessageBox.Show("Service deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to delete service: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvServices_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            BtnEdit_Click(sender, EventArgs.Empty);
        }

        private void TxtSearch_TextChanged(object? sender, EventArgs e)
        {
            var query = txtSearch.Text.Trim();
            if (string.IsNullOrEmpty(query))
            {
                dgvServices.DataSource = new BindingSource { DataSource = _services };
                return;
            }

            var filtered = _services.Where(s =>
                s.Name.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                (s.Description ?? string.Empty).Contains(query, StringComparison.OrdinalIgnoreCase) ||
                (s.Status ?? string.Empty).Contains(query, StringComparison.OrdinalIgnoreCase)).ToList();

            dgvServices.DataSource = new BindingSource { DataSource = filtered };
        }
    }
}