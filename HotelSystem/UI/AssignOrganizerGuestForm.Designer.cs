namespace UI
{
    partial class AssignOrganizerGuestForm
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
            lblTitle = new Label();
            cboGuest = new ComboBox();
            lblDetails = new Label();
            btnOk = new Button();
            btnCancel = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTitle.Location = new Point(12, 12);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(139, 15);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Select Organizer Guest:";
            // 
            // cboGuest
            // 
            cboGuest.DropDownStyle = ComboBoxStyle.DropDownList;
            cboGuest.Location = new Point(12, 35);
            cboGuest.Name = "cboGuest";
            cboGuest.Size = new Size(350, 23);
            cboGuest.TabIndex = 1;
            cboGuest.SelectedIndexChanged += CboGuest_SelectedIndexChanged;
            // 
            // lblDetails
            // 
            lblDetails.BorderStyle = BorderStyle.FixedSingle;
            lblDetails.Location = new Point(12, 70);
            lblDetails.Name = "lblDetails";
            lblDetails.Padding = new Padding(5);
            lblDetails.Size = new Size(350, 80);
            lblDetails.TabIndex = 2;
            lblDetails.Text = "Select a guest to view details";
            // 
            // btnOk
            // 
            btnOk.BackColor = Color.Olive;
            btnOk.Font = new Font("Segoe UI", 10F);
            btnOk.ForeColor = SystemColors.ControlLight;
            btnOk.Location = new Point(206, 165);
            btnOk.Name = "btnOk";
            btnOk.Size = new Size(75, 34);
            btnOk.TabIndex = 3;
            btnOk.Text = "Assign";
            btnOk.UseVisualStyleBackColor = false;
            btnOk.Click += BtnOk_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.Olive;
            btnCancel.Font = new Font("Segoe UI", 10F);
            btnCancel.ForeColor = SystemColors.ControlLight;
            btnCancel.Location = new Point(287, 165);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(75, 34);
            btnCancel.TabIndex = 4;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += BtnCancel_Click;
            // 
            // AssignOrganizerGuestForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Khaki;
            ClientSize = new Size(384, 211);
            Controls.Add(lblTitle);
            Controls.Add(cboGuest);
            Controls.Add(lblDetails);
            Controls.Add(btnOk);
            Controls.Add(btnCancel);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AssignOrganizerGuestForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Assign Organizer Guest";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private ComboBox cboGuest;
        private Label lblDetails;
        private Button btnOk;
        private Button btnCancel;
    }
}