using Services.DTOs;

namespace UI
{
    public partial class GroupEditForm : Form
    {
        public GroupDto Result { get; private set; } = new GroupDto();
        private List<ConferenceHallDto> _conferenceHalls = new();
        private List<GuestDto> _guests = new();

        public GroupEditForm()
        {
            InitializeComponent();
            cboStatus.SelectedIndex = 0;
            dtpEventStartTime.Value = DateTime.Now;
            dtpEventEndTime.Value = DateTime.Now.AddHours(2);
        }

        public GroupEditForm(GroupDto dto, List<ConferenceHallDto> conferenceHalls, List<GuestDto> guests) : this()
        {
            if (dto == null) return;
            Result = dto;
            _conferenceHalls = conferenceHalls;
            _guests = guests;

            txtGroupName.Text = dto.GroupName;
            numNumberOfPeople.Value = dto.NumberOfPeople;
            cboStatus.SelectedItem = dto.Status ?? cboStatus.Items[0];
            txtTechnicalRequirements.Text = dto.TechnicalRequirements;
            dtpEventStartTime.Value = dto.EventStartTime;
            dtpEventEndTime.Value = dto.EventEndTime;

            LoadConferenceHalls();
            LoadGuests();

            if (dto.ConferenceHallId.HasValue)
            {
                cboConferenceHall.SelectedValue = dto.ConferenceHallId.Value;
            }

            if (dto.OrganizerGuestId.HasValue)
            {
                cboOrganizerGuest.SelectedValue = dto.OrganizerGuestId.Value;
            }
        }

        public void SetConferenceHalls(List<ConferenceHallDto> conferenceHalls)
        {
            _conferenceHalls = conferenceHalls;
            LoadConferenceHalls();
        }

        public void SetGuests(List<GuestDto> guests)
        {
            _guests = guests;
            LoadGuests();
        }

        private void LoadConferenceHalls()
        {
            cboConferenceHall.DataSource = null;
            var items = new List<object> { new { Id = (int?)null, Display = "(None)" } };
            items.AddRange(_conferenceHalls.Select(ch => new { Id = (int?)ch.Id, Display = $"{ch.HallName} (Capacity: {ch.Capacity})" }));
            cboConferenceHall.DataSource = items;
            cboConferenceHall.DisplayMember = "Display";
            cboConferenceHall.ValueMember = "Id";
        }

        private void LoadGuests()
        {
            cboOrganizerGuest.DataSource = null;
            var items = new List<object> { new { Id = (int?)null, Display = "(None)" } };
            items.AddRange(_guests.Select(g => new { Id = (int?)g.Id, Display = $"{g.FirstName} {g.LastName}" }));
            cboOrganizerGuest.DataSource = items;
            cboOrganizerGuest.DisplayMember = "Display";
            cboOrganizerGuest.ValueMember = "Id";
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtGroupName.Text))
            {
                MessageBox.Show("Group name is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (numNumberOfPeople.Value <= 0)
            {
                MessageBox.Show("Number of people must be greater than zero.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dtpEventEndTime.Value <= dtpEventStartTime.Value)
            {
                MessageBox.Show("Event end time must be after start time.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Result.GroupName = txtGroupName.Text.Trim();
            Result.NumberOfPeople = (int)numNumberOfPeople.Value;
            Result.Status = cboStatus.SelectedItem?.ToString() ?? string.Empty;
            Result.TechnicalRequirements = txtTechnicalRequirements.Text.Trim();
            Result.EventStartTime = dtpEventStartTime.Value;
            Result.EventEndTime = dtpEventEndTime.Value;
            Result.ConferenceHallId = cboConferenceHall.SelectedValue as int?;
            Result.OrganizerGuestId = cboOrganizerGuest.SelectedValue as int?;

            DialogResult = DialogResult.OK;
        }

        private void BtnCancel_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }
    }
}