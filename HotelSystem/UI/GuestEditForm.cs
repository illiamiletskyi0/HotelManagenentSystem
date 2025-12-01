using Services.DTOs;

namespace UI
{
    public partial class GuestEditForm : Form
    {
        public GuestDto Result { get; private set; } = new GuestDto();

        public GuestEditForm()
        {
            InitializeComponent();
            cboStatus.SelectedIndex = 0;
        }

        public GuestEditForm(GuestDto dto) : this()
        {
            if (dto == null) return;
            Result = dto;
            txtFirstName.Text = dto.FirstName;
            txtLastName.Text = dto.LastName;
            txtEmail.Text = dto.Email;
            txtPhoneNumber.Text = dto.PhoneNumber;
            txtPassportDetails.Text = dto.PassportDetails;
            txtCountry.Text = dto.Country;
            cboStatus.SelectedItem = dto.Status ?? cboStatus.Items[0];
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                MessageBox.Show("First name is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                MessageBox.Show("Last name is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!string.IsNullOrWhiteSpace(txtEmail.Text) && !IsValidEmail(txtEmail.Text))
            {
                MessageBox.Show("Please enter a valid email address.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Result.FirstName = txtFirstName.Text.Trim();
            Result.LastName = txtLastName.Text.Trim();
            Result.Email = txtEmail.Text.Trim();
            Result.PhoneNumber = txtPhoneNumber.Text.Trim();
            Result.PassportDetails = txtPassportDetails.Text.Trim();
            Result.Country = txtCountry.Text.Trim();
            Result.Status = cboStatus.SelectedItem?.ToString() ?? string.Empty;

            DialogResult = DialogResult.OK;
        }

        private void BtnCancel_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }

        private static bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }
    }
}