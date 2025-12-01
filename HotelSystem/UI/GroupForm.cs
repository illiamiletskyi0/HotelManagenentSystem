using Services;
using Services.DTOs;

namespace UI
{
    public partial class GroupForm : Form
    {
        private readonly GroupService _groupService = new GroupService();
        private readonly ConferenceHallService _conferenceHallService = new ConferenceHallService();
        private readonly GuestService _guestService = new GuestService();
        private List<GroupDto> _groups = new();
        private List<ConferenceHallDto> _conferenceHalls = new();
        private List<GuestDto> _guests = new();

        public GroupForm()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                _groups = _groupService.GetAll().ToList();
                _conferenceHalls = _conferenceHallService.GetAll().ToList();
                _guests = _guestService.GetAll().ToList();
                dgvGroups.DataSource = new BindingSource { DataSource = _groups };
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnRefresh_Click(object? sender, EventArgs e)
        {
            LoadData();
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            using var edit = new GroupEditForm();
            edit.SetConferenceHalls(_conferenceHalls);
            edit.SetGuests(_guests);

            if (edit.ShowDialog(this) == DialogResult.OK)
            {
                try
                {
                    _groupService.Add(edit.Result);
                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to add group: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnEdit_Click(object? sender, EventArgs e)
        {
            if (dgvGroups.CurrentRow?.DataBoundItem is not GroupDto selected) return;

            using var edit = new GroupEditForm(selected, _conferenceHalls, _guests);
            if (edit.ShowDialog(this) == DialogResult.OK)
            {
                try
                {
                    _groupService.Update(edit.Result);
                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to update group: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (dgvGroups.CurrentRow?.DataBoundItem is not GroupDto selected) return;

            var result = MessageBox.Show($"Delete group '{selected.GroupName}'?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result != DialogResult.Yes) return;

            try
            {
                _groupService.Delete(selected.Id);
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to delete group: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnAssignHall_Click(object? sender, EventArgs e)
        {
            if (dgvGroups.CurrentRow?.DataBoundItem is not GroupDto selected) return;

            var availableHalls = _conferenceHalls.Where(ch => ch.Status == "Вільний").ToList();
            if (availableHalls.Count == 0)
            {
                MessageBox.Show("No available conference halls.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var form = new AssignConferenceHallForm(availableHalls);
            if (form.ShowDialog(this) == DialogResult.OK && form.SelectedConferenceHallId.HasValue)
            {
                try
                {
                    _groupService.AssignConferenceHall(selected.Id, form.SelectedConferenceHallId.Value);
                    LoadData();
                    MessageBox.Show("Conference hall assigned successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to assign conference hall: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnUnassignHall_Click(object? sender, EventArgs e)
        {
            if (dgvGroups.CurrentRow?.DataBoundItem is not GroupDto selected) return;

            if (!selected.ConferenceHallId.HasValue)
            {
                MessageBox.Show("This group has no assigned conference hall.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var result = MessageBox.Show("Unassign conference hall from this group?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result != DialogResult.Yes) return;

            try
            {
                _groupService.UnassignConferenceHall(selected.Id);
                LoadData();
                MessageBox.Show("Conference hall unassigned successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to unassign conference hall: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnAssignOrganizer_Click(object? sender, EventArgs e)
        {
            if (dgvGroups.CurrentRow?.DataBoundItem is not GroupDto selected) return;

            if (_guests.Count == 0)
            {
                MessageBox.Show("No guests available.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var form = new AssignOrganizerGuestForm(_guests);
            if (form.ShowDialog(this) == DialogResult.OK && form.SelectedGuestId.HasValue)
            {
                try
                {
                    _groupService.AssignOrganizerGuest(selected.Id, form.SelectedGuestId.Value);
                    LoadData();
                    MessageBox.Show("Organizer guest assigned successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to assign organizer guest: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnUnassignOrganizer_Click(object? sender, EventArgs e)
        {
            if (dgvGroups.CurrentRow?.DataBoundItem is not GroupDto selected) return;

            if (!selected.OrganizerGuestId.HasValue)
            {
                MessageBox.Show("This group has no assigned organizer guest.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var result = MessageBox.Show("Unassign organizer guest from this group?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result != DialogResult.Yes) return;

            try
            {
                _groupService.UnassignOrganizerGuest(selected.Id);
                LoadData();
                MessageBox.Show("Organizer guest unassigned successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to unassign organizer guest: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvGroups_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            BtnEdit_Click(sender, EventArgs.Empty);
        }

        private void TxtSearch_TextChanged(object? sender, EventArgs e)
        {
            var query = txtSearch.Text.Trim();
            if (string.IsNullOrEmpty(query))
            {
                dgvGroups.DataSource = new BindingSource { DataSource = _groups };
                return;
            }

            var filtered = _groups.Where(g =>
                g.GroupName.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                g.Status.Contains(query, StringComparison.OrdinalIgnoreCase)).ToList();

            dgvGroups.DataSource = new BindingSource { DataSource = filtered };
        }
    }
}