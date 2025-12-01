using Data.Models;
using Services.DTOs;

namespace UI
{
    public partial class AssignOrganizerGuestForm : Form
    {
        public int? SelectedGuestId { get; private set; }

        public AssignOrganizerGuestForm()
        {
            InitializeComponent();
        }

        public AssignOrganizerGuestForm(List<GuestDto> guests) : this()
        {
            LoadGuests(guests);
        }

        private void LoadGuests(List<GuestDto> guests)
        {
            var guestList = guests.Select(g => new
            {
                Id = g.Id,
                DisplayName = $"{g.FirstName} {g.LastName}",
                Guest = g
            }).ToList();

            cboGuest.DataSource = guestList;
            cboGuest.DisplayMember = "DisplayName";
            cboGuest.ValueMember = "Id";

            if (guestList.Count > 0)
            {
                cboGuest.SelectedIndex = 0;
            }
        }

        private void BtnOk_Click(object? sender, EventArgs e)
        {
            if (cboGuest.SelectedValue != null)
            {
                if (cboGuest.SelectedValue is int guestId)
                {
                    SelectedGuestId = guestId;
                    DialogResult = DialogResult.OK;
                }
                else
                {
                    MessageBox.Show("Please select a guest.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                MessageBox.Show("Please select a guest.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnCancel_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }

        private void CboGuest_SelectedIndexChanged(object? sender, EventArgs e)
        {
            var selectedItem = cboGuest.SelectedItem as dynamic;
            if (selectedItem != null)
            {
                GuestDto guest = selectedItem.Guest;
                lblDetails.Text = $"Email: {guest.Email}\nPhone: {guest.PhoneNumber}\nCountry: {guest.Country}\nStatus: {guest.Status}";
            }
        }
    }
}