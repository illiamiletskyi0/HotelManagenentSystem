namespace UI
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlSidebar = new Panel();
            btnExit = new Button();
            btnConferenceHalls = new Button();
            btnWorkShifts = new Button();
            btnPayments = new Button();
            btnMaintenanceRequests = new Button();
            btnCleanings = new Button();
            btnEmployees = new Button();
            btnGroups = new Button();
            btnServices = new Button();
            btnKeyCards = new Button();
            btnGuests = new Button();
            btnRooms = new Button();
            btnReservations = new Button();
            pnlMainContent = new Panel();
            pictureBox1 = new PictureBox();
            pnlSidebar.SuspendLayout();
            pnlMainContent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = Color.BlanchedAlmond;
            pnlSidebar.Controls.Add(btnExit);
            pnlSidebar.Controls.Add(btnConferenceHalls);
            pnlSidebar.Controls.Add(btnWorkShifts);
            pnlSidebar.Controls.Add(btnPayments);
            pnlSidebar.Controls.Add(btnMaintenanceRequests);
            pnlSidebar.Controls.Add(btnCleanings);
            pnlSidebar.Controls.Add(btnEmployees);
            pnlSidebar.Controls.Add(btnGroups);
            pnlSidebar.Controls.Add(btnServices);
            pnlSidebar.Controls.Add(btnKeyCards);
            pnlSidebar.Controls.Add(btnGuests);
            pnlSidebar.Controls.Add(btnRooms);
            pnlSidebar.Controls.Add(btnReservations);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(174, 548);
            pnlSidebar.TabIndex = 0;
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.Olive;
            btnExit.Dock = DockStyle.Bottom;
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.Font = new Font("Segoe UI", 10F);
            btnExit.ForeColor = SystemColors.ControlLight;
            btnExit.Location = new Point(0, 508);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(174, 40);
            btnExit.TabIndex = 10;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += BtnExit_Click;
            // 
            // btnConferenceHalls
            // 
            btnConferenceHalls.BackColor = Color.Olive;
            btnConferenceHalls.Dock = DockStyle.Top;
            btnConferenceHalls.FlatStyle = FlatStyle.Flat;
            btnConferenceHalls.Font = new Font("Segoe UI", 10F);
            btnConferenceHalls.ForeColor = SystemColors.ControlLight;
            btnConferenceHalls.Location = new Point(0, 448);
            btnConferenceHalls.Name = "btnConferenceHalls";
            btnConferenceHalls.Size = new Size(174, 40);
            btnConferenceHalls.TabIndex = 13;
            btnConferenceHalls.Text = "Conference Halls";
            btnConferenceHalls.TextAlign = ContentAlignment.MiddleLeft;
            btnConferenceHalls.UseVisualStyleBackColor = false;
            btnConferenceHalls.Click += BtnConferenceHalls_Click;
            // 
            // btnWorkShifts
            // 
            btnWorkShifts.BackColor = Color.Olive;
            btnWorkShifts.Dock = DockStyle.Top;
            btnWorkShifts.FlatStyle = FlatStyle.Flat;
            btnWorkShifts.Font = new Font("Segoe UI", 10F);
            btnWorkShifts.ForeColor = SystemColors.ControlLight;
            btnWorkShifts.Location = new Point(0, 408);
            btnWorkShifts.Name = "btnWorkShifts";
            btnWorkShifts.Size = new Size(174, 40);
            btnWorkShifts.TabIndex = 12;
            btnWorkShifts.Text = "Work Shifts";
            btnWorkShifts.TextAlign = ContentAlignment.MiddleLeft;
            btnWorkShifts.UseVisualStyleBackColor = false;
            btnWorkShifts.Click += BtnWorkShifts_Click;
            // 
            // btnPayments
            // 
            btnPayments.BackColor = Color.Olive;
            btnPayments.Dock = DockStyle.Top;
            btnPayments.FlatStyle = FlatStyle.Flat;
            btnPayments.Font = new Font("Segoe UI", 10F);
            btnPayments.ForeColor = SystemColors.ControlLight;
            btnPayments.Location = new Point(0, 368);
            btnPayments.Name = "btnPayments";
            btnPayments.Size = new Size(174, 40);
            btnPayments.TabIndex = 8;
            btnPayments.Text = "Payments";
            btnPayments.TextAlign = ContentAlignment.MiddleLeft;
            btnPayments.UseVisualStyleBackColor = false;
            btnPayments.Click += BtnPayments_Click;
            // 
            // btnMaintenanceRequests
            // 
            btnMaintenanceRequests.BackColor = Color.Olive;
            btnMaintenanceRequests.Dock = DockStyle.Top;
            btnMaintenanceRequests.FlatStyle = FlatStyle.Flat;
            btnMaintenanceRequests.Font = new Font("Segoe UI", 10F);
            btnMaintenanceRequests.ForeColor = SystemColors.ControlLight;
            btnMaintenanceRequests.Location = new Point(0, 328);
            btnMaintenanceRequests.Name = "btnMaintenanceRequests";
            btnMaintenanceRequests.Size = new Size(174, 40);
            btnMaintenanceRequests.TabIndex = 6;
            btnMaintenanceRequests.Text = "Maintenance";
            btnMaintenanceRequests.TextAlign = ContentAlignment.MiddleLeft;
            btnMaintenanceRequests.UseVisualStyleBackColor = false;
            btnMaintenanceRequests.Click += BtnMaintenanceRequests_Click;
            // 
            // btnCleanings
            // 
            btnCleanings.BackColor = Color.Olive;
            btnCleanings.Dock = DockStyle.Top;
            btnCleanings.FlatStyle = FlatStyle.Flat;
            btnCleanings.Font = new Font("Segoe UI", 10F);
            btnCleanings.ForeColor = SystemColors.ControlLight;
            btnCleanings.Location = new Point(0, 288);
            btnCleanings.Name = "btnCleanings";
            btnCleanings.Size = new Size(174, 40);
            btnCleanings.TabIndex = 5;
            btnCleanings.Text = "Cleanings";
            btnCleanings.TextAlign = ContentAlignment.MiddleLeft;
            btnCleanings.UseVisualStyleBackColor = false;
            btnCleanings.Click += BtnCleanings_Click;
            // 
            // btnEmployees
            // 
            btnEmployees.BackColor = Color.Olive;
            btnEmployees.Dock = DockStyle.Top;
            btnEmployees.FlatStyle = FlatStyle.Flat;
            btnEmployees.Font = new Font("Segoe UI", 10F);
            btnEmployees.ForeColor = SystemColors.ControlLight;
            btnEmployees.Location = new Point(0, 248);
            btnEmployees.Name = "btnEmployees";
            btnEmployees.Size = new Size(174, 40);
            btnEmployees.TabIndex = 4;
            btnEmployees.Text = "Employees";
            btnEmployees.TextAlign = ContentAlignment.MiddleLeft;
            btnEmployees.UseVisualStyleBackColor = false;
            btnEmployees.Click += BtnEmployees_Click;
            // 
            // btnGroups
            // 
            btnGroups.BackColor = Color.Olive;
            btnGroups.Dock = DockStyle.Top;
            btnGroups.FlatStyle = FlatStyle.Flat;
            btnGroups.Font = new Font("Segoe UI", 10F);
            btnGroups.ForeColor = SystemColors.ControlLight;
            btnGroups.Location = new Point(0, 208);
            btnGroups.Name = "btnGroups";
            btnGroups.Size = new Size(174, 40);
            btnGroups.TabIndex = 11;
            btnGroups.Text = "Groups";
            btnGroups.TextAlign = ContentAlignment.MiddleLeft;
            btnGroups.UseVisualStyleBackColor = false;
            btnGroups.Click += BtnGroups_Click;
            // 
            // btnServices
            // 
            btnServices.BackColor = Color.Olive;
            btnServices.Dock = DockStyle.Top;
            btnServices.FlatStyle = FlatStyle.Flat;
            btnServices.Font = new Font("Segoe UI", 10F);
            btnServices.ForeColor = SystemColors.ControlLight;
            btnServices.Location = new Point(0, 168);
            btnServices.Name = "btnServices";
            btnServices.Size = new Size(174, 40);
            btnServices.TabIndex = 9;
            btnServices.Text = "Services";
            btnServices.TextAlign = ContentAlignment.MiddleLeft;
            btnServices.UseVisualStyleBackColor = false;
            btnServices.Click += BtnServices_Click;
            // 
            // btnKeyCards
            // 
            btnKeyCards.BackColor = Color.Olive;
            btnKeyCards.Dock = DockStyle.Top;
            btnKeyCards.FlatStyle = FlatStyle.Flat;
            btnKeyCards.Font = new Font("Segoe UI", 10F);
            btnKeyCards.ForeColor = SystemColors.ControlLight;
            btnKeyCards.Location = new Point(0, 126);
            btnKeyCards.Name = "btnKeyCards";
            btnKeyCards.Size = new Size(174, 42);
            btnKeyCards.TabIndex = 7;
            btnKeyCards.Text = "Key Cards";
            btnKeyCards.TextAlign = ContentAlignment.MiddleLeft;
            btnKeyCards.UseVisualStyleBackColor = false;
            btnKeyCards.Click += BtnKeyCards_Click;
            // 
            // btnGuests
            // 
            btnGuests.BackColor = Color.Olive;
            btnGuests.Dock = DockStyle.Top;
            btnGuests.FlatStyle = FlatStyle.Flat;
            btnGuests.Font = new Font("Segoe UI", 10F);
            btnGuests.ForeColor = SystemColors.ControlLight;
            btnGuests.Location = new Point(0, 81);
            btnGuests.Name = "btnGuests";
            btnGuests.Size = new Size(174, 45);
            btnGuests.TabIndex = 2;
            btnGuests.Text = "Guests";
            btnGuests.TextAlign = ContentAlignment.MiddleLeft;
            btnGuests.UseVisualStyleBackColor = false;
            btnGuests.Click += BtnGuests_Click;
            // 
            // btnRooms
            // 
            btnRooms.BackColor = Color.Olive;
            btnRooms.Dock = DockStyle.Top;
            btnRooms.FlatStyle = FlatStyle.Flat;
            btnRooms.Font = new Font("Segoe UI", 10F);
            btnRooms.ForeColor = SystemColors.ControlLight;
            btnRooms.Location = new Point(0, 40);
            btnRooms.Name = "btnRooms";
            btnRooms.Size = new Size(174, 41);
            btnRooms.TabIndex = 1;
            btnRooms.Text = "Rooms";
            btnRooms.TextAlign = ContentAlignment.MiddleLeft;
            btnRooms.UseVisualStyleBackColor = false;
            btnRooms.Click += BtnRooms_Click;
            // 
            // btnReservations
            // 
            btnReservations.BackColor = Color.Olive;
            btnReservations.Dock = DockStyle.Top;
            btnReservations.FlatStyle = FlatStyle.Flat;
            btnReservations.Font = new Font("Segoe UI", 10F);
            btnReservations.ForeColor = SystemColors.ControlLight;
            btnReservations.Location = new Point(0, 0);
            btnReservations.Name = "btnReservations";
            btnReservations.Size = new Size(174, 40);
            btnReservations.TabIndex = 3;
            btnReservations.Text = "Reservations";
            btnReservations.TextAlign = ContentAlignment.MiddleLeft;
            btnReservations.UseVisualStyleBackColor = false;
            btnReservations.Click += BtnReservations_Click;
            // 
            // pnlMainContent
            // 
            pnlMainContent.BackColor = Color.Khaki;
            pnlMainContent.Controls.Add(pictureBox1);
            pnlMainContent.Dock = DockStyle.Fill;
            pnlMainContent.Location = new Point(174, 0);
            pnlMainContent.Name = "pnlMainContent";
            pnlMainContent.Size = new Size(480, 548);
            pnlMainContent.TabIndex = 1;
            // 
            // pictureBox1
            // 
            pictureBox1.Dock = DockStyle.Fill;
            pictureBox1.Image = Properties.Resources.IntroduceImage;
            pictureBox1.Location = new Point(0, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(480, 548);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(654, 548);
            Controls.Add(pnlMainContent);
            Controls.Add(pnlSidebar);
            Name = "MainForm";
            Text = "Hotel Management System";
            pnlSidebar.ResumeLayout(false);
            pnlMainContent.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlSidebar;
        private Button btnRooms;
        private Button btnGuests;
        private Button btnReservations;
        private Button btnEmployees;
        private Button btnCleanings;
        private Button btnMaintenanceRequests;
        private Button btnPayments;
        private Button btnKeyCards;
        private Button btnServices;
        private Button btnWorkShifts;
        private Button btnGroups;
        private Button btnConferenceHalls;
        private Button btnExit;
        private Panel pnlMainContent;
        private PictureBox pictureBox1;
    }
}