namespace UI
{
    partial class ServiceSelectionForm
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
            dgvAvailableServices = new DataGridView();
            numQuantity = new NumericUpDown();
            lblQuantity = new Label();
            btnAdd = new Button();
            btnCancel = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvAvailableServices).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numQuantity).BeginInit();
            SuspendLayout();
            // 
            // dgvAvailableServices
            // 
            dgvAvailableServices.AllowUserToAddRows = false;
            dgvAvailableServices.AllowUserToDeleteRows = false;
            dgvAvailableServices.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvAvailableServices.Location = new Point(12, 12);
            dgvAvailableServices.MultiSelect = false;
            dgvAvailableServices.Name = "dgvAvailableServices";
            dgvAvailableServices.ReadOnly = true;
            dgvAvailableServices.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAvailableServices.Size = new Size(560, 280);
            dgvAvailableServices.TabIndex = 0;
            // 
            // numQuantity
            // 
            numQuantity.Location = new Point(80, 301);
            numQuantity.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numQuantity.Name = "numQuantity";
            numQuantity.Size = new Size(120, 23);
            numQuantity.TabIndex = 2;
            numQuantity.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblQuantity
            // 
            lblQuantity.AutoSize = true;
            lblQuantity.Location = new Point(12, 304);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Size = new Size(53, 15);
            lblQuantity.TabIndex = 1;
            lblQuantity.Text = "Quantity";
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.Olive;
            btnAdd.Font = new Font("Segoe UI", 10F);
            btnAdd.ForeColor = SystemColors.ControlLight;
            btnAdd.Location = new Point(420, 301);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(70, 27);
            btnAdd.TabIndex = 3;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += BtnAdd_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.Olive;
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Font = new Font("Segoe UI", 10F);
            btnCancel.ForeColor = SystemColors.ControlLight;
            btnCancel.Location = new Point(500, 301);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(70, 27);
            btnCancel.TabIndex = 4;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            // 
            // ServiceSelectionForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Khaki;
            ClientSize = new Size(584, 340);
            Controls.Add(dgvAvailableServices);
            Controls.Add(lblQuantity);
            Controls.Add(numQuantity);
            Controls.Add(btnAdd);
            Controls.Add(btnCancel);
            Name = "ServiceSelectionForm";
            Text = "Add Service to Reservation";
            ((System.ComponentModel.ISupportInitialize)dgvAvailableServices).EndInit();
            ((System.ComponentModel.ISupportInitialize)numQuantity).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvAvailableServices;
        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn colName;
        private DataGridViewTextBoxColumn colDescription;
        private DataGridViewTextBoxColumn colPrice;
        private NumericUpDown numQuantity;
        private Label lblQuantity;
        private Button btnAdd;
        private Button btnCancel;
    }
}