namespace UI
{
    partial class ConferenceHallEditForm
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
            lblHallName = new Label();
            txtHallName = new TextBox();
            lblCapacity = new Label();
            numCapacity = new NumericUpDown();
            lblDescription = new Label();
            txtDescription = new TextBox();
            lblEquipment = new Label();
            txtEquipment = new TextBox();
            lblRentalCost = new Label();
            numRentalCost = new NumericUpDown();
            lblStatus = new Label();
            cboStatus = new ComboBox();
            btnSave = new Button();
            btnCancel = new Button();
            ((System.ComponentModel.ISupportInitialize)numCapacity).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numRentalCost).BeginInit();
            SuspendLayout();
            // 
            // lblHallName
            // 
            lblHallName.AutoSize = true;
            lblHallName.Font = new Font("Segoe UI", 10F);
            lblHallName.Location = new Point(12, 12);
            lblHallName.Name = "lblHallName";
            lblHallName.Size = new Size(82, 19);
            lblHallName.TabIndex = 0;
            lblHallName.Text = "Hall Name *";
            // 
            // txtHallName
            // 
            txtHallName.Font = new Font("Segoe UI", 10F);
            txtHallName.Location = new Point(140, 9);
            txtHallName.MaxLength = 100;
            txtHallName.Name = "txtHallName";
            txtHallName.Size = new Size(300, 25);
            txtHallName.TabIndex = 1;
            // 
            // lblCapacity
            // 
            lblCapacity.AutoSize = true;
            lblCapacity.Font = new Font("Segoe UI", 10F);
            lblCapacity.Location = new Point(12, 44);
            lblCapacity.Name = "lblCapacity";
            lblCapacity.Size = new Size(71, 19);
            lblCapacity.TabIndex = 2;
            lblCapacity.Text = "Capacity *";
            // 
            // numCapacity
            // 
            numCapacity.Font = new Font("Segoe UI", 10F);
            numCapacity.Location = new Point(140, 41);
            numCapacity.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            numCapacity.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numCapacity.Name = "numCapacity";
            numCapacity.Size = new Size(120, 25);
            numCapacity.TabIndex = 3;
            numCapacity.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Font = new Font("Segoe UI", 10F);
            lblDescription.Location = new Point(12, 76);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(78, 19);
            lblDescription.TabIndex = 4;
            lblDescription.Text = "Description";
            // 
            // txtDescription
            // 
            txtDescription.Font = new Font("Segoe UI", 10F);
            txtDescription.Location = new Point(140, 73);
            txtDescription.MaxLength = 500;
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(300, 80);
            txtDescription.TabIndex = 5;
            // 
            // lblEquipment
            // 
            lblEquipment.AutoSize = true;
            lblEquipment.Font = new Font("Segoe UI", 10F);
            lblEquipment.Location = new Point(12, 164);
            lblEquipment.Name = "lblEquipment";
            lblEquipment.Size = new Size(75, 19);
            lblEquipment.TabIndex = 6;
            lblEquipment.Text = "Equipment";
            // 
            // txtEquipment
            // 
            txtEquipment.Font = new Font("Segoe UI", 10F);
            txtEquipment.Location = new Point(140, 161);
            txtEquipment.MaxLength = 500;
            txtEquipment.Multiline = true;
            txtEquipment.Name = "txtEquipment";
            txtEquipment.Size = new Size(300, 80);
            txtEquipment.TabIndex = 7;
            // 
            // lblRentalCost
            // 
            lblRentalCost.AutoSize = true;
            lblRentalCost.Font = new Font("Segoe UI", 10F);
            lblRentalCost.Location = new Point(12, 252);
            lblRentalCost.Name = "lblRentalCost";
            lblRentalCost.Size = new Size(89, 19);
            lblRentalCost.TabIndex = 8;
            lblRentalCost.Text = "Rental Cost *";
            // 
            // numRentalCost
            // 
            numRentalCost.DecimalPlaces = 2;
            numRentalCost.Font = new Font("Segoe UI", 10F);
            numRentalCost.Location = new Point(140, 249);
            numRentalCost.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numRentalCost.Name = "numRentalCost";
            numRentalCost.Size = new Size(120, 25);
            numRentalCost.TabIndex = 9;
            numRentalCost.ThousandsSeparator = true;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 10F);
            lblStatus.Location = new Point(12, 284);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(47, 19);
            lblStatus.TabIndex = 10;
            lblStatus.Text = "Status";
            // 
            // cboStatus
            // 
            cboStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatus.Font = new Font("Segoe UI", 10F);
            cboStatus.Items.AddRange(new object[] { "Вільний", "Зайнятий", "На обслуговуванні" });
            cboStatus.Location = new Point(140, 281);
            cboStatus.Name = "cboStatus";
            cboStatus.Size = new Size(200, 25);
            cboStatus.TabIndex = 11;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.Olive;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 10F);
            btnSave.ForeColor = SystemColors.ControlLight;
            btnSave.Location = new Point(264, 320);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(80, 34);
            btnSave.TabIndex = 12;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += BtnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.Olive;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 10F);
            btnCancel.ForeColor = SystemColors.ControlLight;
            btnCancel.Location = new Point(360, 320);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(80, 34);
            btnCancel.TabIndex = 13;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += BtnCancel_Click;
            // 
            // ConferenceHallEditForm
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Khaki;
            ClientSize = new Size(468, 366);
            Controls.Add(lblHallName);
            Controls.Add(txtHallName);
            Controls.Add(lblCapacity);
            Controls.Add(numCapacity);
            Controls.Add(lblDescription);
            Controls.Add(txtDescription);
            Controls.Add(lblEquipment);
            Controls.Add(txtEquipment);
            Controls.Add(lblRentalCost);
            Controls.Add(numRentalCost);
            Controls.Add(lblStatus);
            Controls.Add(cboStatus);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            Font = new Font("Segoe UI", 10F);
            Name = "ConferenceHallEditForm";
            Text = "Conference Hall";
            ((System.ComponentModel.ISupportInitialize)numCapacity).EndInit();
            ((System.ComponentModel.ISupportInitialize)numRentalCost).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblHallName;
        private TextBox txtHallName;
        private Label lblCapacity;
        private NumericUpDown numCapacity;
        private Label lblDescription;
        private TextBox txtDescription;
        private Label lblEquipment;
        private TextBox txtEquipment;
        private Label lblRentalCost;
        private NumericUpDown numRentalCost;
        private Label lblStatus;
        private ComboBox cboStatus;
        private Button btnSave;
        private Button btnCancel;
    }
}