namespace UI
{
    partial class KeyCardEditForm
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
            lblCardCode = new Label();
            txtCardCode = new TextBox();
            lblRoomId = new Label();
            numRoomId = new NumericUpDown();
            lblGuestId = new Label();
            numGuestId = new NumericUpDown();
            lblStatus = new Label();
            cboStatus = new ComboBox();
            lblActivationDate = new Label();
            dtpActivationDate = new DateTimePicker();
            lblExpiryDate = new Label();
            dtpExpiryDate = new DateTimePicker();
            btnSave = new Button();
            btnCancel = new Button();
            ((System.ComponentModel.ISupportInitialize)numRoomId).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numGuestId).BeginInit();
            SuspendLayout();
            // 
            // lblCardCode
            // 
            lblCardCode.AutoSize = true;
            lblCardCode.Location = new Point(12, 12);
            lblCardCode.Name = "lblCardCode";
            lblCardCode.Size = new Size(71, 15);
            lblCardCode.TabIndex = 0;
            lblCardCode.Text = "Card Code *";
            // 
            // txtCardCode
            // 
            txtCardCode.Location = new Point(120, 9);
            txtCardCode.MaxLength = 50;
            txtCardCode.Name = "txtCardCode";
            txtCardCode.Size = new Size(200, 23);
            txtCardCode.TabIndex = 1;
            // 
            // lblRoomId
            // 
            lblRoomId.AutoSize = true;
            lblRoomId.Location = new Point(12, 44);
            lblRoomId.Name = "lblRoomId";
            lblRoomId.Size = new Size(47, 15);
            lblRoomId.TabIndex = 2;
            lblRoomId.Text = "Room *";
            // 
            // numRoomId
            // 
            numRoomId.Location = new Point(120, 42);
            numRoomId.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numRoomId.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numRoomId.Name = "numRoomId";
            numRoomId.Size = new Size(120, 23);
            numRoomId.TabIndex = 3;
            numRoomId.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblGuestId
            // 
            lblGuestId.AutoSize = true;
            lblGuestId.Location = new Point(12, 76);
            lblGuestId.Name = "lblGuestId";
            lblGuestId.Size = new Size(94, 15);
            lblGuestId.TabIndex = 4;
            lblGuestId.Text = "Guest (Optional)";
            // 
            // numGuestId
            // 
            numGuestId.Location = new Point(120, 73);
            numGuestId.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            numGuestId.Name = "numGuestId";
            numGuestId.Size = new Size(120, 23);
            numGuestId.TabIndex = 5;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(12, 108);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(39, 15);
            lblStatus.TabIndex = 6;
            lblStatus.Text = "Status";
            // 
            // cboStatus
            // 
            cboStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatus.Items.AddRange(new object[] { "Активний", "Неактивний", "Розблокований", "Заблокований" });
            cboStatus.Location = new Point(120, 105);
            cboStatus.Name = "cboStatus";
            cboStatus.Size = new Size(140, 23);
            cboStatus.TabIndex = 7;
            // 
            // lblActivationDate
            // 
            lblActivationDate.AutoSize = true;
            lblActivationDate.Location = new Point(12, 140);
            lblActivationDate.Name = "lblActivationDate";
            lblActivationDate.Size = new Size(88, 15);
            lblActivationDate.TabIndex = 8;
            lblActivationDate.Text = "Activation Date";
            // 
            // dtpActivationDate
            // 
            dtpActivationDate.CustomFormat = "yyyy-MM-dd HH:mm";
            dtpActivationDate.Format = DateTimePickerFormat.Custom;
            dtpActivationDate.Location = new Point(120, 137);
            dtpActivationDate.Name = "dtpActivationDate";
            dtpActivationDate.ShowUpDown = true;
            dtpActivationDate.Size = new Size(200, 23);
            dtpActivationDate.TabIndex = 9;
            // 
            // lblExpiryDate
            // 
            lblExpiryDate.AutoSize = true;
            lblExpiryDate.Location = new Point(12, 172);
            lblExpiryDate.Name = "lblExpiryDate";
            lblExpiryDate.Size = new Size(73, 15);
            lblExpiryDate.TabIndex = 10;
            lblExpiryDate.Text = "Expiry Date *";
            // 
            // dtpExpiryDate
            // 
            dtpExpiryDate.CustomFormat = "yyyy-MM-dd HH:mm";
            dtpExpiryDate.Format = DateTimePickerFormat.Custom;
            dtpExpiryDate.Location = new Point(120, 169);
            dtpExpiryDate.Name = "dtpExpiryDate";
            dtpExpiryDate.ShowUpDown = true;
            dtpExpiryDate.Size = new Size(200, 23);
            dtpExpiryDate.TabIndex = 11;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.Olive;
            btnSave.Font = new Font("Segoe UI", 10F);
            btnSave.ForeColor = SystemColors.ControlLight;
            btnSave.Location = new Point(224, 216);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(75, 34);
            btnSave.TabIndex = 12;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += BtnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.Olive;
            btnCancel.Font = new Font("Segoe UI", 10F);
            btnCancel.ForeColor = SystemColors.ControlLight;
            btnCancel.Location = new Point(320, 216);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(75, 34);
            btnCancel.TabIndex = 13;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += BtnCancel_Click;
            // 
            // KeyCardEditForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Khaki;
            ClientSize = new Size(403, 259);
            Controls.Add(lblCardCode);
            Controls.Add(txtCardCode);
            Controls.Add(lblRoomId);
            Controls.Add(numRoomId);
            Controls.Add(lblGuestId);
            Controls.Add(numGuestId);
            Controls.Add(lblStatus);
            Controls.Add(cboStatus);
            Controls.Add(lblActivationDate);
            Controls.Add(dtpActivationDate);
            Controls.Add(lblExpiryDate);
            Controls.Add(dtpExpiryDate);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            Name = "KeyCardEditForm";
            Text = "Key Card";
            ((System.ComponentModel.ISupportInitialize)numRoomId).EndInit();
            ((System.ComponentModel.ISupportInitialize)numGuestId).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblCardCode;
        private TextBox txtCardCode;
        private Label lblRoomId;
        private NumericUpDown numRoomId;
        private Label lblGuestId;
        private NumericUpDown numGuestId;
        private Label lblStatus;
        private ComboBox cboStatus;
        private Label lblActivationDate;
        private DateTimePicker dtpActivationDate;
        private Label lblExpiryDate;
        private DateTimePicker dtpExpiryDate;
        private Button btnSave;
        private Button btnCancel;
    }
}