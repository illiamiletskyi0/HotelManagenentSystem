namespace UI
{
    partial class AssignConferenceHallForm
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
            cboConferenceHall = new ComboBox();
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
            lblTitle.Size = new Size(137, 15);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Select Conference Hall:";
            // 
            // cboConferenceHall
            // 
            cboConferenceHall.DropDownStyle = ComboBoxStyle.DropDownList;
            cboConferenceHall.Location = new Point(12, 35);
            cboConferenceHall.Name = "cboConferenceHall";
            cboConferenceHall.Size = new Size(350, 23);
            cboConferenceHall.TabIndex = 1;
            cboConferenceHall.SelectedIndexChanged += CboConferenceHall_SelectedIndexChanged;
            // 
            // lblDetails
            // 
            lblDetails.BorderStyle = BorderStyle.FixedSingle;
            lblDetails.Location = new Point(12, 70);
            lblDetails.Name = "lblDetails";
            lblDetails.Padding = new Padding(5);
            lblDetails.Size = new Size(350, 80);
            lblDetails.TabIndex = 2;
            lblDetails.Text = "Select a hall to view details";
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
            // AssignConferenceHallForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Khaki;
            ClientSize = new Size(384, 211);
            Controls.Add(lblTitle);
            Controls.Add(cboConferenceHall);
            Controls.Add(lblDetails);
            Controls.Add(btnOk);
            Controls.Add(btnCancel);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AssignConferenceHallForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Assign Conference Hall";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private ComboBox cboConferenceHall;
        private Label lblDetails;
        private Button btnOk;
        private Button btnCancel;
    }
}