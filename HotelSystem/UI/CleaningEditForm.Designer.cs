namespace UI
{
    partial class CleaningEditForm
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
            lblRoomId = new Label();
            numRoomId = new NumericUpDown();
            lblCleaningType = new Label();
            txtCleaningType = new TextBox();
            lblScheduledTime = new Label();
            dtpScheduledTime = new DateTimePicker();
            lblCompletedTime = new Label();
            dtpCompletedTime = new DateTimePicker();
            lblStatus = new Label();
            cboStatus = new ComboBox();
            btnSave = new Button();
            btnCancel = new Button();
            ((System.ComponentModel.ISupportInitialize)numRoomId).BeginInit();
            SuspendLayout();
            // 
            // lblRoomId
            // 
            lblRoomId.AutoSize = true;
            lblRoomId.Location = new Point(12, 12);
            lblRoomId.Name = "lblRoomId";
            lblRoomId.Size = new Size(61, 15);
            lblRoomId.TabIndex = 0;
            lblRoomId.Text = "Room ID *";
            // 
            // numRoomId
            // 
            numRoomId.Location = new Point(150, 9);
            numRoomId.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            numRoomId.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numRoomId.Name = "numRoomId";
            numRoomId.Size = new Size(120, 23);
            numRoomId.TabIndex = 1;
            numRoomId.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblCleaningType
            // 
            lblCleaningType.AutoSize = true;
            lblCleaningType.Location = new Point(12, 44);
            lblCleaningType.Name = "lblCleaningType";
            lblCleaningType.Size = new Size(90, 15);
            lblCleaningType.TabIndex = 2;
            lblCleaningType.Text = "Cleaning Type *";
            // 
            // txtCleaningType
            // 
            txtCleaningType.Location = new Point(150, 41);
            txtCleaningType.MaxLength = 50;
            txtCleaningType.Name = "txtCleaningType";
            txtCleaningType.Size = new Size(250, 23);
            txtCleaningType.TabIndex = 3;
            // 
            // lblScheduledTime
            // 
            lblScheduledTime.AutoSize = true;
            lblScheduledTime.Location = new Point(12, 76);
            lblScheduledTime.Name = "lblScheduledTime";
            lblScheduledTime.Size = new Size(100, 15);
            lblScheduledTime.TabIndex = 4;
            lblScheduledTime.Text = "Scheduled Time *";
            // 
            // dtpScheduledTime
            // 
            dtpScheduledTime.CustomFormat = "yyyy-MM-dd HH:mm";
            dtpScheduledTime.Format = DateTimePickerFormat.Custom;
            dtpScheduledTime.Location = new Point(150, 73);
            dtpScheduledTime.Name = "dtpScheduledTime";
            dtpScheduledTime.ShowUpDown = true;
            dtpScheduledTime.Size = new Size(220, 23);
            dtpScheduledTime.TabIndex = 5;
            // 
            // lblCompletedTime
            // 
            lblCompletedTime.AutoSize = true;
            lblCompletedTime.Location = new Point(12, 108);
            lblCompletedTime.Name = "lblCompletedTime";
            lblCompletedTime.Size = new Size(96, 15);
            lblCompletedTime.TabIndex = 6;
            lblCompletedTime.Text = "Completed Time";
            // 
            // dtpCompletedTime
            // 
            dtpCompletedTime.CustomFormat = "yyyy-MM-dd HH:mm";
            dtpCompletedTime.Format = DateTimePickerFormat.Custom;
            dtpCompletedTime.Location = new Point(150, 105);
            dtpCompletedTime.Name = "dtpCompletedTime";
            dtpCompletedTime.ShowUpDown = true;
            dtpCompletedTime.Size = new Size(220, 23);
            dtpCompletedTime.TabIndex = 7;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(12, 140);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(39, 15);
            lblStatus.TabIndex = 8;
            lblStatus.Text = "Status";
            // 
            // cboStatus
            // 
            cboStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatus.Items.AddRange(new object[] { "Заплановано", "У процесі", "Завершено", "Пропущено" });
            cboStatus.Location = new Point(150, 137);
            cboStatus.Name = "cboStatus";
            cboStatus.Size = new Size(140, 23);
            cboStatus.TabIndex = 9;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.Olive;
            btnSave.Font = new Font("Segoe UI", 10F);
            btnSave.ForeColor = SystemColors.ControlLight;
            btnSave.Location = new Point(274, 176);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(75, 34);
            btnSave.TabIndex = 10;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += BtnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.Olive;
            btnCancel.Font = new Font("Segoe UI", 10F);
            btnCancel.ForeColor = SystemColors.ControlLight;
            btnCancel.Location = new Point(370, 176);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(75, 34);
            btnCancel.TabIndex = 11;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += BtnCancel_Click;
            // 
            // CleaningEditForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Khaki;
            ClientSize = new Size(460, 222);
            Controls.Add(lblRoomId);
            Controls.Add(numRoomId);
            Controls.Add(lblCleaningType);
            Controls.Add(txtCleaningType);
            Controls.Add(lblScheduledTime);
            Controls.Add(dtpScheduledTime);
            Controls.Add(lblCompletedTime);
            Controls.Add(dtpCompletedTime);
            Controls.Add(lblStatus);
            Controls.Add(cboStatus);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            Name = "CleaningEditForm";
            Text = "Cleaning Task";
            ((System.ComponentModel.ISupportInitialize)numRoomId).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblRoomId;
        private NumericUpDown numRoomId;
        private Label lblCleaningType;
        private TextBox txtCleaningType;
        private Label lblScheduledTime;
        private DateTimePicker dtpScheduledTime;
        private Label lblCompletedTime;
        private DateTimePicker dtpCompletedTime;
        private Label lblStatus;
        private ComboBox cboStatus;
        private Button btnSave;
        private Button btnCancel;
    }
}