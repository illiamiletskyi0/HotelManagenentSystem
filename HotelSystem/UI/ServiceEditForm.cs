using Services.DTOs;

namespace UI
{
    public partial class ServiceEditForm : Form
    {
        public ServiceDto Result { get; private set; } = new ServiceDto();

        public ServiceEditForm()
        {
            InitializeComponent();
            cboStatus.SelectedIndex = 0;
        }

        public ServiceEditForm(ServiceDto dto) : this()
        {
            if (dto == null) return;
            Result = dto;
            txtName.Text = dto.Name;
            txtDescription.Text = dto.Description;
            txtExecutionTime.Text = dto.ExecutionTime;
            cboStatus.SelectedItem = dto.Status ?? cboStatus.Items[0];
            numPrice.Value = dto.Price;
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            // Validation
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Service name is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (numPrice.Value <= 0)
            {
                MessageBox.Show("Price must be greater than 0.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Result.Name = txtName.Text.Trim();
            Result.Description = txtDescription.Text.Trim();
            Result.ExecutionTime = txtExecutionTime.Text.Trim();
            Result.Status = cboStatus.SelectedItem?.ToString() ?? string.Empty;
            Result.Price = numPrice.Value;

            DialogResult = DialogResult.OK;
        }

        private void BtnCancel_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }
    }
}