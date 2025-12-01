using Services.DTOs;

namespace UI
{
    public partial class ConferenceHallEditForm : Form
    {
        public ConferenceHallDto Result { get; private set; } = new ConferenceHallDto();

        public ConferenceHallEditForm()
        {
            InitializeComponent();
            cboStatus.SelectedIndex = 0;
        }

        public ConferenceHallEditForm(ConferenceHallDto dto) : this()
        {
            if (dto == null) return;
            Result = dto;
            txtHallName.Text = dto.HallName;
            numCapacity.Value = dto.Capacity;
            txtDescription.Text = dto.Description;
            txtEquipment.Text = dto.Equipment;
            numRentalCost.Value = dto.RentalCost;
            cboStatus.SelectedItem = dto.Status ?? cboStatus.Items[0];
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            // Validation
            if (string.IsNullOrWhiteSpace(txtHallName.Text))
            {
                MessageBox.Show("Hall name is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (numCapacity.Value < 1)
            {
                MessageBox.Show("Capacity must be at least 1.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (numRentalCost.Value < 0)
            {
                MessageBox.Show("Rental cost cannot be negative.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Result.HallName = txtHallName.Text.Trim();
            Result.Capacity = (int)numCapacity.Value;
            Result.Description = txtDescription.Text.Trim();
            Result.Equipment = txtEquipment.Text.Trim();
            Result.RentalCost = numRentalCost.Value;
            Result.Status = cboStatus.SelectedItem?.ToString() ?? string.Empty;

            DialogResult = DialogResult.OK;
        }

        private void BtnCancel_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }
    }
}