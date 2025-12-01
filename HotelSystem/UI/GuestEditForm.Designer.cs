namespace UI
{
    partial class GuestEditForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Designer

        private void InitializeComponent()
        {
            lblFirstName = new Label();
            txtFirstName = new TextBox();
            lblLastName = new Label();
            txtLastName = new TextBox();
            lblEmail = new Label();
            txtEmail = new TextBox();
            lblPhoneNumber = new Label();
            txtPhoneNumber = new TextBox();
            lblPassportDetails = new Label();
            txtPassportDetails = new TextBox();
            lblCountry = new Label();
            txtCountry = new TextBox();
            lblStatus = new Label();
            cboStatus = new ComboBox();
            btnSave = new Button();
            btnCancel = new Button();
            SuspendLayout();
            // 
            // lblFirstName
            // 
            lblFirstName.AutoSize = true;
            lblFirstName.Location = new Point(12, 12);
            lblFirstName.Name = "lblFirstName";
            lblFirstName.Size = new Size(72, 15);
            lblFirstName.TabIndex = 0;
            lblFirstName.Text = "First Name *";
            // 
            // txtFirstName
            // 
            txtFirstName.Location = new Point(120, 9);
            txtFirstName.MaxLength = 50;
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(200, 23);
            txtFirstName.TabIndex = 1;
            // 
            // lblLastName
            // 
            lblLastName.AutoSize = true;
            lblLastName.Location = new Point(12, 44);
            lblLastName.Name = "lblLastName";
            lblLastName.Size = new Size(71, 15);
            lblLastName.TabIndex = 2;
            lblLastName.Text = "Last Name *";
            // 
            // txtLastName
            // 
            txtLastName.Location = new Point(120, 41);
            txtLastName.MaxLength = 50;
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(200, 23);
            txtLastName.TabIndex = 3;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(12, 76);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(36, 15);
            lblEmail.TabIndex = 4;
            lblEmail.Text = "Email";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(120, 73);
            txtEmail.MaxLength = 100;
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(200, 23);
            txtEmail.TabIndex = 5;
            // 
            // lblPhoneNumber
            // 
            lblPhoneNumber.AutoSize = true;
            lblPhoneNumber.Location = new Point(12, 108);
            lblPhoneNumber.Name = "lblPhoneNumber";
            lblPhoneNumber.Size = new Size(88, 15);
            lblPhoneNumber.TabIndex = 6;
            lblPhoneNumber.Text = "Phone Number";
            // 
            // txtPhoneNumber
            // 
            txtPhoneNumber.Location = new Point(120, 105);
            txtPhoneNumber.MaxLength = 20;
            txtPhoneNumber.Name = "txtPhoneNumber";
            txtPhoneNumber.Size = new Size(200, 23);
            txtPhoneNumber.TabIndex = 7;
            // 
            // lblPassportDetails
            // 
            lblPassportDetails.AutoSize = true;
            lblPassportDetails.Location = new Point(12, 140);
            lblPassportDetails.Name = "lblPassportDetails";
            lblPassportDetails.Size = new Size(90, 15);
            lblPassportDetails.TabIndex = 8;
            lblPassportDetails.Text = "Passport Details";
            // 
            // txtPassportDetails
            // 
            txtPassportDetails.Location = new Point(120, 137);
            txtPassportDetails.MaxLength = 100;
            txtPassportDetails.Name = "txtPassportDetails";
            txtPassportDetails.Size = new Size(200, 23);
            txtPassportDetails.TabIndex = 9;
            // 
            // lblCountry
            // 
            lblCountry.AutoSize = true;
            lblCountry.Location = new Point(12, 172);
            lblCountry.Name = "lblCountry";
            lblCountry.Size = new Size(50, 15);
            lblCountry.TabIndex = 10;
            lblCountry.Text = "Country";
            // 
            // txtCountry
            // 
            txtCountry.Location = new Point(120, 169);
            txtCountry.MaxLength = 50;
            txtCountry.Name = "txtCountry";
            txtCountry.Size = new Size(200, 23);
            txtCountry.TabIndex = 11;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(12, 204);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(39, 15);
            lblStatus.TabIndex = 12;
            lblStatus.Text = "Status";
            // 
            // cboStatus
            // 
            cboStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatus.Items.AddRange(new object[] { "Звичайний", "VIP", "Постійний клієнт" });
            cboStatus.Location = new Point(120, 201);
            cboStatus.Name = "cboStatus";
            cboStatus.Size = new Size(140, 23);
            cboStatus.TabIndex = 13;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.Olive;
            btnSave.Font = new Font("Segoe UI", 10F);
            btnSave.ForeColor = SystemColors.ControlLight;
            btnSave.Location = new Point(224, 244);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(75, 28);
            btnSave.TabIndex = 14;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += BtnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.Olive;
            btnCancel.Font = new Font("Segoe UI", 10F);
            btnCancel.ForeColor = SystemColors.ControlLight;
            btnCancel.Location = new Point(320, 244);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(75, 28);
            btnCancel.TabIndex = 15;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += BtnCancel_Click;
            // 
            // GuestEditForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Khaki;
            ClientSize = new Size(401, 276);
            Controls.Add(lblFirstName);
            Controls.Add(txtFirstName);
            Controls.Add(lblLastName);
            Controls.Add(txtLastName);
            Controls.Add(lblEmail);
            Controls.Add(txtEmail);
            Controls.Add(lblPhoneNumber);
            Controls.Add(txtPhoneNumber);
            Controls.Add(lblPassportDetails);
            Controls.Add(txtPassportDetails);
            Controls.Add(lblCountry);
            Controls.Add(txtCountry);
            Controls.Add(lblStatus);
            Controls.Add(cboStatus);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            Name = "GuestEditForm";
            Text = "Guest";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblFirstName;
        private TextBox txtFirstName;
        private Label lblLastName;
        private TextBox txtLastName;
        private Label lblEmail;
        private TextBox txtEmail;
        private Label lblPhoneNumber;
        private TextBox txtPhoneNumber;
        private Label lblPassportDetails;
        private TextBox txtPassportDetails;
        private Label lblCountry;
        private TextBox txtCountry;
        private Label lblStatus;
        private ComboBox cboStatus;
        private Button btnSave;
        private Button btnCancel;
    }
}