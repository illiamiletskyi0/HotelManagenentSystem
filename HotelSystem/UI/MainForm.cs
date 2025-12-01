using Services;

namespace UI
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void BtnRooms_Click(object sender, EventArgs e)
        {
            using var frm = new RoomForm();
            frm.ShowDialog(this);
        }

        private void BtnGuests_Click(object sender, EventArgs e)
        {
            using var frm = new GuestForm();
            frm.ShowDialog(this);
        }

        private void BtnReservations_Click(object sender, EventArgs e)
        {
            using var frm = new ReservationForm();
            frm.ShowDialog(this);
        }

        private void BtnEmployees_Click(object sender, EventArgs e)
        {
            using var frm = new EmployeeForm();
            frm.ShowDialog(this);
        }

        private void BtnCleanings_Click(object sender, EventArgs e)
        {
            using var frm = new CleaningForm();
            frm.ShowDialog(this);
        }

        private void BtnMaintenanceRequests_Click(object sender, EventArgs e)
        {
            using var frm = new MaintenanceRequestForm();
            frm.ShowDialog(this);
        }

        private void BtnPayments_Click(object sender, EventArgs e)
        {
            using var frm = new PaymentForm();
            frm.ShowDialog(this);
        }

        private void BtnKeyCards_Click(object sender, EventArgs e)
        {
            using var frm = new KeyCardForm();
            frm.ShowDialog(this);
        }

        private void BtnServices_Click(object sender, EventArgs e)
        {
            using var frm = new ServiceForm();
            frm.ShowDialog(this);
        }

        private void BtnWorkShifts_Click(object sender, EventArgs e)
        {
            using var frm = new WorkShiftForm();
            frm.ShowDialog(this);
        }

        private void BtnGroups_Click(object sender, EventArgs e)
        {
            using var frm = new GroupForm();
            frm.ShowDialog(this);
        }

        private void BtnConferenceHalls_Click(object sender, EventArgs e)
        {
            using var frm = new ConferenceHallForm();
            frm.ShowDialog(this);
        }

        private void BtnExit_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to exit?", "Exit", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}