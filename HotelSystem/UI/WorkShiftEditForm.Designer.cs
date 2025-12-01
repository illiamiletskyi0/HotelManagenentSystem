namespace UI
{
    partial class WorkShiftEditForm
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
            lblEmployeeId = new Label();
            numEmployeeId = new NumericUpDown();
            lblShiftDate = new Label();
            dtpShiftDate = new DateTimePicker();
            lblShiftType = new Label();
            cboShiftType = new ComboBox();
            lblStartTime = new Label();
            mtbStartTime = new MaskedTextBox();
            lblEndTime = new Label();
            mtbEndTime = new MaskedTextBox();
            lblFloor = new Label();
            numFloor = new NumericUpDown();
            lblStatus = new Label();
            cboStatus = new ComboBox();
            btnSave = new Button();
            btnCancel = new Button();
            ((System.ComponentModel.ISupportInitialize)numEmployeeId).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numFloor).BeginInit();
            SuspendLayout();
            // 
            // lblEmployeeId
            // 
            lblEmployeeId.AutoSize = true;
            lblEmployeeId.Location = new Point(12, 12);
            lblEmployeeId.Name = "lblEmployeeId";
            lblEmployeeId.Size = new Size(81, 15);
            lblEmployeeId.TabIndex = 0;
            lblEmployeeId.Text = "Employee ID *";
            // 
            // numEmployeeId
            // 
            numEmployeeId.Location = new Point(150, 9);
            numEmployeeId.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            numEmployeeId.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numEmployeeId.Name = "numEmployeeId";
            numEmployeeId.Size = new Size(120, 23);
            numEmployeeId.TabIndex = 1;
            numEmployeeId.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblShiftDate
            // 
            lblShiftDate.AutoSize = true;
            lblShiftDate.Location = new Point(12, 44);
            lblShiftDate.Name = "lblShiftDate";
            lblShiftDate.Size = new Size(66, 15);
            lblShiftDate.TabIndex = 2;
            lblShiftDate.Text = "Shift Date *";
            // 
            // dtpShiftDate
            // 
            dtpShiftDate.Format = DateTimePickerFormat.Short;
            dtpShiftDate.Location = new Point(150, 41);
            dtpShiftDate.Name = "dtpShiftDate";
            dtpShiftDate.Size = new Size(200, 23);
            dtpShiftDate.TabIndex = 3;
            // 
            // lblShiftType
            // 
            lblShiftType.AutoSize = true;
            lblShiftType.Location = new Point(12, 76);
            lblShiftType.Name = "lblShiftType";
            lblShiftType.Size = new Size(59, 15);
            lblShiftType.TabIndex = 4;
            lblShiftType.Text = "Shift Type";
            // 
            // cboShiftType
            // 
            cboShiftType.DropDownStyle = ComboBoxStyle.DropDownList;
            cboShiftType.Items.AddRange(new object[] { "Ранкова", "Денна", "Вечірня", "Нічна" });
            cboShiftType.Location = new Point(150, 73);
            cboShiftType.Name = "cboShiftType";
            cboShiftType.Size = new Size(150, 23);
            cboShiftType.TabIndex = 5;
            // 
            // lblStartTime
            // 
            lblStartTime.AutoSize = true;
            lblStartTime.Location = new Point(12, 108);
            lblStartTime.Name = "lblStartTime";
            lblStartTime.Size = new Size(123, 15);
            lblStartTime.TabIndex = 6;
            lblStartTime.Text = "Start Time (HH:mm) *";
            // 
            // mtbStartTime
            // 
            mtbStartTime.Location = new Point(150, 105);
            mtbStartTime.Mask = "00:00";
            mtbStartTime.Name = "mtbStartTime";
            mtbStartTime.Size = new Size(80, 23);
            mtbStartTime.TabIndex = 7;
            // 
            // lblEndTime
            // 
            lblEndTime.AutoSize = true;
            lblEndTime.Location = new Point(12, 140);
            lblEndTime.Name = "lblEndTime";
            lblEndTime.Size = new Size(119, 15);
            lblEndTime.TabIndex = 8;
            lblEndTime.Text = "End Time (HH:mm) *";
            // 
            // mtbEndTime
            // 
            mtbEndTime.Location = new Point(150, 137);
            mtbEndTime.Mask = "00:00";
            mtbEndTime.Name = "mtbEndTime";
            mtbEndTime.Size = new Size(80, 23);
            mtbEndTime.TabIndex = 9;
            // 
            // lblFloor
            // 
            lblFloor.AutoSize = true;
            lblFloor.Location = new Point(12, 172);
            lblFloor.Name = "lblFloor";
            lblFloor.Size = new Size(34, 15);
            lblFloor.TabIndex = 10;
            lblFloor.Text = "Floor";
            // 
            // numFloor
            // 
            numFloor.Location = new Point(150, 169);
            numFloor.Minimum = new decimal(new int[] { 1, 0, 0, int.MinValue });
            numFloor.Name = "numFloor";
            numFloor.Size = new Size(120, 23);
            numFloor.TabIndex = 11;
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
            cboStatus.Items.AddRange(new object[] { "Запланована", "Активна", "Завершена", "Скасована" });
            cboStatus.Location = new Point(150, 201);
            cboStatus.Name = "cboStatus";
            cboStatus.Size = new Size(150, 23);
            cboStatus.TabIndex = 13;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.Olive;
            btnSave.Font = new Font("Segoe UI", 10F);
            btnSave.ForeColor = SystemColors.ControlLight;
            btnSave.Location = new Point(234, 240);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(75, 34);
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
            btnCancel.Location = new Point(330, 240);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(75, 34);
            btnCancel.TabIndex = 15;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += BtnCancel_Click;
            // 
            // WorkShiftEditForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Khaki;
            ClientSize = new Size(420, 286);
            Controls.Add(lblEmployeeId);
            Controls.Add(numEmployeeId);
            Controls.Add(lblShiftDate);
            Controls.Add(dtpShiftDate);
            Controls.Add(lblShiftType);
            Controls.Add(cboShiftType);
            Controls.Add(lblStartTime);
            Controls.Add(mtbStartTime);
            Controls.Add(lblEndTime);
            Controls.Add(mtbEndTime);
            Controls.Add(lblFloor);
            Controls.Add(numFloor);
            Controls.Add(lblStatus);
            Controls.Add(cboStatus);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            Name = "WorkShiftEditForm";
            Text = "Work Shift";
            ((System.ComponentModel.ISupportInitialize)numEmployeeId).EndInit();
            ((System.ComponentModel.ISupportInitialize)numFloor).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblEmployeeId;
        private NumericUpDown numEmployeeId;
        private Label lblShiftDate;
        private DateTimePicker dtpShiftDate;
        private Label lblShiftType;
        private ComboBox cboShiftType;
        private Label lblStartTime;
        private MaskedTextBox mtbStartTime;
        private Label lblEndTime;
        private MaskedTextBox mtbEndTime;
        private Label lblFloor;
        private NumericUpDown numFloor;
        private Label lblStatus;
        private ComboBox cboStatus;
        private Button btnSave;
        private Button btnCancel;
    }
}