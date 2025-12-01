namespace UI
{
    partial class MaintenanceRequestForm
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
            btnAssignTechnician = new Button();
            btnUnassignTechnician = new Button();
            btnAssignGuest = new Button();
            btnUnassignGuest = new Button();
            btnRefresh = new Button();
            txtSearch = new TextBox();
            dgvMaintenanceRequests = new DataGridView();
            pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMaintenanceRequests).BeginInit();
            SuspendLayout();
            // 
            // pnlTop
            // 
            pnlTop.BackColor = Color.Khaki;
            pnlTop.Controls.Add(btnAdd);
            pnlTop.Controls.Add(btnEdit);
            pnlTop.Controls.Add(btnDelete);
            pnlTop.Controls.Add(btnAssignTechnician);
            pnlTop.Controls.Add(btnUnassignTechnician);
            pnlTop.Controls.Add(btnAssignGuest);
            pnlTop.Controls.Add(btnUnassignGuest);
            pnlTop.Controls.Add(btnRefresh);
            pnlTop.Controls.Add(txtSearch);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 0);
            pnlTop.Name = "pnlTop";
            pnlTop.Padding = new Padding(8);
            pnlTop.Size = new Size(1300, 50);
            pnlTop.TabIndex = 1;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.Olive;
            btnAdd.Font = new Font("Segoe UI", 10F);
            btnAdd.ForeColor = SystemColors.ControlLight;
            btnAdd.Location = new Point(8, 8);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(70, 27);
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
            btnEdit.Size = new Size(70, 27);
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
            btnDelete.Size = new Size(70, 27);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += BtnDelete_Click;
            // 
            // btnAssignTechnician
            // 
            btnAssignTechnician.BackColor = Color.Olive;
            btnAssignTechnician.Font = new Font("Segoe UI", 10F);
            btnAssignTechnician.ForeColor = SystemColors.ControlLight;
            btnAssignTechnician.Location = new Point(242, 8);
            btnAssignTechnician.Name = "btnAssignTechnician";
            btnAssignTechnician.Size = new Size(120, 27);
            btnAssignTechnician.TabIndex = 3;
            btnAssignTechnician.Text = "Assign Technician";
            btnAssignTechnician.UseVisualStyleBackColor = false;
            btnAssignTechnician.Click += BtnAssignTechnician_Click;
            // 
            // btnUnassignTechnician
            // 
            btnUnassignTechnician.BackColor = Color.Olive;
            btnUnassignTechnician.Font = new Font("Segoe UI", 10F);
            btnUnassignTechnician.ForeColor = SystemColors.ControlLight;
            btnUnassignTechnician.Location = new Point(370, 8);
            btnUnassignTechnician.Name = "btnUnassignTechnician";
            btnUnassignTechnician.Size = new Size(100, 27);
            btnUnassignTechnician.TabIndex = 4;
            btnUnassignTechnician.Text = "Unassign Tech";
            btnUnassignTechnician.UseVisualStyleBackColor = false;
            btnUnassignTechnician.Click += BtnUnassignTechnician_Click;
            // 
            // btnAssignGuest
            // 
            btnAssignGuest.BackColor = Color.Olive;
            btnAssignGuest.Font = new Font("Segoe UI", 10F);
            btnAssignGuest.ForeColor = SystemColors.ControlLight;
            btnAssignGuest.Location = new Point(478, 8);
            btnAssignGuest.Name = "btnAssignGuest";
            btnAssignGuest.Size = new Size(100, 27);
            btnAssignGuest.TabIndex = 5;
            btnAssignGuest.Text = "Assign Guest";
            btnAssignGuest.UseVisualStyleBackColor = false;
            btnAssignGuest.Click += BtnAssignGuest_Click;
            // 
            // btnUnassignGuest
            // 
            btnUnassignGuest.BackColor = Color.Olive;
            btnUnassignGuest.Font = new Font("Segoe UI", 10F);
            btnUnassignGuest.ForeColor = SystemColors.ControlLight;
            btnUnassignGuest.Location = new Point(586, 8);
            btnUnassignGuest.Name = "btnUnassignGuest";
            btnUnassignGuest.Size = new Size(110, 27);
            btnUnassignGuest.TabIndex = 6;
            btnUnassignGuest.Text = "Unassign Guest";
            btnUnassignGuest.UseVisualStyleBackColor = false;
            btnUnassignGuest.Click += BtnUnassignGuest_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.Olive;
            btnRefresh.Font = new Font("Segoe UI", 10F);
            btnRefresh.ForeColor = SystemColors.ControlLight;
            btnRefresh.Location = new Point(704, 8);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(70, 27);
            btnRefresh.TabIndex = 7;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += BtnRefresh_Click;
            // 
            // txtSearch
            // 
            txtSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtSearch.Location = new Point(1400, 12);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search by room, priority, or status...";
            txtSearch.Size = new Size(280, 23);
            txtSearch.TabIndex = 8;
            txtSearch.TextChanged += TxtSearch_TextChanged;
            // 
            // dgvMaintenanceRequests
            // 
            dgvMaintenanceRequests.AllowUserToAddRows = false;
            dgvMaintenanceRequests.AllowUserToDeleteRows = false;
            dgvMaintenanceRequests.Dock = DockStyle.Fill;
            dgvMaintenanceRequests.Location = new Point(0, 50);
            dgvMaintenanceRequests.MultiSelect = false;
            dgvMaintenanceRequests.Name = "dgvMaintenanceRequests";
            dgvMaintenanceRequests.ReadOnly = true;
            dgvMaintenanceRequests.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMaintenanceRequests.Size = new Size(1300, 500);
            dgvMaintenanceRequests.TabIndex = 0;
            dgvMaintenanceRequests.CellDoubleClick += DgvMaintenanceRequests_CellDoubleClick;
            // 
            // MaintenanceRequestForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1300, 550);
            Controls.Add(dgvMaintenanceRequests);
            Controls.Add(pnlTop);
            Name = "MaintenanceRequestForm";
            Text = "Maintenance Requests Management";
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMaintenanceRequests).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlTop;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
        private Button btnAssignTechnician;
        private Button btnUnassignTechnician;
        private Button btnAssignGuest;
        private Button btnUnassignGuest;
        private Button btnRefresh;
        private TextBox txtSearch;
        private DataGridView dgvMaintenanceRequests;
        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn colRoomId;
        private DataGridViewTextBoxColumn colProblemDescription;
        private DataGridViewTextBoxColumn colPriority;
        private DataGridViewTextBoxColumn colStatus;
        private DataGridViewTextBoxColumn colTechnicianId;
        private DataGridViewTextBoxColumn colGuestId;
        private DataGridViewTextBoxColumn colCreatedTime;
    }
}