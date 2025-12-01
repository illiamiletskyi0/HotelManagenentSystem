namespace UI
{
    partial class MaintenanceRequestEditForm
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
            lblProblemDescription = new Label();
            txtProblemDescription = new TextBox();
            lblPriority = new Label();
            cboPriority = new ComboBox();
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
            // lblProblemDescription
            // 
            lblProblemDescription.AutoSize = true;
            lblProblemDescription.Location = new Point(12, 44);
            lblProblemDescription.Name = "lblProblemDescription";
            lblProblemDescription.Size = new Size(123, 15);
            lblProblemDescription.TabIndex = 2;
            lblProblemDescription.Text = "Problem Description *";
            // 
            // txtProblemDescription
            // 
            txtProblemDescription.Location = new Point(150, 41);
            txtProblemDescription.MaxLength = 500;
            txtProblemDescription.Multiline = true;
            txtProblemDescription.Name = "txtProblemDescription";
            txtProblemDescription.Size = new Size(300, 100);
            txtProblemDescription.TabIndex = 3;
            // 
            // lblPriority
            // 
            lblPriority.AutoSize = true;
            lblPriority.Location = new Point(12, 152);
            lblPriority.Name = "lblPriority";
            lblPriority.Size = new Size(45, 15);
            lblPriority.TabIndex = 4;
            lblPriority.Text = "Priority";
            // 
            // cboPriority
            // 
            cboPriority.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPriority.Items.AddRange(new object[] { "Низька", "Середня", "Висока", "Критична" });
            cboPriority.Location = new Point(150, 149);
            cboPriority.Name = "cboPriority";
            cboPriority.Size = new Size(180, 23);
            cboPriority.TabIndex = 5;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(12, 184);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(39, 15);
            lblStatus.TabIndex = 6;
            lblStatus.Text = "Status";
            // 
            // cboStatus
            // 
            cboStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatus.Items.AddRange(new object[] { "Відкрита", "У процесі", "Завершена", "Скасована" });
            cboStatus.Location = new Point(150, 181);
            cboStatus.Name = "cboStatus";
            cboStatus.Size = new Size(180, 23);
            cboStatus.TabIndex = 7;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.Olive;
            btnSave.Font = new Font("Segoe UI", 10F);
            btnSave.ForeColor = SystemColors.ControlLight;
            btnSave.Location = new Point(294, 220);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(75, 34);
            btnSave.TabIndex = 8;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += BtnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.Olive;
            btnCancel.Font = new Font("Segoe UI", 10F);
            btnCancel.ForeColor = SystemColors.ControlLight;
            btnCancel.Location = new Point(390, 220);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(75, 34);
            btnCancel.TabIndex = 9;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += BtnCancel_Click;
            // 
            // MaintenanceRequestEditForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Khaki;
            ClientSize = new Size(490, 266);
            Controls.Add(lblRoomId);
            Controls.Add(numRoomId);
            Controls.Add(lblProblemDescription);
            Controls.Add(txtProblemDescription);
            Controls.Add(lblPriority);
            Controls.Add(cboPriority);
            Controls.Add(lblStatus);
            Controls.Add(cboStatus);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            Name = "MaintenanceRequestEditForm";
            Text = "Maintenance Request";
            ((System.ComponentModel.ISupportInitialize)numRoomId).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblRoomId;
        private NumericUpDown numRoomId;
        private Label lblProblemDescription;
        private TextBox txtProblemDescription;
        private Label lblPriority;
        private ComboBox cboPriority;
        private Label lblStatus;
        private ComboBox cboStatus;
        private Button btnSave;
        private Button btnCancel;
    }
}