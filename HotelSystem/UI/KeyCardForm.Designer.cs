using Data.Models;

namespace UI
{
    partial class KeyCardForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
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
            btnAssignGuest = new Button();
            btnUnassignGuest = new Button();
            btnRefresh = new Button();
            txtSearch = new TextBox();
            dgvKeyCards = new DataGridView();
            pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvKeyCards).BeginInit();
            SuspendLayout();
            // 
            // pnlTop
            // 
            pnlTop.BackColor = Color.Khaki;
            pnlTop.Controls.Add(btnAdd);
            pnlTop.Controls.Add(btnEdit);
            pnlTop.Controls.Add(btnDelete);
            pnlTop.Controls.Add(btnAssignGuest);
            pnlTop.Controls.Add(btnUnassignGuest);
            pnlTop.Controls.Add(btnRefresh);
            pnlTop.Controls.Add(txtSearch);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 0);
            pnlTop.Name = "pnlTop";
            pnlTop.Padding = new Padding(8);
            pnlTop.Size = new Size(937, 48);
            pnlTop.TabIndex = 1;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.Olive;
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
            // btnAssignGuest
            // 
            btnAssignGuest.BackColor = Color.Olive;
            btnAssignGuest.Font = new Font("Segoe UI", 10F);
            btnAssignGuest.ForeColor = SystemColors.ControlLight;
            btnAssignGuest.Location = new Point(272, 8);
            btnAssignGuest.Name = "btnAssignGuest";
            btnAssignGuest.Size = new Size(100, 29);
            btnAssignGuest.TabIndex = 3;
            btnAssignGuest.Text = "Assign Guest";
            btnAssignGuest.UseVisualStyleBackColor = false;
            btnAssignGuest.Click += BtnAssignGuest_Click;
            // 
            // btnUnassignGuest
            // 
            btnUnassignGuest.BackColor = Color.Olive;
            btnUnassignGuest.Font = new Font("Segoe UI", 10F);
            btnUnassignGuest.ForeColor = SystemColors.ControlLight;
            btnUnassignGuest.Location = new Point(380, 8);
            btnUnassignGuest.Name = "btnUnassignGuest";
            btnUnassignGuest.Size = new Size(80, 29);
            btnUnassignGuest.TabIndex = 4;
            btnUnassignGuest.Text = "Unassign";
            btnUnassignGuest.UseVisualStyleBackColor = false;
            btnUnassignGuest.Click += BtnUnassignGuest_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.Olive;
            btnRefresh.Font = new Font("Segoe UI", 10F);
            btnRefresh.ForeColor = SystemColors.ControlLight;
            btnRefresh.Location = new Point(468, 8);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(80, 29);
            btnRefresh.TabIndex = 5;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += BtnRefresh_Click;
            // 
            // txtSearch
            // 
            txtSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtSearch.Location = new Point(1037, 12);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search by card code or room...";
            txtSearch.Size = new Size(250, 23);
            txtSearch.TabIndex = 6;
            txtSearch.TextChanged += TxtSearch_TextChanged;
            // 
            // dgvKeyCards
            // 
            dgvKeyCards.AllowUserToAddRows = false;
            dgvKeyCards.AllowUserToDeleteRows = false;
            dgvKeyCards.Dock = DockStyle.Fill;
            dgvKeyCards.Location = new Point(0, 48);
            dgvKeyCards.MultiSelect = false;
            dgvKeyCards.Name = "dgvKeyCards";
            dgvKeyCards.ReadOnly = true;
            dgvKeyCards.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKeyCards.Size = new Size(937, 452);
            dgvKeyCards.TabIndex = 0;
            dgvKeyCards.CellDoubleClick += DgvKeyCards_CellDoubleClick;
            dgvKeyCards.CellFormatting += DgvKeyCards_CellFormatting;
            // 
            // KeyCardForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(937, 500);
            Controls.Add(dgvKeyCards);
            Controls.Add(pnlTop);
            Name = "KeyCardForm";
            Text = "Key Cards Management";
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvKeyCards).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlTop;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
        private Button btnAssignGuest;
        private Button btnUnassignGuest;
        private Button btnRefresh;
        private TextBox txtSearch;
        private DataGridView dgvKeyCards;
        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn colCardCode;
        private DataGridViewTextBoxColumn colRoomId;
        private DataGridViewTextBoxColumn colGuestId;
        private DataGridViewTextBoxColumn colStatus;
        private DataGridViewTextBoxColumn colActivationDate;
        private DataGridViewTextBoxColumn colExpiryDate;
    }
}