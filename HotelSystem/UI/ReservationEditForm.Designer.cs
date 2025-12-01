namespace UI
{
    partial class ReservationEditForm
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            lblGuestId = new Label();
            numGuestId = new NumericUpDown();
            lblRoomId = new Label();
            numRoomId = new NumericUpDown();
            lblCheckInDate = new Label();
            dtpCheckInDate = new DateTimePicker();
            lblCheckOutDate = new Label();
            dtpCheckOutDate = new DateTimePicker();
            lblGuestCount = new Label();
            numGuestCount = new NumericUpDown();
            lblTariffType = new Label();
            cboTariffType = new ComboBox();
            lblStatus = new Label();
            cboStatus = new ComboBox();
            lblSpecialRequests = new Label();
            txtSpecialRequests = new TextBox();
            lblBookingSource = new Label();
            cboBookingSource = new ComboBox();
            tabControl = new TabControl();
            tabReservation = new TabPage();
            btnSave = new Button();
            btnCancel = new Button();
            tabServices = new TabPage();
            dgvServices = new DataGridView();
            colServiceName = new DataGridViewTextBoxColumn();
            colServicePrice = new DataGridViewTextBoxColumn();
            colQuantity = new DataGridViewTextBoxColumn();
            btnAddService = new Button();
            btnRemoveService = new Button();
            ((System.ComponentModel.ISupportInitialize)numGuestId).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numRoomId).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numGuestCount).BeginInit();
            tabControl.SuspendLayout();
            tabReservation.SuspendLayout();
            tabServices.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvServices).BeginInit();
            SuspendLayout();
            // 
            // lblGuestId
            // 
            lblGuestId.AutoSize = true;
            lblGuestId.Location = new Point(12, 12);
            lblGuestId.Name = "lblGuestId";
            lblGuestId.Size = new Size(45, 15);
            lblGuestId.TabIndex = 0;
            lblGuestId.Text = "Guest *";
            // 
            // numGuestId
            // 
            numGuestId.Location = new Point(120, 9);
            numGuestId.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            numGuestId.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numGuestId.Name = "numGuestId";
            numGuestId.Size = new Size(120, 23);
            numGuestId.TabIndex = 1;
            numGuestId.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblRoomId
            // 
            lblRoomId.AutoSize = true;
            lblRoomId.Location = new Point(12, 44);
            lblRoomId.Name = "lblRoomId";
            lblRoomId.Size = new Size(47, 15);
            lblRoomId.TabIndex = 2;
            lblRoomId.Text = "Room *";
            // 
            // numRoomId
            // 
            numRoomId.Location = new Point(120, 41);
            numRoomId.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            numRoomId.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numRoomId.Name = "numRoomId";
            numRoomId.Size = new Size(120, 23);
            numRoomId.TabIndex = 3;
            numRoomId.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblCheckInDate
            // 
            lblCheckInDate.AutoSize = true;
            lblCheckInDate.Location = new Point(12, 76);
            lblCheckInDate.Name = "lblCheckInDate";
            lblCheckInDate.Size = new Size(88, 15);
            lblCheckInDate.TabIndex = 4;
            lblCheckInDate.Text = "Check In Date *";
            // 
            // dtpCheckInDate
            // 
            dtpCheckInDate.Format = DateTimePickerFormat.Short;
            dtpCheckInDate.Location = new Point(120, 73);
            dtpCheckInDate.Name = "dtpCheckInDate";
            dtpCheckInDate.Size = new Size(200, 23);
            dtpCheckInDate.TabIndex = 5;
            // 
            // lblCheckOutDate
            // 
            lblCheckOutDate.AutoSize = true;
            lblCheckOutDate.Location = new Point(12, 108);
            lblCheckOutDate.Name = "lblCheckOutDate";
            lblCheckOutDate.Size = new Size(98, 15);
            lblCheckOutDate.TabIndex = 6;
            lblCheckOutDate.Text = "Check Out Date *";
            // 
            // dtpCheckOutDate
            // 
            dtpCheckOutDate.Format = DateTimePickerFormat.Short;
            dtpCheckOutDate.Location = new Point(120, 105);
            dtpCheckOutDate.Name = "dtpCheckOutDate";
            dtpCheckOutDate.Size = new Size(200, 23);
            dtpCheckOutDate.TabIndex = 7;
            // 
            // lblGuestCount
            // 
            lblGuestCount.AutoSize = true;
            lblGuestCount.Location = new Point(12, 140);
            lblGuestCount.Name = "lblGuestCount";
            lblGuestCount.Size = new Size(73, 15);
            lblGuestCount.TabIndex = 8;
            lblGuestCount.Text = "Guest Count";
            // 
            // numGuestCount
            // 
            numGuestCount.Location = new Point(120, 137);
            numGuestCount.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numGuestCount.Name = "numGuestCount";
            numGuestCount.Size = new Size(120, 23);
            numGuestCount.TabIndex = 9;
            numGuestCount.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblTariffType
            // 
            lblTariffType.AutoSize = true;
            lblTariffType.Location = new Point(12, 172);
            lblTariffType.Name = "lblTariffType";
            lblTariffType.Size = new Size(62, 15);
            lblTariffType.TabIndex = 10;
            lblTariffType.Text = "Tariff Type";
            // 
            // cboTariffType
            // 
            cboTariffType.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTariffType.Items.AddRange(new object[] { "Не гнучкий", "Гнучкий", "Неповоротний" });
            cboTariffType.Location = new Point(120, 169);
            cboTariffType.Name = "cboTariffType";
            cboTariffType.Size = new Size(140, 23);
            cboTariffType.TabIndex = 11;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(12, 204);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(39, 15);
            lblStatus.TabIndex = 12;
            lblStatus.Text = "Status";
            // 
            // cboStatus
            // 
            cboStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatus.Items.AddRange(new object[] { "Активне", "Скасована", "Завершена" });
            cboStatus.Location = new Point(120, 201);
            cboStatus.Name = "cboStatus";
            cboStatus.Size = new Size(140, 23);
            cboStatus.TabIndex = 13;
            // 
            // lblSpecialRequests
            // 
            lblSpecialRequests.AutoSize = true;
            lblSpecialRequests.Location = new Point(12, 236);
            lblSpecialRequests.Name = "lblSpecialRequests";
            lblSpecialRequests.Size = new Size(94, 15);
            lblSpecialRequests.TabIndex = 14;
            lblSpecialRequests.Text = "Special Requests";
            // 
            // txtSpecialRequests
            // 
            txtSpecialRequests.Location = new Point(120, 233);
            txtSpecialRequests.MaxLength = 500;
            txtSpecialRequests.Multiline = true;
            txtSpecialRequests.Name = "txtSpecialRequests";
            txtSpecialRequests.Size = new Size(360, 60);
            txtSpecialRequests.TabIndex = 15;
            // 
            // lblBookingSource
            // 
            lblBookingSource.AutoSize = true;
            lblBookingSource.Location = new Point(12, 306);
            lblBookingSource.Name = "lblBookingSource";
            lblBookingSource.Size = new Size(90, 15);
            lblBookingSource.TabIndex = 16;
            lblBookingSource.Text = "Booking Source";
            // 
            // cboBookingSource
            // 
            cboBookingSource.DropDownStyle = ComboBoxStyle.DropDownList;
            cboBookingSource.Items.AddRange(new object[] { "Онлайн", "Телефон", "Персонально", "Агент" });
            cboBookingSource.Location = new Point(120, 303);
            cboBookingSource.Name = "cboBookingSource";
            cboBookingSource.Size = new Size(140, 23);
            cboBookingSource.TabIndex = 17;
            // 
            // tabControl
            // 
            tabControl.Controls.Add(tabReservation);
            tabControl.Controls.Add(tabServices);
            tabControl.Dock = DockStyle.Fill;
            tabControl.Location = new Point(0, 0);
            tabControl.Name = "tabControl";
            tabControl.SelectedIndex = 0;
            tabControl.Size = new Size(495, 399);
            tabControl.TabIndex = 0;
            // 
            // tabReservation
            // 
            tabReservation.BackColor = Color.Khaki;
            tabReservation.Controls.Add(lblGuestId);
            tabReservation.Controls.Add(btnSave);
            tabReservation.Controls.Add(numGuestId);
            tabReservation.Controls.Add(btnCancel);
            tabReservation.Controls.Add(lblRoomId);
            tabReservation.Controls.Add(numRoomId);
            tabReservation.Controls.Add(lblCheckInDate);
            tabReservation.Controls.Add(dtpCheckInDate);
            tabReservation.Controls.Add(lblCheckOutDate);
            tabReservation.Controls.Add(dtpCheckOutDate);
            tabReservation.Controls.Add(lblGuestCount);
            tabReservation.Controls.Add(numGuestCount);
            tabReservation.Controls.Add(lblTariffType);
            tabReservation.Controls.Add(cboTariffType);
            tabReservation.Controls.Add(lblStatus);
            tabReservation.Controls.Add(cboStatus);
            tabReservation.Controls.Add(lblSpecialRequests);
            tabReservation.Controls.Add(txtSpecialRequests);
            tabReservation.Controls.Add(lblBookingSource);
            tabReservation.Controls.Add(cboBookingSource);
            tabReservation.Location = new Point(4, 24);
            tabReservation.Name = "tabReservation";
            tabReservation.Size = new Size(487, 371);
            tabReservation.TabIndex = 0;
            tabReservation.Text = "Reservation Details";
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.Olive;
            btnSave.Font = new Font("Segoe UI", 10F);
            btnSave.ForeColor = SystemColors.ControlLight;
            btnSave.Location = new Point(323, 330);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(75, 29);
            btnSave.TabIndex = 1;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += BtnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.Olive;
            btnCancel.Font = new Font("Segoe UI", 10F);
            btnCancel.ForeColor = SystemColors.ControlLight;
            btnCancel.Location = new Point(404, 330);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(75, 29);
            btnCancel.TabIndex = 2;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += BtnCancel_Click;
            // 
            // tabServices
            // 
            tabServices.BackColor = Color.Khaki;
            tabServices.Controls.Add(dgvServices);
            tabServices.Controls.Add(btnAddService);
            tabServices.Controls.Add(btnRemoveService);
            tabServices.Location = new Point(4, 24);
            tabServices.Name = "tabServices";
            tabServices.Size = new Size(487, 371);
            tabServices.TabIndex = 1;
            tabServices.Text = "Services";
            // 
            // dgvServices
            // 
            dgvServices.AllowUserToAddRows = false;
            dgvServices.AllowUserToDeleteRows = false;
            dgvServices.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvServices.Columns.AddRange(new DataGridViewColumn[] { colServiceName, colServicePrice, colQuantity });
            dgvServices.Location = new Point(12, 12);
            dgvServices.MultiSelect = false;
            dgvServices.Name = "dgvServices";
            dgvServices.ReadOnly = true;
            dgvServices.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvServices.Size = new Size(455, 309);
            dgvServices.TabIndex = 0;
            // 
            // colServiceName
            // 
            colServiceName.HeaderText = "Service Name";
            colServiceName.Name = "colServiceName";
            colServiceName.ReadOnly = true;
            colServiceName.Width = 200;
            // 
            // colServicePrice
            // 
            dataGridViewCellStyle1.Format = "N2";
            colServicePrice.DefaultCellStyle = dataGridViewCellStyle1;
            colServicePrice.HeaderText = "Price";
            colServicePrice.Name = "colServicePrice";
            colServicePrice.ReadOnly = true;
            colServicePrice.Width = 80;
            // 
            // colQuantity
            // 
            colQuantity.HeaderText = "Quantity";
            colQuantity.Name = "colQuantity";
            colQuantity.ReadOnly = true;
            colQuantity.Width = 60;
            // 
            // btnAddService
            // 
            btnAddService.BackColor = Color.Olive;
            btnAddService.Font = new Font("Segoe UI", 10F);
            btnAddService.ForeColor = SystemColors.ControlLight;
            btnAddService.Location = new Point(14, 334);
            btnAddService.Name = "btnAddService";
            btnAddService.Size = new Size(100, 29);
            btnAddService.TabIndex = 1;
            btnAddService.Text = "Add Service";
            btnAddService.UseVisualStyleBackColor = false;
            btnAddService.Click += BtnAddService_Click;
            // 
            // btnRemoveService
            // 
            btnRemoveService.BackColor = Color.Olive;
            btnRemoveService.Font = new Font("Segoe UI", 10F);
            btnRemoveService.ForeColor = SystemColors.ControlLight;
            btnRemoveService.Location = new Point(120, 334);
            btnRemoveService.Name = "btnRemoveService";
            btnRemoveService.Size = new Size(100, 29);
            btnRemoveService.TabIndex = 2;
            btnRemoveService.Text = "Remove Service";
            btnRemoveService.UseVisualStyleBackColor = false;
            btnRemoveService.Click += BtnRemoveService_Click;
            // 
            // ReservationEditForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Khaki;
            ClientSize = new Size(495, 399);
            Controls.Add(tabControl);
            Name = "ReservationEditForm";
            Text = "Reservation";
            ((System.ComponentModel.ISupportInitialize)numGuestId).EndInit();
            ((System.ComponentModel.ISupportInitialize)numRoomId).EndInit();
            ((System.ComponentModel.ISupportInitialize)numGuestCount).EndInit();
            tabControl.ResumeLayout(false);
            tabReservation.ResumeLayout(false);
            tabReservation.PerformLayout();
            tabServices.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvServices).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label lblGuestId;
        private NumericUpDown numGuestId;
        private Label lblRoomId;
        private NumericUpDown numRoomId;
        private Label lblCheckInDate;
        private DateTimePicker dtpCheckInDate;
        private Label lblCheckOutDate;
        private DateTimePicker dtpCheckOutDate;
        private Label lblGuestCount;
        private NumericUpDown numGuestCount;
        private Label lblTariffType;
        private ComboBox cboTariffType;
        private Label lblStatus;
        private ComboBox cboStatus;
        private Label lblSpecialRequests;
        private TextBox txtSpecialRequests;
        private Label lblBookingSource;
        private ComboBox cboBookingSource;
        private TabControl tabControl;
        private TabPage tabReservation;
        private TabPage tabServices;
        private DataGridView dgvServices;
        private DataGridViewTextBoxColumn colServiceId;
        private DataGridViewTextBoxColumn colServiceName;
        private DataGridViewTextBoxColumn colServicePrice;
        private DataGridViewTextBoxColumn colQuantity;
        private Button btnAddService;
        private Button btnRemoveService;
        private Button btnSave;
        private Button btnCancel;
    }
}