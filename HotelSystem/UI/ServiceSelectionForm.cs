using Services;
using Services.DTOs;

namespace UI
{
    public partial class ServiceSelectionForm : Form
    {
        private readonly ServiceService _serviceService = new ServiceService();
        private List<ServiceDto> _availableServices = new();
        private List<ReservationEditForm.ServiceDisplayModel> _selectedServices;

        public ServiceSelectionForm(List<ReservationEditForm.ServiceDisplayModel> selectedServices)
        {
            InitializeComponent();
            _selectedServices = selectedServices;
            LoadAvailableServices();
        }

        private void LoadAvailableServices()
        {
            try
            {
                var services = _serviceService.GetAll().ToList();
                _availableServices = services.Cast<ServiceDto>().ToList();
                dgvAvailableServices.DataSource = new BindingSource { DataSource = _availableServices };
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load services: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            if (dgvAvailableServices.CurrentRow?.DataBoundItem is not ServiceDto selected) return;

            if (_selectedServices.Any(s => s.ServiceId == selected.Id))
            {
                MessageBox.Show("This service is already added.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var displayModel = new ReservationEditForm.ServiceDisplayModel
            {
                ServiceId = selected.Id.Value,
                Name = selected.Name,
                Price = selected.Price,
                Quantity = (int)numQuantity.Value
            };

            _selectedServices.Add(displayModel);
            DialogResult = DialogResult.OK;
        }
    }
}