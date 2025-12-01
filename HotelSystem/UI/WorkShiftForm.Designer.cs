namespace UI
{
    partial class WorkShiftForm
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
            txtSearch = new TextBox();
            dgvWorkShifts = new DataGridView();
            pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvWorkShifts).BeginInit();
            SuspendLayout();
            // 
            // pnlTop
            // 
            pnlTop.BackColor = Color.BlanchedAlmond;
            pnlTop.Controls.Add(btnAdd);
            pnlTop.Controls.Add(btnEdit);
            pnlTop.Controls.Add(btnDelete);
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
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI", 10F);
            btnAdd.ForeColor = SystemColors.ControlLight;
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
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.Font = new Font("Segoe UI", 10F);
            btnEdit.ForeColor = SystemColors.ControlLight;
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
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 10F);
            btnDelete.ForeColor = SystemColors.ControlLight;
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
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Segoe UI", 10F);
            btnRefresh.ForeColor = SystemColors.ControlLight;
            btnRefresh.Location = new Point(272, 8);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(80, 29);
            btnRefresh.TabIndex = 3;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += BtnRefresh_Click;
            // 
            // txtSearch
            // 
            txtSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtSearch.Location = new Point(1200, 12);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search by employee or floor...";
            txtSearch.Size = new Size(250, 25);
            txtSearch.TabIndex = 4;
            txtSearch.TextChanged += TxtSearch_TextChanged;
            // 
            // dgvWorkShifts
            // 
            dgvWorkShifts.AllowUserToAddRows = false;
            dgvWorkShifts.AllowUserToDeleteRows = false;
            dgvWorkShifts.Dock = DockStyle.Fill;
            dgvWorkShifts.Location = new Point(0, 48);
            dgvWorkShifts.MultiSelect = false;
            dgvWorkShifts.Name = "dgvWorkShifts";
            dgvWorkShifts.ReadOnly = true;
            dgvWorkShifts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvWorkShifts.Size = new Size(1100, 502);
            dgvWorkShifts.TabIndex = 0;
            dgvWorkShifts.CellDoubleClick += DgvWorkShifts_CellDoubleClick;
            // 
            // WorkShiftForm
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Khaki;
            ClientSize = new Size(1100, 550);
            Controls.Add(dgvWorkShifts);
            Controls.Add(pnlTop);
            Font = new Font("Segoe UI", 10F);
            Name = "WorkShiftForm";
            Text = "Work Shifts Management";
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvWorkShifts).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlTop;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
        private Button btnRefresh;
        private TextBox txtSearch;
        private DataGridView dgvWorkShifts;
        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn colEmployeeId;
        private DataGridViewTextBoxColumn colShiftDate;
        private DataGridViewTextBoxColumn colShiftType;
        private DataGridViewTextBoxColumn colStartTime;
        private DataGridViewTextBoxColumn colEndTime;
        private DataGridViewTextBoxColumn colFloor;
        private DataGridViewTextBoxColumn colStatus;
    }
}