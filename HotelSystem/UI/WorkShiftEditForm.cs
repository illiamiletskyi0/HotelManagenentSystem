using Services.DTOs;

namespace UI
{
    public partial class WorkShiftEditForm : Form
    {
        public WorkShiftDto Result { get; private set; } = new WorkShiftDto();

        public WorkShiftEditForm()
        {
            InitializeComponent();
            cboShiftType.SelectedIndex = 0;
            cboStatus.SelectedIndex = 0;
            dtpShiftDate.Value = DateTime.Now;
            mtbStartTime.Text = "08:00";
            mtbEndTime.Text = "16:00";
        }

        public WorkShiftEditForm(WorkShiftDto dto) : this()
        {
            if (dto == null) return;
            Result = dto;
            numEmployeeId.Value = dto.EmployeeId;
            dtpShiftDate.Value = dto.ShiftDate;
            cboShiftType.SelectedItem = dto.ShiftType ?? cboShiftType.Items[0];
            mtbStartTime.Text = dto.StartTime.ToString(@"hh\:mm");
            mtbEndTime.Text = dto.EndTime.ToString(@"hh\:mm");
            numFloor.Value = dto.Floor ?? 0;
            cboStatus.SelectedItem = dto.Status ?? cboStatus.Items[0];
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            // Validation
            if (numEmployeeId.Value < 1)
            {
                MessageBox.Show("Please select a valid employee.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!TimeSpan.TryParse(mtbStartTime.Text, out var startTime))
            {
                MessageBox.Show("Please enter a valid start time in HH:mm format.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!TimeSpan.TryParse(mtbEndTime.Text, out var endTime))
            {
                MessageBox.Show("Please enter a valid end time in HH:mm format.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (endTime <= startTime)
            {
                MessageBox.Show("End time must be after start time.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Result.EmployeeId = (int)numEmployeeId.Value;
            Result.ShiftDate = dtpShiftDate.Value;
            Result.ShiftType = cboShiftType.SelectedItem?.ToString() ?? string.Empty;
            Result.StartTime = startTime;
            Result.EndTime = endTime;
            Result.Floor = (int?)numFloor.Value;
            Result.Status = cboStatus.SelectedItem?.ToString() ?? string.Empty;

            DialogResult = DialogResult.OK;
        }

        private void BtnCancel_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }
    }
}