using Services.DTOs;

namespace UI
{
    public partial class MaintenanceRequestEditForm : Form
    {
        public MaintenanceRequestDto Result { get; private set; } = new MaintenanceRequestDto();

        public MaintenanceRequestEditForm()
        {
            InitializeComponent();
            cboPriority.SelectedIndex = 1;
            cboStatus.SelectedIndex = 0;
        }

        public MaintenanceRequestEditForm(MaintenanceRequestDto dto) : this()
        {
            if (dto == null) return;
            Result = dto;
            numRoomId.Value = dto.RoomId;
            txtProblemDescription.Text = dto.ProblemDescription;
            cboPriority.SelectedItem = dto.Priority ?? cboPriority.Items[0];
            cboStatus.SelectedItem = dto.Status ?? cboStatus.Items[0];
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            // Validation
            if (numRoomId.Value < 1)
            {
                MessageBox.Show("Please select a valid room.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtProblemDescription.Text))
            {
                MessageBox.Show("Problem description is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Result.RoomId = (int)numRoomId.Value;
            Result.ProblemDescription = txtProblemDescription.Text.Trim();
            Result.Priority = cboPriority.SelectedItem?.ToString() ?? string.Empty;
            Result.Status = cboStatus.SelectedItem?.ToString() ?? string.Empty;
            Result.CreatedTime = DateTime.Now;

            DialogResult = DialogResult.OK;
        }

        private void BtnCancel_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }
    }
}