namespace UI
{
    partial class PaymentEditForm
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
            lblGuestId = new Label();
            numGuestId = new NumericUpDown();
            lblReservationId = new Label();
            numReservationId = new NumericUpDown();
            lblOperationType = new Label();
            cboOperationType = new ComboBox();
            lblAmount = new Label();
            numAmount = new NumericUpDown();
            lblPaymentMethod = new Label();
            cboPaymentMethod = new ComboBox();
            lblCurrency = new Label();
            cboCurrency = new ComboBox();
            lblTransactionStatus = new Label();
            cboTransactionStatus = new ComboBox();
            lblTransactionTime = new Label();
            dtpTransactionTime = new DateTimePicker();
            btnSave = new Button();
            btnCancel = new Button();
            ((System.ComponentModel.ISupportInitialize)numGuestId).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numReservationId).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numAmount).BeginInit();
            SuspendLayout();
            // 
            // lblGuestId
            // 
            lblGuestId.AutoSize = true;
            lblGuestId.Location = new Point(12, 12);
            lblGuestId.Name = "lblGuestId";
            lblGuestId.Size = new Size(59, 15);
            lblGuestId.TabIndex = 0;
            lblGuestId.Text = "Guest ID *";
            // 
            // numGuestId
            // 
            numGuestId.Location = new Point(140, 9);
            numGuestId.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            numGuestId.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numGuestId.Name = "numGuestId";
            numGuestId.Size = new Size(120, 23);
            numGuestId.TabIndex = 1;
            numGuestId.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblReservationId
            // 
            lblReservationId.AutoSize = true;
            lblReservationId.Location = new Point(12, 44);
            lblReservationId.Name = "lblReservationId";
            lblReservationId.Size = new Size(90, 15);
            lblReservationId.TabIndex = 2;
            lblReservationId.Text = "Reservation ID *";
            // 
            // numReservationId
            // 
            numReservationId.Location = new Point(140, 41);
            numReservationId.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            numReservationId.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numReservationId.Name = "numReservationId";
            numReservationId.Size = new Size(120, 23);
            numReservationId.TabIndex = 3;
            numReservationId.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblOperationType
            // 
            lblOperationType.AutoSize = true;
            lblOperationType.Location = new Point(12, 76);
            lblOperationType.Name = "lblOperationType";
            lblOperationType.Size = new Size(88, 15);
            lblOperationType.TabIndex = 4;
            lblOperationType.Text = "Operation Type";
            // 
            // cboOperationType
            // 
            cboOperationType.DropDownStyle = ComboBoxStyle.DropDownList;
            cboOperationType.Items.AddRange(new object[] { "Оплата проживання", "Повернення грошей", "Залік", "Рахунок" });
            cboOperationType.Location = new Point(140, 73);
            cboOperationType.Name = "cboOperationType";
            cboOperationType.Size = new Size(200, 23);
            cboOperationType.TabIndex = 5;
            // 
            // lblAmount
            // 
            lblAmount.AutoSize = true;
            lblAmount.Location = new Point(12, 108);
            lblAmount.Name = "lblAmount";
            lblAmount.Size = new Size(59, 15);
            lblAmount.TabIndex = 6;
            lblAmount.Text = "Amount *";
            // 
            // numAmount
            // 
            numAmount.DecimalPlaces = 2;
            numAmount.Location = new Point(140, 105);
            numAmount.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            numAmount.Name = "numAmount";
            numAmount.Size = new Size(120, 23);
            numAmount.TabIndex = 7;
            numAmount.ThousandsSeparator = true;
            // 
            // lblPaymentMethod
            // 
            lblPaymentMethod.AutoSize = true;
            lblPaymentMethod.Location = new Point(12, 140);
            lblPaymentMethod.Name = "lblPaymentMethod";
            lblPaymentMethod.Size = new Size(99, 15);
            lblPaymentMethod.TabIndex = 8;
            lblPaymentMethod.Text = "Payment Method";
            // 
            // cboPaymentMethod
            // 
            cboPaymentMethod.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPaymentMethod.Items.AddRange(new object[] { "Карта", "Готівка", "Переведення", "Чек", "Онлайн" });
            cboPaymentMethod.Location = new Point(140, 137);
            cboPaymentMethod.Name = "cboPaymentMethod";
            cboPaymentMethod.Size = new Size(200, 23);
            cboPaymentMethod.TabIndex = 9;
            // 
            // lblCurrency
            // 
            lblCurrency.AutoSize = true;
            lblCurrency.Location = new Point(12, 172);
            lblCurrency.Name = "lblCurrency";
            lblCurrency.Size = new Size(55, 15);
            lblCurrency.TabIndex = 10;
            lblCurrency.Text = "Currency";
            // 
            // cboCurrency
            // 
            cboCurrency.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCurrency.Items.AddRange(new object[] { "UAH", "USD", "EUR", "GBP", "PLN" });
            cboCurrency.Location = new Point(140, 169);
            cboCurrency.Name = "cboCurrency";
            cboCurrency.Size = new Size(120, 23);
            cboCurrency.TabIndex = 11;
            // 
            // lblTransactionStatus
            // 
            lblTransactionStatus.AutoSize = true;
            lblTransactionStatus.Location = new Point(12, 204);
            lblTransactionStatus.Name = "lblTransactionStatus";
            lblTransactionStatus.Size = new Size(103, 15);
            lblTransactionStatus.TabIndex = 12;
            lblTransactionStatus.Text = "Transaction Status";
            // 
            // cboTransactionStatus
            // 
            cboTransactionStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTransactionStatus.Items.AddRange(new object[] { "Очікування", "Завершена", "Скасована", "Помилка" });
            cboTransactionStatus.Location = new Point(140, 201);
            cboTransactionStatus.Name = "cboTransactionStatus";
            cboTransactionStatus.Size = new Size(200, 23);
            cboTransactionStatus.TabIndex = 13;
            // 
            // lblTransactionTime
            // 
            lblTransactionTime.AutoSize = true;
            lblTransactionTime.Location = new Point(12, 236);
            lblTransactionTime.Name = "lblTransactionTime";
            lblTransactionTime.Size = new Size(98, 15);
            lblTransactionTime.TabIndex = 14;
            lblTransactionTime.Text = "Transaction Time";
            // 
            // dtpTransactionTime
            // 
            dtpTransactionTime.CustomFormat = "yyyy-MM-dd HH:mm";
            dtpTransactionTime.Format = DateTimePickerFormat.Custom;
            dtpTransactionTime.Location = new Point(140, 233);
            dtpTransactionTime.Name = "dtpTransactionTime";
            dtpTransactionTime.ShowUpDown = true;
            dtpTransactionTime.Size = new Size(200, 23);
            dtpTransactionTime.TabIndex = 15;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.Olive;
            btnSave.Font = new Font("Segoe UI", 10F);
            btnSave.ForeColor = SystemColors.ControlLight;
            btnSave.Location = new Point(260, 273);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(75, 34);
            btnSave.TabIndex = 16;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += BtnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.Olive;
            btnCancel.Font = new Font("Segoe UI", 10F);
            btnCancel.ForeColor = SystemColors.ControlLight;
            btnCancel.Location = new Point(356, 273);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(75, 34);
            btnCancel.TabIndex = 17;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += BtnCancel_Click;
            // 
            // PaymentEditForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Khaki;
            ClientSize = new Size(450, 319);
            Controls.Add(lblGuestId);
            Controls.Add(numGuestId);
            Controls.Add(lblReservationId);
            Controls.Add(numReservationId);
            Controls.Add(lblOperationType);
            Controls.Add(cboOperationType);
            Controls.Add(lblAmount);
            Controls.Add(numAmount);
            Controls.Add(lblPaymentMethod);
            Controls.Add(cboPaymentMethod);
            Controls.Add(lblCurrency);
            Controls.Add(cboCurrency);
            Controls.Add(lblTransactionStatus);
            Controls.Add(cboTransactionStatus);
            Controls.Add(lblTransactionTime);
            Controls.Add(dtpTransactionTime);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            Font = new Font("Segoe UI", 9F);
            ForeColor = SystemColors.ControlText;
            Name = "PaymentEditForm";
            Text = "Payment";
            ((System.ComponentModel.ISupportInitialize)numGuestId).EndInit();
            ((System.ComponentModel.ISupportInitialize)numReservationId).EndInit();
            ((System.ComponentModel.ISupportInitialize)numAmount).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblGuestId;
        private NumericUpDown numGuestId;
        private Label lblReservationId;
        private NumericUpDown numReservationId;
        private Label lblOperationType;
        private ComboBox cboOperationType;
        private Label lblAmount;
        private NumericUpDown numAmount;
        private Label lblPaymentMethod;
        private ComboBox cboPaymentMethod;
        private Label lblCurrency;
        private ComboBox cboCurrency;
        private Label lblTransactionStatus;
        private ComboBox cboTransactionStatus;
        private Label lblTransactionTime;
        private DateTimePicker dtpTransactionTime;
        private Button btnSave;
        private Button btnCancel;
    }
}