using Services;
using Services.DTOs;
using Data.Models;
using ReservationService = Services.ReservationService;

namespace UI
{
    public partial class ReservationEditForm : Form
    {
        public ReservationDto Result { get; private set; } = new ReservationDto();
        private readonly ReservationService _reservationService = new ReservationService();
        private readonly ServiceService _serviceService = new ServiceService();
        private List<ServiceDisplayModel> _selectedServices = new();
        private int? _reservationId;

        public class ServiceDisplayModel
        {
            public int ServiceId { get; set; }
            public string Name { get; set; } = string.Empty;
            public decimal Price { get; set; }
            public int Quantity { get; set; }
        }

        public ReservationEditForm()
        {
            InitializeComponent();
            InitializeDefaults();
        }

        public ReservationEditForm(ReservationDto dto) : this()
        {
            if (dto == null) return;
            Result = dto;
            _reservationId = dto.Id;
            numGuestId.Value = dto.GuestId;
            numRoomId.Value = dto.RoomId;
            dtpCheckInDate.Value = dto.CheckInDate;
            dtpCheckOutDate.Value = dto.CheckOutDate;
            numGuestCount.Value = dto.GuestCount;
            cboTariffType.SelectedItem = dto.TariffType ?? cboTariffType.Items[0];
            cboStatus.SelectedItem = dto.Status ?? cboStatus.Items[0];
            txtSpecialRequests.Text = dto.SpecialRequests;
            cboBookingSource.SelectedItem = dto.BookingSource ?? cboBookingSource.Items[0];

            LoadReservationServices();
        }

        private void InitializeDefaults()
        {
            dtpCheckInDate.Value = DateTime.Now;
            dtpCheckOutDate.Value = DateTime.Now.AddDays(1);
            numGuestCount.Value = 1;
            cboTariffType.SelectedIndex = 0;
            cboStatus.SelectedIndex = 0;
            cboBookingSource.SelectedIndex = 0;
        }

        private void LoadReservationServices()
        {
            if (_reservationId == null) return;

            try
            {
                var services = _reservationService.GetServicesByReservation(_reservationId.Value);
                _selectedServices.Clear();
                foreach (var service in services)
                {
                    _selectedServices.Add(new ServiceDisplayModel
                    {
                        ServiceId = service.Id,
                        Name = service.Name,
                        Price = service.Price,
                        Quantity = 1
                    });
                }
                RefreshServiceGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load services: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefreshServiceGrid()
        {
            dgvServices.DataSource = null;
            dgvServices.DataSource = new BindingSource { DataSource = _selectedServices };
        }

        private void BtnAddService_Click(object? sender, EventArgs e)
        {
            using var serviceSelect = new ServiceSelectionForm(_selectedServices);
            if (serviceSelect.ShowDialog(this) == DialogResult.OK)
            {
                RefreshServiceGrid();
            }
        }

        private void BtnRemoveService_Click(object? sender, EventArgs e)
        {
            if (dgvServices.CurrentRow?.DataBoundItem is not ServiceDisplayModel selected) return;

            var result = MessageBox.Show($"Remove service '{selected.Name}'?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result != DialogResult.Yes) return;

            _selectedServices.Remove(selected);
            RefreshServiceGrid();
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            if (numGuestId.Value < 1)
            {
                MessageBox.Show("Please select a valid guest.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (numRoomId.Value < 1)
            {
                MessageBox.Show("Please select a valid room.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dtpCheckOutDate.Value <= dtpCheckInDate.Value)
            {
                MessageBox.Show("Check-out date must be after check-in date.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Result.GuestId = (int)numGuestId.Value;
            Result.RoomId = (int)numRoomId.Value;
            Result.CheckInDate = dtpCheckInDate.Value;
            Result.CheckOutDate = dtpCheckOutDate.Value;
            Result.GuestCount = (int)numGuestCount.Value;
            Result.TariffType = cboTariffType.SelectedItem?.ToString() ?? string.Empty;
            Result.Status = cboStatus.SelectedItem?.ToString() ?? string.Empty;
            Result.SpecialRequests = txtSpecialRequests.Text.Trim();
            Result.BookingSource = cboBookingSource.SelectedItem?.ToString() ?? string.Empty;

            if (_reservationId != null)
            {
                try
                {
                    SaveReservationServices();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to save services: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            DialogResult = DialogResult.OK;
        }

        private void SaveReservationServices()
        {
            if (_reservationId == null) return;

            var existingServices = _reservationService.GetServicesByReservation(_reservationId.Value).ToList();

            foreach (var service in existingServices)
            {
                if (!_selectedServices.Any(s => s.ServiceId == service.Id))
                {
                    _reservationService.RemoveServiceFromReservation(_reservationId.Value, service.Id);
                }
            }

            foreach (var service in _selectedServices)
            {
                if (!existingServices.Any(s => s.Id == service.ServiceId))
                {
                    _reservationService.AddServiceToReservation(_reservationId.Value, service.ServiceId, service.Quantity);
                }
            }
        }

        private void BtnCancel_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }
    }
}