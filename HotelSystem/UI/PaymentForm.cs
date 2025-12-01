using Services;
using Services.DTOs;

namespace UI
{
    public partial class PaymentForm : Form
    {
        private readonly PaymentService _paymentService = new PaymentService();
        private List<PaymentDto> _payments = new();

        public PaymentForm()
        {
            InitializeComponent();
            LoadPayments();
        }

        private void LoadPayments()
        {
            try
            {
                _payments = _paymentService.GetAll().ToList();
                dgvPayments.DataSource = new BindingSource { DataSource = _payments };
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load payments: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnRefresh_Click(object? sender, EventArgs e)
        {
            LoadPayments();
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            using var edit = new PaymentEditForm();
            if (edit.ShowDialog(this) == DialogResult.OK)
            {
                try
                {
                    _paymentService.Add(edit.Result);
                    LoadPayments();
                    MessageBox.Show("Payment added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to add payment: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnEdit_Click(object? sender, EventArgs e)
        {
            if (dgvPayments.CurrentRow?.DataBoundItem is not PaymentDto selected)
            {
                MessageBox.Show("Please select a payment to edit.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var edit = new PaymentEditForm(selected);
            if (edit.ShowDialog(this) == DialogResult.OK)
            {
                try
                {
                    _paymentService.Update(edit.Result);
                    LoadPayments();
                    MessageBox.Show("Payment updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to update payment: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (dgvPayments.CurrentRow?.DataBoundItem is not PaymentDto selected)
            {
                MessageBox.Show("Please select a payment to delete.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show($"Delete payment of {selected.Amount} {selected.Currency}? This action cannot be undone.", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result != DialogResult.Yes) return;

            try
            {
                _paymentService.Delete(selected);
                LoadPayments();
                MessageBox.Show("Payment deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to delete payment: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvPayments_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            BtnEdit_Click(sender, EventArgs.Empty);
        }

        private void TxtSearch_TextChanged(object? sender, EventArgs e)
        {
            var query = txtSearch.Text.Trim();
            if (string.IsNullOrEmpty(query))
            {
                dgvPayments.DataSource = new BindingSource { DataSource = _payments };
                return;
            }

            var filtered = _payments.Where(p =>
                p.GuestId.ToString().Contains(query, StringComparison.OrdinalIgnoreCase) ||
                p.ReservationId.ToString().Contains(query, StringComparison.OrdinalIgnoreCase) ||
                (p.OperationType ?? string.Empty).Contains(query, StringComparison.OrdinalIgnoreCase) ||
                (p.PaymentMethod ?? string.Empty).Contains(query, StringComparison.OrdinalIgnoreCase) ||
                (p.TransactionStatus ?? string.Empty).Contains(query, StringComparison.OrdinalIgnoreCase)).ToList();

            dgvPayments.DataSource = new BindingSource { DataSource = filtered };
        }
    }
}