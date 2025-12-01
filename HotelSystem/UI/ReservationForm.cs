using Services;
using Services.DTOs;

namespace UI
{
    public partial class ReservationForm : Form
    {
        private readonly ReservationService _reservationService = new ReservationService();
        private List<ReservationDto> _reservations = new();

        public ReservationForm()
        {
            InitializeComponent();
            LoadReservations();
        }

        private void LoadReservations()
        {
            try
            {
                _reservations = _reservationService.GetAll().ToList();
                dgvReservations.DataSource = new BindingSource { DataSource = _reservations };
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load reservations: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnRefresh_Click(object? sender, EventArgs e)
        {
            LoadReservations();
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            using var edit = new ReservationEditForm();
            if (edit.ShowDialog(this) == DialogResult.OK)
            {
                try
                {
                    _reservationService.Add(edit.Result);
                    LoadReservations();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to add reservation: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnEdit_Click(object? sender, EventArgs e)
        {
            if (dgvReservations.CurrentRow?.DataBoundItem is not ReservationDto selected) return;

            using var edit = new ReservationEditForm(selected);
            if (edit.ShowDialog(this) == DialogResult.OK)
            {
                try
                {
                    _reservationService.Update(edit.Result);
                    LoadReservations();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to update reservation: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (dgvReservations.CurrentRow?.DataBoundItem is not ReservationDto selected) return;

            var result = MessageBox.Show($"Delete reservation for guest {selected.GuestId}?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result != DialogResult.Yes) return;

            try
            {
                _reservationService.Delete(selected);
                LoadReservations();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to delete reservation: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvReservations_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            BtnEdit_Click(sender, EventArgs.Empty);
        }

        private void TxtSearch_TextChanged(object? sender, EventArgs e)
        {
            var query = txtSearch.Text.Trim();
            if (string.IsNullOrEmpty(query))
            {
                dgvReservations.DataSource = new BindingSource { DataSource = _reservations };
                return;
            }

            var filtered = _reservations.Where(r =>
                r.GuestId.ToString().Contains(query, StringComparison.OrdinalIgnoreCase) ||
                r.RoomId.ToString().Contains(query, StringComparison.OrdinalIgnoreCase) ||
                r.Status.Contains(query, StringComparison.OrdinalIgnoreCase)).ToList();

            dgvReservations.DataSource = new BindingSource { DataSource = filtered };
        }
    }
}