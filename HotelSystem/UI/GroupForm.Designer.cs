namespace UI
{
    partial class GroupForm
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
            btnRefresh = new Button();
            btnAssignHall = new Button();
            btnUnassignHall = new Button();
            btnAssignOrganizer = new Button();
            btnUnassignOrganizer = new Button();
            txtSearch = new TextBox();
            dgvGroups = new DataGridView();
            pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvGroups).BeginInit();
            SuspendLayout();
            // 
            // pnlTop
            // 
            pnlTop.BackColor = Color.Khaki;
            pnlTop.Controls.Add(btnAdd);
            pnlTop.Controls.Add(btnEdit);
            pnlTop.Controls.Add(btnDelete);
            pnlTop.Controls.Add(btnRefresh);
            pnlTop.Controls.Add(btnAssignHall);
            pnlTop.Controls.Add(btnUnassignHall);
            pnlTop.Controls.Add(btnAssignOrganizer);
            pnlTop.Controls.Add(btnUnassignOrganizer);
            pnlTop.Controls.Add(txtSearch);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Font = new Font("Segoe UI", 10F);
            pnlTop.ForeColor = SystemColors.ControlLight;
            pnlTop.Location = new Point(0, 0);
            pnlTop.Name = "pnlTop";
            pnlTop.Padding = new Padding(8);
            pnlTop.Size = new Size(1200, 48);
            pnlTop.TabIndex = 1;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.Olive;
            btnAdd.Location = new Point(8, 8);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(80, 29);
            btnAdd.TabIndex = 0;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += BtnAdd_Click;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = Color.Olive;
            btnEdit.Location = new Point(96, 8);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(80, 29);
            btnEdit.TabIndex = 1;
            btnEdit.Text = "Edit";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += BtnEdit_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.Olive;
            btnDelete.Location = new Point(184, 8);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(80, 29);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += BtnDelete_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.Olive;
            btnRefresh.Location = new Point(272, 8);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(80, 29);
            btnRefresh.TabIndex = 3;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += BtnRefresh_Click;
            // 
            // btnAssignHall
            // 
            btnAssignHall.BackColor = Color.Olive;
            btnAssignHall.Location = new Point(368, 8);
            btnAssignHall.Name = "btnAssignHall";
            btnAssignHall.Size = new Size(100, 29);
            btnAssignHall.TabIndex = 4;
            btnAssignHall.Text = "Assign Hall";
            btnAssignHall.UseVisualStyleBackColor = false;
            btnAssignHall.Click += BtnAssignHall_Click;
            // 
            // btnUnassignHall
            // 
            btnUnassignHall.BackColor = Color.Olive;
            btnUnassignHall.Location = new Point(476, 8);
            btnUnassignHall.Name = "btnUnassignHall";
            btnUnassignHall.Size = new Size(110, 29);
            btnUnassignHall.TabIndex = 5;
            btnUnassignHall.Text = "Unassign Hall";
            btnUnassignHall.UseVisualStyleBackColor = false;
            btnUnassignHall.Click += BtnUnassignHall_Click;
            // 
            // btnAssignOrganizer
            // 
            btnAssignOrganizer.BackColor = Color.Olive;
            btnAssignOrganizer.Location = new Point(594, 8);
            btnAssignOrganizer.Name = "btnAssignOrganizer";
            btnAssignOrganizer.Size = new Size(130, 29);
            btnAssignOrganizer.TabIndex = 6;
            btnAssignOrganizer.Text = "Assign Organizer";
            btnAssignOrganizer.UseVisualStyleBackColor = false;
            btnAssignOrganizer.Click += BtnAssignOrganizer_Click;
            // 
            // btnUnassignOrganizer
            // 
            btnUnassignOrganizer.BackColor = Color.Olive;
            btnUnassignOrganizer.Location = new Point(732, 8);
            btnUnassignOrganizer.Name = "btnUnassignOrganizer";
            btnUnassignOrganizer.Size = new Size(140, 29);
            btnUnassignOrganizer.TabIndex = 7;
            btnUnassignOrganizer.Text = "Unassign Organizer";
            btnUnassignOrganizer.UseVisualStyleBackColor = false;
            btnUnassignOrganizer.Click += BtnUnassignOrganizer_Click;
            // 
            // txtSearch
            // 
            txtSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtSearch.Location = new Point(920, 12);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search by name or status...";
            txtSearch.Size = new Size(250, 25);
            txtSearch.TabIndex = 8;
            txtSearch.TextChanged += TxtSearch_TextChanged;
            // 
            // dgvGroups
            // 
            dgvGroups.AllowUserToAddRows = false;
            dgvGroups.AllowUserToDeleteRows = false;
            dgvGroups.Dock = DockStyle.Fill;
            dgvGroups.Location = new Point(0, 48);
            dgvGroups.MultiSelect = false;
            dgvGroups.Name = "dgvGroups";
            dgvGroups.ReadOnly = true;
            dgvGroups.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvGroups.Size = new Size(1200, 552);
            dgvGroups.TabIndex = 0;
            dgvGroups.CellDoubleClick += DgvGroups_CellDoubleClick;
            // 
            // GroupForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1200, 600);
            Controls.Add(dgvGroups);
            Controls.Add(pnlTop);
            Name = "GroupForm";
            Text = "Groups Management";
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvGroups).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlTop;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
        private Button btnRefresh;
        private Button btnAssignHall;
        private Button btnUnassignHall;
        private Button btnAssignOrganizer;
        private Button btnUnassignOrganizer;
        private TextBox txtSearch;
        private DataGridView dgvGroups;
    }
}