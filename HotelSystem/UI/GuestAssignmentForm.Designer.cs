namespace UI
{
    partial class GuestAssignmentForm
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
            lblKeyCard = new Label();
            txtKeyCard = new TextBox();
            lblSelectGuest = new Label();
            dgvGuests = new DataGridView();
            btnAssign = new Button();
            btnClearAssignment = new Button();
            btnCancel = new Button();
            txtSearch = new TextBox();
            lblSearch = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvGuests).BeginInit();
            SuspendLayout();
            // 
            // lblKeyCard
            // 
            lblKeyCard.AutoSize = true;
            lblKeyCard.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblKeyCard.Location = new Point(12, 12);
            lblKeyCard.Name = "lblKeyCard";
            lblKeyCard.Size = new Size(74, 19);
            lblKeyCard.TabIndex = 0;
            lblKeyCard.Text = "Key Card:";
            // 
            // txtKeyCard
            // 
            txtKeyCard.BackColor = SystemColors.ControlLight;
            txtKeyCard.Location = new Point(90, 9);
            txtKeyCard.Name = "txtKeyCard";
            txtKeyCard.ReadOnly = true;
            txtKeyCard.Size = new Size(200, 23);
            txtKeyCard.TabIndex = 1;
            // 
            // lblSelectGuest
            // 
            lblSelectGuest.AutoSize = true;
            lblSelectGuest.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblSelectGuest.Location = new Point(12, 76);
            lblSelectGuest.Name = "lblSelectGuest";
            lblSelectGuest.Size = new Size(94, 19);
            lblSelectGuest.TabIndex = 4;
            lblSelectGuest.Text = "Select Guest:";
            // 
            // dgvGuests
            // 
            dgvGuests.AllowUserToAddRows = false;
            dgvGuests.AllowUserToDeleteRows = false;
            dgvGuests.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvGuests.Location = new Point(12, 104);
            dgvGuests.MultiSelect = false;
            dgvGuests.Name = "dgvGuests";
            dgvGuests.ReadOnly = true;
            dgvGuests.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvGuests.Size = new Size(560, 280);
            dgvGuests.TabIndex = 5;
            // 
            // btnAssign
            // 
            btnAssign.BackColor = Color.Olive;
            btnAssign.Font = new Font("Segoe UI", 10F);
            btnAssign.ForeColor = SystemColors.ControlLight;
            btnAssign.Location = new Point(12, 396);
            btnAssign.Name = "btnAssign";
            btnAssign.Size = new Size(100, 28);
            btnAssign.TabIndex = 6;
            btnAssign.Text = "Assign";
            btnAssign.UseVisualStyleBackColor = false;
            btnAssign.Click += BtnAssign_Click;
            // 
            // btnClearAssignment
            // 
            btnClearAssignment.BackColor = Color.Olive;
            btnClearAssignment.Font = new Font("Segoe UI", 10F);
            btnClearAssignment.ForeColor = SystemColors.ControlLight;
            btnClearAssignment.Location = new Point(120, 396);
            btnClearAssignment.Name = "btnClearAssignment";
            btnClearAssignment.Size = new Size(130, 28);
            btnClearAssignment.TabIndex = 7;
            btnClearAssignment.Text = "Clear Assignment";
            btnClearAssignment.UseVisualStyleBackColor = false;
            btnClearAssignment.Click += BtnClearAssignment_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.Olive;
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Font = new Font("Segoe UI", 10F);
            btnCancel.ForeColor = SystemColors.ControlLight;
            btnCancel.Location = new Point(492, 396);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(80, 28);
            btnCancel.TabIndex = 8;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(90, 41);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search by name or email...";
            txtSearch.Size = new Size(200, 23);
            txtSearch.TabIndex = 3;
            txtSearch.TextChanged += TxtSearch_TextChanged;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Location = new Point(12, 44);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(45, 15);
            lblSearch.TabIndex = 2;
            lblSearch.Text = "Search:";
            // 
            // GuestAssignmentForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Khaki;
            ClientSize = new Size(584, 436);
            Controls.Add(lblKeyCard);
            Controls.Add(txtKeyCard);
            Controls.Add(lblSearch);
            Controls.Add(txtSearch);
            Controls.Add(lblSelectGuest);
            Controls.Add(dgvGuests);
            Controls.Add(btnAssign);
            Controls.Add(btnClearAssignment);
            Controls.Add(btnCancel);
            Name = "GuestAssignmentForm";
            Text = "Assign Guest to Key Card";
            ((System.ComponentModel.ISupportInitialize)dgvGuests).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblKeyCard;
        private TextBox txtKeyCard;
        private Label lblSelectGuest;
        private DataGridView dgvGuests;
        private DataGridViewTextBoxColumn colGuestId;
        private DataGridViewTextBoxColumn colFirstName;
        private DataGridViewTextBoxColumn colLastName;
        private DataGridViewTextBoxColumn colEmail;
        private DataGridViewTextBoxColumn colPhoneNumber;
        private Button btnAssign;
        private Button btnClearAssignment;
        private Button btnCancel;
        private TextBox txtSearch;
        private Label lblSearch;
    }
}