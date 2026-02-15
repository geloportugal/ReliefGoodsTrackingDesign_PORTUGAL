namespace Portugal
{
    partial class Form1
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
            label1 = new Label();
            groupBox1 = new GroupBox();
            txtOfficer = new TextBox();
            txtLocation = new TextBox();
            txtCenterName = new TextBox();
            lblOfficer = new Label();
            lblLocation = new Label();
            lblCenterName = new Label();
            groupBox2 = new GroupBox();
            dtpReceived = new DateTimePicker();
            lblDate = new Label();
            nudQuantity = new NumericUpDown();
            lblQuantity = new Label();
            txtItemName = new TextBox();
            lblItemName = new Label();
            lblCategory = new Label();
            cboCategory = new ComboBox();
            groupBox3 = new GroupBox();
            cboStatus = new ComboBox();
            txtBarangay = new TextBox();
            lblStatus = new Label();
            lblBarangay = new Label();
            dgvReliefGoods = new DataGridView();
            colCenterName = new DataGridViewTextBoxColumn();
            colLocation = new DataGridViewTextBoxColumn();
            colOfficer = new DataGridViewTextBoxColumn();
            colCategory = new DataGridViewTextBoxColumn();
            colItemName = new DataGridViewTextBoxColumn();
            colQuantity = new DataGridViewTextBoxColumn();
            colDateReceived = new DataGridViewTextBoxColumn();
            colBarangay = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnClear = new Button();
            btnExit = new Button();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudQuantity).BeginInit();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReliefGoods).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(262, 20);
            label1.Name = "label1";
            label1.Size = new Size(375, 28);
            label1.TabIndex = 0;
            label1.Text = "Disaster Relief Goods Tracking System";
            label1.Click += label1_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txtOfficer);
            groupBox1.Controls.Add(txtLocation);
            groupBox1.Controls.Add(txtCenterName);
            groupBox1.Controls.Add(lblOfficer);
            groupBox1.Controls.Add(lblLocation);
            groupBox1.Controls.Add(lblCenterName);
            groupBox1.Location = new Point(48, 93);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(380, 204);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Relief Care Information";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // txtOfficer
            // 
            txtOfficer.Location = new Point(182, 154);
            txtOfficer.Name = "txtOfficer";
            txtOfficer.Size = new Size(192, 30);
            txtOfficer.TabIndex = 5;
            // 
            // txtLocation
            // 
            txtLocation.Location = new Point(182, 95);
            txtLocation.Name = "txtLocation";
            txtLocation.Size = new Size(192, 30);
            txtLocation.TabIndex = 4;
            // 
            // txtCenterName
            // 
            txtCenterName.Location = new Point(182, 35);
            txtCenterName.Name = "txtCenterName";
            txtCenterName.Size = new Size(192, 30);
            txtCenterName.TabIndex = 3;
            // 
            // lblOfficer
            // 
            lblOfficer.AutoSize = true;
            lblOfficer.Location = new Point(6, 161);
            lblOfficer.Name = "lblOfficer";
            lblOfficer.Size = new Size(143, 23);
            lblOfficer.TabIndex = 2;
            lblOfficer.Text = "Officer-in-Charge";
            lblOfficer.Click += label4_Click;
            // 
            // lblLocation
            // 
            lblLocation.AutoSize = true;
            lblLocation.Location = new Point(6, 102);
            lblLocation.Name = "lblLocation";
            lblLocation.Size = new Size(75, 23);
            lblLocation.TabIndex = 1;
            lblLocation.Text = "Location";
            // 
            // lblCenterName
            // 
            lblCenterName.AutoSize = true;
            lblCenterName.Location = new Point(6, 42);
            lblCenterName.Name = "lblCenterName";
            lblCenterName.Size = new Size(158, 23);
            lblCenterName.TabIndex = 0;
            lblCenterName.Text = "Relief Center Name";
            lblCenterName.Click += label2_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(dtpReceived);
            groupBox2.Controls.Add(lblDate);
            groupBox2.Controls.Add(nudQuantity);
            groupBox2.Controls.Add(lblQuantity);
            groupBox2.Controls.Add(txtItemName);
            groupBox2.Controls.Add(lblItemName);
            groupBox2.Controls.Add(lblCategory);
            groupBox2.Controls.Add(cboCategory);
            groupBox2.Location = new Point(54, 343);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(380, 204);
            groupBox2.TabIndex = 2;
            groupBox2.TabStop = false;
            groupBox2.Text = "Goods Inventory Entry";
            groupBox2.Enter += groupBox2_Enter;
            // 
            // dtpReceived
            // 
            dtpReceived.Location = new Point(182, 154);
            dtpReceived.Name = "dtpReceived";
            dtpReceived.Size = new Size(192, 30);
            dtpReceived.TabIndex = 11;
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.Location = new Point(6, 160);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(118, 23);
            lblDate.TabIndex = 10;
            lblDate.Text = "Date Received";
            // 
            // nudQuantity
            // 
            nudQuantity.Location = new Point(182, 118);
            nudQuantity.Name = "nudQuantity";
            nudQuantity.Size = new Size(192, 30);
            nudQuantity.TabIndex = 9;
            // 
            // lblQuantity
            // 
            lblQuantity.AutoSize = true;
            lblQuantity.Location = new Point(6, 125);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Size = new Size(76, 23);
            lblQuantity.TabIndex = 8;
            lblQuantity.Text = "Quantity";
            lblQuantity.Click += lblQuantity_Click;
            // 
            // txtItemName
            // 
            txtItemName.Location = new Point(182, 82);
            txtItemName.Name = "txtItemName";
            txtItemName.Size = new Size(192, 30);
            txtItemName.TabIndex = 6;
            // 
            // lblItemName
            // 
            lblItemName.AutoSize = true;
            lblItemName.Location = new Point(6, 89);
            lblItemName.Name = "lblItemName";
            lblItemName.Size = new Size(96, 23);
            lblItemName.TabIndex = 7;
            lblItemName.Text = "Item Name";
            lblItemName.Click += label2_Click_2;
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.Location = new Point(6, 48);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(119, 23);
            lblCategory.TabIndex = 6;
            lblCategory.Text = "Item Category";
            lblCategory.Click += label2_Click_1;
            // 
            // cboCategory
            // 
            cboCategory.FormattingEnabled = true;
            cboCategory.Items.AddRange(new object[] { "Food Packs", "Drinking Water", "Medical Supplies", "Clothing", "Hygiene Kits" });
            cboCategory.Location = new Point(182, 45);
            cboCategory.Name = "cboCategory";
            cboCategory.Size = new Size(192, 31);
            cboCategory.TabIndex = 0;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(cboStatus);
            groupBox3.Controls.Add(txtBarangay);
            groupBox3.Controls.Add(lblStatus);
            groupBox3.Controls.Add(lblBarangay);
            groupBox3.Location = new Point(468, 93);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(380, 150);
            groupBox3.TabIndex = 6;
            groupBox3.TabStop = false;
            groupBox3.Text = "Distribution Status";
            groupBox3.Enter += groupBox3_Enter;
            // 
            // cboStatus
            // 
            cboStatus.FormattingEnabled = true;
            cboStatus.Items.AddRange(new object[] { "In Storage", "Ready for Distribution", "Distributed" });
            cboStatus.Location = new Point(182, 94);
            cboStatus.Name = "cboStatus";
            cboStatus.Size = new Size(192, 31);
            cboStatus.TabIndex = 6;
            // 
            // txtBarangay
            // 
            txtBarangay.Location = new Point(182, 35);
            txtBarangay.Name = "txtBarangay";
            txtBarangay.Size = new Size(192, 30);
            txtBarangay.TabIndex = 3;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(6, 102);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(150, 23);
            lblStatus.TabIndex = 1;
            lblStatus.Text = "Distribution Status";
            // 
            // lblBarangay
            // 
            lblBarangay.AutoSize = true;
            lblBarangay.Location = new Point(6, 42);
            lblBarangay.Name = "lblBarangay";
            lblBarangay.Size = new Size(173, 23);
            lblBarangay.TabIndex = 0;
            lblBarangay.Text = "Destination Barangay";
            // 
            // dgvReliefGoods
            // 
            dgvReliefGoods.AllowUserToAddRows = false;
            dgvReliefGoods.AllowUserToDeleteRows = false;
            dgvReliefGoods.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReliefGoods.Columns.AddRange(new DataGridViewColumn[] { colCenterName, colLocation, colOfficer, colCategory, colItemName, colQuantity, colDateReceived, colBarangay, colStatus });
            dgvReliefGoods.Location = new Point(468, 285);
            dgvReliefGoods.MultiSelect = false;
            dgvReliefGoods.Name = "dgvReliefGoods";
            dgvReliefGoods.ReadOnly = true;
            dgvReliefGoods.RowHeadersVisible = false;
            dgvReliefGoods.RowHeadersWidth = 51;
            dgvReliefGoods.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReliefGoods.Size = new Size(380, 262);
            dgvReliefGoods.TabIndex = 7;
            // 
            // colCenterName
            // 
            colCenterName.HeaderText = "Center Name";
            colCenterName.MinimumWidth = 6;
            colCenterName.Name = "colCenterName";
            colCenterName.ReadOnly = true;
            colCenterName.Width = 125;
            // 
            // colLocation
            // 
            colLocation.HeaderText = "Location";
            colLocation.MinimumWidth = 6;
            colLocation.Name = "colLocation";
            colLocation.ReadOnly = true;
            colLocation.Width = 125;
            // 
            // colOfficer
            // 
            colOfficer.HeaderText = "Officer-In-Charge";
            colOfficer.MinimumWidth = 6;
            colOfficer.Name = "colOfficer";
            colOfficer.ReadOnly = true;
            colOfficer.Width = 125;
            // 
            // colCategory
            // 
            colCategory.HeaderText = "Item Category";
            colCategory.MinimumWidth = 6;
            colCategory.Name = "colCategory";
            colCategory.ReadOnly = true;
            colCategory.Width = 125;
            // 
            // colItemName
            // 
            colItemName.HeaderText = "Item Name";
            colItemName.MinimumWidth = 6;
            colItemName.Name = "colItemName";
            colItemName.ReadOnly = true;
            colItemName.Width = 125;
            // 
            // colQuantity
            // 
            colQuantity.HeaderText = "Quantity";
            colQuantity.MinimumWidth = 6;
            colQuantity.Name = "colQuantity";
            colQuantity.ReadOnly = true;
            colQuantity.Width = 125;
            // 
            // colDateReceived
            // 
            colDateReceived.HeaderText = "Date Received";
            colDateReceived.MinimumWidth = 6;
            colDateReceived.Name = "colDateReceived";
            colDateReceived.ReadOnly = true;
            colDateReceived.Width = 125;
            // 
            // colBarangay
            // 
            colBarangay.HeaderText = "Destination Barangay";
            colBarangay.MinimumWidth = 6;
            colBarangay.Name = "colBarangay";
            colBarangay.ReadOnly = true;
            colBarangay.Width = 125;
            // 
            // colStatus
            // 
            colStatus.HeaderText = "Distribution Status";
            colStatus.MinimumWidth = 6;
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;
            colStatus.Width = 125;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(44, 592);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(143, 50);
            btnAdd.TabIndex = 8;
            btnAdd.Text = "Add Record";
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(262, 592);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(143, 50);
            btnUpdate.TabIndex = 9;
            btnUpdate.Text = "Update Record";
            btnUpdate.UseVisualStyleBackColor = true;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(482, 592);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(143, 50);
            btnClear.TabIndex = 10;
            btnClear.Text = "Clear Fields";
            btnClear.UseVisualStyleBackColor = true;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(701, 592);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(143, 50);
            btnExit.TabIndex = 11;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 686);
            Controls.Add(btnExit);
            Controls.Add(btnClear);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(dgvReliefGoods);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(label1);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Disaster Relief Goods Tracking System";
            Load += Form1_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudQuantity).EndInit();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReliefGoods).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private GroupBox groupBox1;
        private Label lblCenterName;
        private Label lblLocation;
        private Label lblOfficer;
        private TextBox txtOfficer;
        private TextBox txtLocation;
        private TextBox txtCenterName;
        private GroupBox groupBox2;
        private Label lblCategory;
        private ComboBox cboCategory;
        private Label lblItemName;
        private TextBox txtItemName;
        private NumericUpDown nudQuantity;
        private Label lblQuantity;
        private DateTimePicker dtpReceived;
        private Label lblDate;
        private GroupBox groupBox3;
        private TextBox txtBarangay;
        private Label lblStatus;
        private Label lblBarangay;
        private ComboBox cboStatus;
        private DataGridView dgvReliefGoods;
        private DataGridViewTextBoxColumn colCenterName;
        private DataGridViewTextBoxColumn colLocation;
        private DataGridViewTextBoxColumn colOfficer;
        private DataGridViewTextBoxColumn colCategory;
        private DataGridViewTextBoxColumn colItemName;
        private DataGridViewTextBoxColumn colQuantity;
        private DataGridViewTextBoxColumn colDateReceived;
        private DataGridViewTextBoxColumn colBarangay;
        private DataGridViewTextBoxColumn colStatus;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnClear;
        private Button btnExit;
    }
}
