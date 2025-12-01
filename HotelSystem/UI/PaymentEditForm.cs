using Services.DTOs;

namespace UI
{
    public partial class PaymentEditForm : Form
    {
        public PaymentDto Result { get; private set; } = new PaymentDto();

        public PaymentEditForm()
        {
            InitializeComponent();
            cboOperationType.SelectedIndex = 0;
            cboPaymentMethod.SelectedIndex = 0;
            cboCurrency.SelectedIndex = 0;
            cboTransactionStatus.SelectedIndex = 0;
            dtpTransactionTime.Value = DateTime.Now;
        }

        public PaymentEditForm(PaymentDto dto) : this()
        {
            if (dto == null) return;
            Result = dto;
            numGuestId.Value = dto.GuestId;
            numReservationId.Value = dto.ReservationId;
            cboOperationType.SelectedItem = dto.OperationType ?? cboOperationType.Items[0];
            numAmount.Value = dto.Amount;
            cboPaymentMethod.SelectedItem = dto.PaymentMethod ?? cboPaymentMethod.Items[0];
            cboCurrency.SelectedItem = dto.Currency ?? cboCurrency.Items[0];
            cboTransactionStatus.SelectedItem = dto.TransactionStatus ?? cboTransactionStatus.Items[0];
            dtpTransactionTime.Value = dto.TransactionTime;
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            // Validation
            if (numGuestId.Value < 1)
            {
                MessageBox.Show("Please select a valid guest.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (numReservationId.Value < 1)
            {
                MessageBox.Show("Please select a valid reservation.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (numAmount.Value <= 0)
            {
                MessageBox.Show("Amount must be greater than 0.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Result.GuestId = (int)numGuestId.Value;
            Result.ReservationId = (int)numReservationId.Value;
            Result.OperationType = cboOperationType.SelectedItem?.ToString() ?? string.Empty;
            Result.Amount = numAmount.Value;
            Result.PaymentMethod = cboPaymentMethod.SelectedItem?.ToString() ?? string.Empty;
            Result.Currency = cboCurrency.SelectedItem?.ToString() ?? string.Empty;
            Result.TransactionStatus = cboTransactionStatus.SelectedItem?.ToString() ?? string.Empty;
            Result.TransactionTime = dtpTransactionTime.Value;

            DialogResult = DialogResult.OK;
        }

        private void BtnCancel_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }
    }
}