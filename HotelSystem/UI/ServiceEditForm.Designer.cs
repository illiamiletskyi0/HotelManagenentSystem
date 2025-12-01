namespace UI
{
    partial class ServiceEditForm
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
            lblName = new Label();
            txtName = new TextBox();
            lblDescription = new Label();
            txtDescription = new TextBox();
            lblExecutionTime = new Label();
            txtExecutionTime = new TextBox();
            lblStatus = new Label();
            cboStatus = new ComboBox();
            lblPrice = new Label();
            numPrice = new NumericUpDown();
            btnSave = new Button();
            btnCancel = new Button();
            ((System.ComponentModel.ISupportInitialize)numPrice).BeginInit();
            SuspendLayout();
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(12, 12);
            lblName.Name = "lblName";
            lblName.Size = new Size(87, 15);
            lblName.TabIndex = 0;
            lblName.Text = "Service Name *";
            // 
            // txtName
            // 
            txtName.Location = new Point(120, 9);
            txtName.MaxLength = 100;
            txtName.Name = "txtName";
            txtName.Size = new Size(300, 23);
            txtName.TabIndex = 1;
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Location = new Point(12, 44);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(67, 15);
            lblDescription.TabIndex = 2;
            lblDescription.Text = "Description";
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(120, 41);
            txtDescription.MaxLength = 200;
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(300, 80);
            txtDescription.TabIndex = 3;
            // 
            // lblExecutionTime
            // 
            lblExecutionTime.AutoSize = true;
            lblExecutionTime.Location = new Point(12, 132);
            lblExecutionTime.Name = "lblExecutionTime";
            lblExecutionTime.Size = new Size(88, 15);
            lblExecutionTime.TabIndex = 4;
            lblExecutionTime.Text = "Execution Time";
            // 
            // txtExecutionTime
            // 
            txtExecutionTime.Location = new Point(120, 129);
            txtExecutionTime.MaxLength = 100;
            txtExecutionTime.Name = "txtExecutionTime";
            txtExecutionTime.PlaceholderText = "e.g., 30 min, 1 hour";
            txtExecutionTime.Size = new Size(300, 23);
            txtExecutionTime.TabIndex = 5;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(12, 164);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(39, 15);
            lblStatus.TabIndex = 6;
            lblStatus.Text = "Status";
            // 
            // cboStatus
            // 
            cboStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatus.Items.AddRange(new object[] { "Доступна", "Недоступна", "На обслуговуванні" });
            cboStatus.Location = new Point(120, 161);
            cboStatus.Name = "cboStatus";
            cboStatus.Size = new Size(200, 23);
            cboStatus.TabIndex = 7;
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.Location = new Point(12, 196);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(41, 15);
            lblPrice.TabIndex = 8;
            lblPrice.Text = "Price *";
            // 
            // numPrice
            // 
            numPrice.DecimalPlaces = 2;
            numPrice.Location = new Point(120, 193);
            numPrice.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            numPrice.Name = "numPrice";
            numPrice.Size = new Size(120, 23);
            numPrice.TabIndex = 9;
            numPrice.ThousandsSeparator = true;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.Olive;
            btnSave.Font = new Font("Segoe UI", 10F);
            btnSave.ForeColor = SystemColors.ControlLight;
            btnSave.Location = new Point(249, 232);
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
            btnCancel.Location = new Point(345, 232);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(75, 34);
            btnCancel.TabIndex = 11;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += BtnCancel_Click;
            // 
            // ServiceEditForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Khaki;
            ClientSize = new Size(432, 278);
            Controls.Add(lblName);
            Controls.Add(txtName);
            Controls.Add(lblDescription);
            Controls.Add(txtDescription);
            Controls.Add(lblExecutionTime);
            Controls.Add(txtExecutionTime);
            Controls.Add(lblStatus);
            Controls.Add(cboStatus);
            Controls.Add(lblPrice);
            Controls.Add(numPrice);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            Name = "ServiceEditForm";
            Text = "Service";
            ((System.ComponentModel.ISupportInitialize)numPrice).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblName;
        private TextBox txtName;
        private Label lblDescription;
        private TextBox txtDescription;
        private Label lblExecutionTime;
        private TextBox txtExecutionTime;
        private Label lblStatus;
        private ComboBox cboStatus;
        private Label lblPrice;
        private NumericUpDown numPrice;
        private Button btnSave;
        private Button btnCancel;
    }
}