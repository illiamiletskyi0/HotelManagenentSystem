using Services.DTOs;

namespace UI
{
    public partial class KeyCardEditForm : Form
    {
        public KeyCardDto Result { get; private set; } = new KeyCardDto();

        public KeyCardEditForm()
        {
            InitializeComponent();
            cboStatus.SelectedIndex = 0;
            dtpActivationDate.Value = DateTime.Now;
            dtpExpiryDate.Value = DateTime.Now.AddMonths(1);
        }

        public KeyCardEditForm(KeyCardDto dto) : this()
        {
            if (dto == null) return;
            Result = dto;
            txtCardCode.Text = dto.CardCode;
            numRoomId.Value = dto.RoomId;
            numGuestId.Value = dto.GuestId ?? 0;
            cboStatus.SelectedItem = dto.Status ?? cboStatus.Items[0];
            dtpActivationDate.Value = dto.ActivationDate;
            dtpExpiryDate.Value = dto.ExpiryDate;
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            // validation
            if (string.IsNullOrWhiteSpace(txtCardCode.Text))
            {
                MessageBox.Show("Card code is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (numRoomId.Value < 1)
            {
                MessageBox.Show("Please select a valid room.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dtpExpiryDate.Value <= dtpActivationDate.Value)
            {
                MessageBox.Show("Expiry date must be after activation date.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Result.CardCode = txtCardCode.Text.Trim();
            Result.RoomId = (int)numRoomId.Value;
            Result.GuestId = numGuestId.Value > 0 ? (int)numGuestId.Value : null;
            Result.Status = cboStatus.SelectedItem?.ToString() ?? string.Empty;
            Result.ActivationDate = dtpActivationDate.Value;
            Result.ExpiryDate = dtpExpiryDate.Value;

            DialogResult = DialogResult.OK;
        }

        private void BtnCancel_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }
    }
}