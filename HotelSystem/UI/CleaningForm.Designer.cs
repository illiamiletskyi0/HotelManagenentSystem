namespace UI
{
    partial class CleaningForm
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pnlTop = new Panel();
            btnAdd = new Button();
            btnEdit = new Button();
            btnDelete = new Button();
            btnAssignEmployee = new Button();
            btnUnassignEmployee = new Button();
            btnRefresh = new Button();
            txtSearch = new TextBox();
            dgvCleanings = new DataGridView();
            pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCleanings).BeginInit();
            SuspendLayout();
            // 
            // pnlTop
            // 
            pnlTop.BackColor = Color.Khaki;
            pnlTop.Controls.Add(btnAdd);
            pnlTop.Controls.Add(btnEdit);
            pnlTop.Controls.Add(btnDelete);
            pnlTop.Controls.Add(btnAssignEmployee);
            pnlTop.Controls.Add(btnUnassignEmployee);
            pnlTop.Controls.Add(btnRefresh);
            pnlTop.Controls.Add(txtSearch);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 0);
            pnlTop.Name = "pnlTop";
            pnlTop.Padding = new Padding(8);
            pnlTop.Size = new Size(1100, 48);
            pnlTop.TabIndex = 1;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.Olive;
            btnAdd.Font = new Font("Segoe UI", 10F);
            btnAdd.ForeColor = SystemColors.ControlLight;
            btnAdd.Location = new Point(8, 8);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(70, 29);
            btnAdd.TabIndex = 0;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += BtnAdd_Click;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = Color.Olive;
            btnEdit.Font = new Font("Segoe UI", 10F);
            btnEdit.ForeColor = SystemColors.ControlLight;
            btnEdit.Location = new Point(86, 8);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(70, 29);
            btnEdit.TabIndex = 1;
            btnEdit.Text = "Edit";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += BtnEdit_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.Olive;
            btnDelete.Font = new Font("Segoe UI", 10F);
            btnDelete.ForeColor = SystemColors.ControlLight;
            btnDelete.Location = new Point(164, 8);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(70, 29);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += BtnDelete_Click;
            // 
            // btnAssignEmployee
            // 
            btnAssignEmployee.BackColor = Color.Olive;
            btnAssignEmployee.Font = new Font("Segoe UI", 10F);
            btnAssignEmployee.ForeColor = SystemColors.ControlLight;
            btnAssignEmployee.Location = new Point(242, 8);
            btnAssignEmployee.Name = "btnAssignEmployee";
            btnAssignEmployee.Size = new Size(110, 29);
            btnAssignEmployee.TabIndex = 3;
            btnAssignEmployee.Text = "Assign Employee";
            btnAssignEmployee.UseVisualStyleBackColor = false;
            btnAssignEmployee.Click += BtnAssignEmployee_Click;
            // 
            // btnUnassignEmployee
            // 
            btnUnassignEmployee.BackColor = Color.Olive;
            btnUnassignEmployee.Font = new Font("Segoe UI", 10F);
            btnUnassignEmployee.ForeColor = SystemColors.ControlLight;
            btnUnassignEmployee.Location = new Point(360, 8);
            btnUnassignEmployee.Name = "btnUnassignEmployee";
            btnUnassignEmployee.Size = new Size(80, 29);
            btnUnassignEmployee.TabIndex = 4;
            btnUnassignEmployee.Text = "Unassign";
            btnUnassignEmployee.UseVisualStyleBackColor = false;
            btnUnassignEmployee.Click += BtnUnassignEmployee_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.Olive;
            btnRefresh.Font = new Font("Segoe UI", 10F);
            btnRefresh.ForeColor = SystemColors.ControlLight;
            btnRefresh.Location = new Point(448, 8);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(70, 29);
            btnRefresh.TabIndex = 5;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += BtnRefresh_Click;
            // 
            // txtSearch
            // 
            txtSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtSearch.Location = new Point(1200, 12);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search by room or status...";
            txtSearch.Size = new Size(250, 23);
            txtSearch.TabIndex = 6;
            txtSearch.TextChanged += TxtSearch_TextChanged;
            // 
            // dgvCleanings
            // 
            dgvCleanings.AllowUserToAddRows = false;
            dgvCleanings.AllowUserToDeleteRows = false;
            dgvCleanings.Dock = DockStyle.Fill;
            dgvCleanings.Location = new Point(0, 48);
            dgvCleanings.MultiSelect = false;
            dgvCleanings.Name = "dgvCleanings";
            dgvCleanings.ReadOnly = true;
            dgvCleanings.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCleanings.Size = new Size(1100, 502);
            dgvCleanings.TabIndex = 0;
            dgvCleanings.CellDoubleClick += DgvCleanings_CellDoubleClick;
            // 
            // CleaningForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Khaki;
            ClientSize = new Size(1100, 550);
            Controls.Add(dgvCleanings);
            Controls.Add(pnlTop);
            Name = "CleaningForm";
            Text = "Cleanings Management";
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCleanings).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlTop;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
        private Button btnAssignEmployee;
        private Button btnUnassignEmployee;
        private Button btnRefresh;
        private TextBox txtSearch;
        private DataGridView dgvCleanings;
        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn colRoomId;
        private DataGridViewTextBoxColumn colCleaningType;
        private DataGridViewTextBoxColumn colScheduledTime;
        private DataGridViewTextBoxColumn colCompletedTime;
        private DataGridViewTextBoxColumn colStatus;
        private DataGridViewTextBoxColumn colHousekeeperId;
    }
}