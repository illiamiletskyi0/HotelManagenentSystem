using Services.DTOs;

namespace UI
{
    public partial class AssignConferenceHallForm : Form
    {
        public int? SelectedConferenceHallId { get; private set; }

        public AssignConferenceHallForm()
        {
            InitializeComponent();
        }

        public AssignConferenceHallForm(List<ConferenceHallDto> availableHalls) : this()
        {
            LoadConferenceHalls(availableHalls);
        }

        private void LoadConferenceHalls(List<ConferenceHallDto> halls)
        {
            cboConferenceHall.DataSource = halls;
            cboConferenceHall.DisplayMember = "HallName";
            cboConferenceHall.ValueMember = "Id";

            if (halls.Count > 0)
            {
                cboConferenceHall.SelectedIndex = 0;
            }
        }

        private void BtnOk_Click(object? sender, EventArgs e)
        {
            if (cboConferenceHall.SelectedValue is int hallId)
            {
                SelectedConferenceHallId = hallId;
                DialogResult = DialogResult.OK;
            }
            else
            {
                MessageBox.Show("Please select a conference hall.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnCancel_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }

        private void CboConferenceHall_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (cboConferenceHall.SelectedItem is ConferenceHallDto hall)
            {
                lblDetails.Text = $"Capacity: {hall.Capacity}\nEquipment: {hall.Equipment}\nCost: {hall.RentalCost:C}";
            }
        }
    }
}