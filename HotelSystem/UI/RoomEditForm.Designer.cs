namespace UI
{
    partial class RoomEditForm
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
            lblRoomNumber = new Label();
            txtRoomNumber = new TextBox();
            lblFloor = new Label();
            numFloor = new NumericUpDown();
            lblType = new Label();
            txtType = new TextBox();
            lblMaxGuests = new Label();
            numMaxGuests = new NumericUpDown();
            lblPrice = new Label();
            numPrice = new NumericUpDown();
            lblStatus = new Label();
            cboStatus = new ComboBox();
            lblDescription = new Label();
            txtDescription = new TextBox();
            lblCharacteristics = new Label();
            txtCharacteristics = new TextBox();
            btnSave = new Button();
            btnCancel = new Button();
            ((System.ComponentModel.ISupportInitialize)numFloor).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numMaxGuests).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numPrice).BeginInit();
            SuspendLayout();
            // 
            // lblRoomNumber
            // 
            lblRoomNumber.AutoSize = true;
            lblRoomNumber.Location = new Point(12, 12);
            lblRoomNumber.Name = "lblRoomNumber";
            lblRoomNumber.Size = new Size(84, 15);
            lblRoomNumber.TabIndex = 0;
            lblRoomNumber.Text = "Room number";
            // 
            // txtRoomNumber
            // 
            txtRoomNumber.Location = new Point(120, 9);
            txtRoomNumber.Name = "txtRoomNumber";
            txtRoomNumber.Size = new Size(200, 23);
            txtRoomNumber.TabIndex = 1;
            // 
            // lblFloor
            // 
            lblFloor.AutoSize = true;
            lblFloor.Location = new Point(12, 44);
            lblFloor.Name = "lblFloor";
            lblFloor.Size = new Size(34, 15);
            lblFloor.TabIndex = 2;
            lblFloor.Text = "Floor";
            // 
            // numFloor
            // 
            numFloor.Location = new Point(120, 42);
            numFloor.Minimum = new decimal(new int[] { 10, 0, 0, int.MinValue });
            numFloor.Name = "numFloor";
            numFloor.Size = new Size(120, 23);
            numFloor.TabIndex = 3;
            // 
            // lblType
            // 
            lblType.AutoSize = true;
            lblType.Location = new Point(12, 76);
            lblType.Name = "lblType";
            lblType.Size = new Size(32, 15);
            lblType.TabIndex = 4;
            lblType.Text = "Type";
            // 
            // txtType
            // 
            txtType.Location = new Point(120, 73);
            txtType.Name = "txtType";
            txtType.Size = new Size(200, 23);
            txtType.TabIndex = 5;
            // 
            // lblMaxGuests
            // 
            lblMaxGuests.AutoSize = true;
            lblMaxGuests.Location = new Point(12, 108);
            lblMaxGuests.Name = "lblMaxGuests";
            lblMaxGuests.Size = new Size(66, 15);
            lblMaxGuests.TabIndex = 6;
            lblMaxGuests.Text = "Max guests";
            // 
            // numMaxGuests
            // 
            numMaxGuests.Location = new Point(120, 106);
            numMaxGuests.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numMaxGuests.Name = "numMaxGuests";
            numMaxGuests.Size = new Size(120, 23);
            numMaxGuests.TabIndex = 7;
            numMaxGuests.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.Location = new Point(12, 140);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(75, 15);
            lblPrice.TabIndex = 8;
            lblPrice.Text = "Price per day";
            // 
            // numPrice
            // 
            numPrice.DecimalPlaces = 2;
            numPrice.Location = new Point(120, 138);
            numPrice.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numPrice.Name = "numPrice";
            numPrice.Size = new Size(120, 23);
            numPrice.TabIndex = 9;
            numPrice.ThousandsSeparator = true;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(12, 172);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(39, 15);
            lblStatus.TabIndex = 10;
            lblStatus.Text = "Status";
            // 
            // cboStatus
            // 
            cboStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatus.Items.AddRange(new object[] { "Вільний", "Зайнятий", "Потребує ремонту" });
            cboStatus.Location = new Point(120, 169);
            cboStatus.Name = "cboStatus";
            cboStatus.Size = new Size(140, 23);
            cboStatus.TabIndex = 11;
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Location = new Point(12, 204);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(67, 15);
            lblDescription.TabIndex = 12;
            lblDescription.Text = "Description";
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(120, 201);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(360, 60);
            txtDescription.TabIndex = 13;
            // 
            // lblCharacteristics
            // 
            lblCharacteristics.AutoSize = true;
            lblCharacteristics.Location = new Point(12, 274);
            lblCharacteristics.Name = "lblCharacteristics";
            lblCharacteristics.Size = new Size(84, 15);
            lblCharacteristics.TabIndex = 14;
            lblCharacteristics.Text = "Characteristics";
            // 
            // txtCharacteristics
            // 
            txtCharacteristics.Location = new Point(120, 271);
            txtCharacteristics.Multiline = true;
            txtCharacteristics.Name = "txtCharacteristics";
            txtCharacteristics.Size = new Size(360, 60);
            txtCharacteristics.TabIndex = 15;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.Olive;
            btnSave.Font = new Font("Segoe UI", 10F);
            btnSave.ForeColor = SystemColors.ControlLight;
            btnSave.Location = new Point(324, 344);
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
            btnCancel.Location = new Point(420, 344);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(75, 34);
            btnCancel.TabIndex = 17;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += BtnCancel_Click;
            // 
            // RoomEditForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Khaki;
            ClientSize = new Size(500, 390);
            Controls.Add(lblRoomNumber);
            Controls.Add(txtRoomNumber);
            Controls.Add(lblFloor);
            Controls.Add(numFloor);
            Controls.Add(lblType);
            Controls.Add(txtType);
            Controls.Add(lblMaxGuests);
            Controls.Add(numMaxGuests);
            Controls.Add(lblPrice);
            Controls.Add(numPrice);
            Controls.Add(lblStatus);
            Controls.Add(cboStatus);
            Controls.Add(lblDescription);
            Controls.Add(txtDescription);
            Controls.Add(lblCharacteristics);
            Controls.Add(txtCharacteristics);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            Name = "RoomEditForm";
            Text = "Room";
            ((System.ComponentModel.ISupportInitialize)numFloor).EndInit();
            ((System.ComponentModel.ISupportInitialize)numMaxGuests).EndInit();
            ((System.ComponentModel.ISupportInitialize)numPrice).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblRoomNumber;
        private TextBox txtRoomNumber;
        private Label lblFloor;
        private NumericUpDown numFloor;
        private Label lblType;
        private TextBox txtType;
        private Label lblMaxGuests;
        private NumericUpDown numMaxGuests;
        private Label lblPrice;
        private NumericUpDown numPrice;
        private Label lblStatus;
        private ComboBox cboStatus;
        private Label lblDescription;
        private TextBox txtDescription;
        private Label lblCharacteristics;
        private TextBox txtCharacteristics;
        private Button btnSave;
        private Button btnCancel;
    }
}