namespace UI
{
    partial class EmployeeSelectionForm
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
            dgvEmployees = new DataGridView();
            btnSelect = new Button();
            btnCancel = new Button();
            txtSearch = new TextBox();
            lblSearch = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvEmployees).BeginInit();
            SuspendLayout();
            // 
            // dgvEmployees
            // 
            dgvEmployees.AllowUserToAddRows = false;
            dgvEmployees.AllowUserToDeleteRows = false;
            dgvEmployees.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvEmployees.Location = new Point(12, 40);
            dgvEmployees.MultiSelect = false;
            dgvEmployees.Name = "dgvEmployees";
            dgvEmployees.ReadOnly = true;
            dgvEmployees.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEmployees.Size = new Size(560, 300);
            dgvEmployees.TabIndex = 2;
            // 
            // btnSelect
            // 
            btnSelect.BackColor = Color.Olive;
            btnSelect.Font = new Font("Segoe UI", 10F);
            btnSelect.ForeColor = SystemColors.ControlLight;
            btnSelect.Location = new Point(412, 346);
            btnSelect.Name = "btnSelect";
            btnSelect.Size = new Size(70, 35);
            btnSelect.TabIndex = 3;
            btnSelect.Text = "Select";
            btnSelect.UseVisualStyleBackColor = false;
            btnSelect.Click += BtnSelect_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.Olive;
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Font = new Font("Segoe UI", 10F);
            btnCancel.ForeColor = SystemColors.ControlLight;
            btnCancel.Location = new Point(490, 346);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(70, 35);
            btnCancel.TabIndex = 4;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(70, 9);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search by name or position...";
            txtSearch.Size = new Size(300, 23);
            txtSearch.TabIndex = 1;
            txtSearch.TextChanged += TxtSearch_TextChanged;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Location = new Point(12, 12);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(45, 15);
            lblSearch.TabIndex = 0;
            lblSearch.Text = "Search:";
            // 
            // EmployeeSelectionForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Khaki;
            ClientSize = new Size(584, 385);
            Controls.Add(lblSearch);
            Controls.Add(txtSearch);
            Controls.Add(dgvEmployees);
            Controls.Add(btnSelect);
            Controls.Add(btnCancel);
            Name = "EmployeeSelectionForm";
            Text = "Select Employee";
            ((System.ComponentModel.ISupportInitialize)dgvEmployees).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvEmployees;
        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn colFirstName;
        private DataGridViewTextBoxColumn colLastName;
        private DataGridViewTextBoxColumn colPosition;
        private DataGridViewTextBoxColumn colEmail;
        private Button btnSelect;
        private Button btnCancel;
        private TextBox txtSearch;
        private Label lblSearch;
    }
}