using Services.DTOs;

namespace UI
{
    public partial class RoomEditForm : Form
    {
        public RoomDto Result { get; private set; } = new RoomDto();

        public RoomEditForm()
        {
            InitializeComponent();
            cboStatus.SelectedIndex = 0;
        }

        public RoomEditForm(RoomDto dto) : this()
        {
            if (dto == null) return;
            Result = dto;
            txtRoomNumber.Text = dto.RoomNumber;
            numFloor.Value = dto.Floor;
            txtType.Text = dto.Type;
            numMaxGuests.Value = dto.MaxGuests;
            numPrice.Value = dto.PricePerDay;
            cboStatus.SelectedItem = dto.Status ?? cboStatus.Items[0];
            txtDescription.Text = dto.Description;
            txtCharacteristics.Text = dto.Characteristics;
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtRoomNumber.Text))
            {
                MessageBox.Show("Room number is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Result.RoomNumber = txtRoomNumber.Text.Trim();
            Result.Floor = (int)numFloor.Value;
            Result.Type = txtType.Text.Trim();
            Result.MaxGuests = (int)numMaxGuests.Value;
            Result.PricePerDay = numPrice.Value;
            Result.Status = cboStatus.SelectedItem?.ToString() ?? string.Empty;
            Result.Description = txtDescription.Text.Trim();
            Result.Characteristics = txtCharacteristics.Text.Trim();

            DialogResult = DialogResult.OK;
        }

        private void BtnCancel_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }
    }
}