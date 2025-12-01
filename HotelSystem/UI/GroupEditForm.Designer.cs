namespace UI
{
    partial class GroupEditForm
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
            lblGroupName = new Label();
            txtGroupName = new TextBox();
            lblNumberOfPeople = new Label();
            numNumberOfPeople = new NumericUpDown();
            lblStatus = new Label();
            cboStatus = new ComboBox();
            lblTechnicalRequirements = new Label();
            txtTechnicalRequirements = new TextBox();
            lblEventStartTime = new Label();
            dtpEventStartTime = new DateTimePicker();
            lblEventEndTime = new Label();
            dtpEventEndTime = new DateTimePicker();
            lblConferenceHall = new Label();
            cboConferenceHall = new ComboBox();
            lblOrganizerGuest = new Label();
            cboOrganizerGuest = new ComboBox();
            btnSave = new Button();
            btnCancel = new Button();
            ((System.ComponentModel.ISupportInitialize)numNumberOfPeople).BeginInit();
            SuspendLayout();
            // 
            // lblGroupName
            // 
            lblGroupName.AutoSize = true;
            lblGroupName.Location = new Point(12, 12);
            lblGroupName.Name = "lblGroupName";
            lblGroupName.Size = new Size(83, 15);
            lblGroupName.TabIndex = 0;
            lblGroupName.Text = "Group Name *";
            // 
            // txtGroupName
            // 
            txtGroupName.Location = new Point(160, 9);
            txtGroupName.MaxLength = 100;
            txtGroupName.Name = "txtGroupName";
            txtGroupName.Size = new Size(250, 23);
            txtGroupName.TabIndex = 1;
            // 
            // lblNumberOfPeople
            // 
            lblNumberOfPeople.AutoSize = true;
            lblNumberOfPeople.Location = new Point(12, 44);
            lblNumberOfPeople.Name = "lblNumberOfPeople";
            lblNumberOfPeople.Size = new Size(112, 15);
            lblNumberOfPeople.TabIndex = 2;
            lblNumberOfPeople.Text = "Number of People *";
            // 
            // numNumberOfPeople
            // 
            numNumberOfPeople.Location = new Point(160, 41);
            numNumberOfPeople.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            numNumberOfPeople.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numNumberOfPeople.Name = "numNumberOfPeople";
            numNumberOfPeople.Size = new Size(120, 23);
            numNumberOfPeople.TabIndex = 3;
            numNumberOfPeople.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(12, 76);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(39, 15);
            lblStatus.TabIndex = 4;
            lblStatus.Text = "Status";
            // 
            // cboStatus
            // 
            cboStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatus.Items.AddRange(new object[] { "Активний", "Завершений", "Скасований" });
            cboStatus.Location = new Point(160, 73);
            cboStatus.Name = "cboStatus";
            cboStatus.Size = new Size(150, 23);
            cboStatus.TabIndex = 5;
            // 
            // lblTechnicalRequirements
            // 
            lblTechnicalRequirements.AutoSize = true;
            lblTechnicalRequirements.Location = new Point(12, 108);
            lblTechnicalRequirements.Name = "lblTechnicalRequirements";
            lblTechnicalRequirements.Size = new Size(133, 15);
            lblTechnicalRequirements.TabIndex = 6;
            lblTechnicalRequirements.Text = "Technical Requirements";
            // 
            // txtTechnicalRequirements
            // 
            txtTechnicalRequirements.Location = new Point(160, 105);
            txtTechnicalRequirements.MaxLength = 500;
            txtTechnicalRequirements.Multiline = true;
            txtTechnicalRequirements.Name = "txtTechnicalRequirements";
            txtTechnicalRequirements.ScrollBars = ScrollBars.Vertical;
            txtTechnicalRequirements.Size = new Size(250, 60);
            txtTechnicalRequirements.TabIndex = 7;
            // 
            // lblEventStartTime
            // 
            lblEventStartTime.AutoSize = true;
            lblEventStartTime.Location = new Point(12, 176);
            lblEventStartTime.Name = "lblEventStartTime";
            lblEventStartTime.Size = new Size(101, 15);
            lblEventStartTime.TabIndex = 8;
            lblEventStartTime.Text = "Event Start Time *";
            // 
            // dtpEventStartTime
            // 
            dtpEventStartTime.CustomFormat = "dd/MM/yyyy HH:mm";
            dtpEventStartTime.Format = DateTimePickerFormat.Custom;
            dtpEventStartTime.Location = new Point(160, 173);
            dtpEventStartTime.Name = "dtpEventStartTime";
            dtpEventStartTime.Size = new Size(200, 23);
            dtpEventStartTime.TabIndex = 9;
            // 
            // lblEventEndTime
            // 
            lblEventEndTime.AutoSize = true;
            lblEventEndTime.Location = new Point(12, 208);
            lblEventEndTime.Name = "lblEventEndTime";
            lblEventEndTime.Size = new Size(97, 15);
            lblEventEndTime.TabIndex = 10;
            lblEventEndTime.Text = "Event End Time *";
            // 
            // dtpEventEndTime
            // 
            dtpEventEndTime.CustomFormat = "dd/MM/yyyy HH:mm";
            dtpEventEndTime.Format = DateTimePickerFormat.Custom;
            dtpEventEndTime.Location = new Point(160, 205);
            dtpEventEndTime.Name = "dtpEventEndTime";
            dtpEventEndTime.Size = new Size(200, 23);
            dtpEventEndTime.TabIndex = 11;
            // 
            // lblConferenceHall
            // 
            lblConferenceHall.AutoSize = true;
            lblConferenceHall.Location = new Point(12, 240);
            lblConferenceHall.Name = "lblConferenceHall";
            lblConferenceHall.Size = new Size(92, 15);
            lblConferenceHall.TabIndex = 12;
            lblConferenceHall.Text = "Conference Hall";
            // 
            // cboConferenceHall
            // 
            cboConferenceHall.DropDownStyle = ComboBoxStyle.DropDownList;
            cboConferenceHall.Location = new Point(160, 237);
            cboConferenceHall.Name = "cboConferenceHall";
            cboConferenceHall.Size = new Size(250, 23);
            cboConferenceHall.TabIndex = 13;
            // 
            // lblOrganizerGuest
            // 
            lblOrganizerGuest.AutoSize = true;
            lblOrganizerGuest.Location = new Point(12, 272);
            lblOrganizerGuest.Name = "lblOrganizerGuest";
            lblOrganizerGuest.Size = new Size(91, 15);
            lblOrganizerGuest.TabIndex = 14;
            lblOrganizerGuest.Text = "Organizer Guest";
            // 
            // cboOrganizerGuest
            // 
            cboOrganizerGuest.DropDownStyle = ComboBoxStyle.DropDownList;
            cboOrganizerGuest.Location = new Point(160, 269);
            cboOrganizerGuest.Name = "cboOrganizerGuest";
            cboOrganizerGuest.Size = new Size(250, 23);
            cboOrganizerGuest.TabIndex = 15;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.Olive;
            btnSave.Font = new Font("Segoe UI", 10F);
            btnSave.ForeColor = SystemColors.ControlLight;
            btnSave.Location = new Point(254, 312);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(75, 36);
            btnSave.TabIndex = 16;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += BtnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.Olive;
            btnCancel.Font = new Font("Segoe UI", 10F);
            btnCancel.ForeColor = SystemColors.ControlLight;
            btnCancel.Location = new Point(350, 312);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(75, 36);
            btnCancel.TabIndex = 17;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += BtnCancel_Click;
            // 
            // GroupEditForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Khaki;
            ClientSize = new Size(450, 360);
            Controls.Add(lblGroupName);
            Controls.Add(txtGroupName);
            Controls.Add(lblNumberOfPeople);
            Controls.Add(numNumberOfPeople);
            Controls.Add(lblStatus);
            Controls.Add(cboStatus);
            Controls.Add(lblTechnicalRequirements);
            Controls.Add(txtTechnicalRequirements);
            Controls.Add(lblEventStartTime);
            Controls.Add(dtpEventStartTime);
            Controls.Add(lblEventEndTime);
            Controls.Add(dtpEventEndTime);
            Controls.Add(lblConferenceHall);
            Controls.Add(cboConferenceHall);
            Controls.Add(lblOrganizerGuest);
            Controls.Add(cboOrganizerGuest);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "GroupEditForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Group";
            ((System.ComponentModel.ISupportInitialize)numNumberOfPeople).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblGroupName;
        private TextBox txtGroupName;
        private Label lblNumberOfPeople;
        private NumericUpDown numNumberOfPeople;
        private Label lblStatus;
        private ComboBox cboStatus;
        private Label lblTechnicalRequirements;
        private TextBox txtTechnicalRequirements;
        private Label lblEventStartTime;
        private DateTimePicker dtpEventStartTime;
        private Label lblEventEndTime;
        private DateTimePicker dtpEventEndTime;
        private Label lblConferenceHall;
        private ComboBox cboConferenceHall;
        private Label lblOrganizerGuest;
        private ComboBox cboOrganizerGuest;
        private Button btnSave;
        private Button btnCancel;
    }
}