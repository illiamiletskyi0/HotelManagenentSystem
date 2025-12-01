using Services.DTOs;

namespace UI
{
    public partial class CleaningEditForm : Form
    {
        public CleaningDto Result { get; private set; } = new CleaningDto();

        public CleaningEditForm()
        {
            InitializeComponent();
            cboStatus.SelectedIndex = 0;
            dtpScheduledTime.Value = DateTime.Now;
            dtpCompletedTime.Value = DateTime.Now;
        }

        public CleaningEditForm(CleaningDto dto) : this()
        {
            if (dto == null) return;
            Result = dto;
            numRoomId.Value = dto.RoomId;
            txtCleaningType.Text = dto.CleaningType;
            dtpScheduledTime.Value = dto.ScheduledTime;
            dtpCompletedTime.Value = dto.CompletedTime ?? DateTime.Now;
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

            if (string.IsNullOrWhiteSpace(txtCleaningType.Text))
            {
                MessageBox.Show("Cleaning type is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Result.RoomId = (int)numRoomId.Value;
            Result.CleaningType = txtCleaningType.Text.Trim();
            Result.ScheduledTime = dtpScheduledTime.Value;
            Result.CompletedTime = dtpCompletedTime.Value;
            Result.Status = cboStatus.SelectedItem?.ToString() ?? string.Empty;

            DialogResult = DialogResult.OK;
        }

        private void BtnCancel_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }
    }
}