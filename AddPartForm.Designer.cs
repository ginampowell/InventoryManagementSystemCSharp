namespace InventorySystem
{
    partial class AddPartForm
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

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTitle = new Label();
            radioInHouse = new RadioButton();
            radioOutsourced = new RadioButton();
            lblSource = new Label();
            txtSource = new TextBox();
            lblID = new Label();
            lblName = new Label();
            lblInventory = new Label();
            lblPriceCost = new Label();
            lblMax = new Label();
            lblMin = new Label();
            txtMax = new TextBox();
            txtPriceCost = new TextBox();
            txtInventory = new TextBox();
            txtName = new TextBox();
            txtID = new TextBox();
            txtMin = new TextBox();
            btnSave = new Button();
            btnCancel = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(41, 30);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(81, 25);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Add Part";
            // 
            // radioInHouse
            // 
            radioInHouse.AutoSize = true;
            radioInHouse.Checked = true;
            radioInHouse.Location = new Point(186, 30);
            radioInHouse.Name = "radioInHouse";
            radioInHouse.Size = new Size(110, 29);
            radioInHouse.TabIndex = 1;
            radioInHouse.TabStop = true;
            radioInHouse.Text = "In-House";
            radioInHouse.UseVisualStyleBackColor = true;
            radioInHouse.CheckedChanged += RadioInHouse_CheckedChanged;
            // 
            // radioOutsourced
            // 
            radioOutsourced.AutoSize = true;
            radioOutsourced.Location = new Point(318, 30);
            radioOutsourced.Name = "radioOutsourced";
            radioOutsourced.Size = new Size(130, 29);
            radioOutsourced.TabIndex = 2;
            radioOutsourced.TabStop = true;
            radioOutsourced.Text = "Outsourced";
            radioOutsourced.UseVisualStyleBackColor = true;
            radioOutsourced.CheckedChanged += outsourced_CheckedChanged;
            // 
            // lblSource
            // 
            lblSource.AutoSize = true;
            lblSource.Location = new Point(31, 409);
            lblSource.Name = "lblSource";
            lblSource.Size = new Size(101, 25);
            lblSource.TabIndex = 3;
            lblSource.Text = "Machine ID";
            // 
            // txtSource
            // 
            txtSource.Location = new Point(202, 408);
            txtSource.Name = "txtSource";
            txtSource.Size = new Size(192, 31);
            txtSource.TabIndex = 4;
            // 
            // lblID
            // 
            lblID.AutoSize = true;
            lblID.Location = new Point(150, 111);
            lblID.Name = "lblID";
            lblID.Size = new Size(30, 25);
            lblID.TabIndex = 5;
            lblID.Text = "ID";
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(121, 162);
            lblName.Name = "lblName";
            lblName.Size = new Size(59, 25);
            lblName.TabIndex = 6;
            lblName.Text = "Name";
            // 
            // lblInventory
            // 
            lblInventory.AutoSize = true;
            lblInventory.Location = new Point(93, 218);
            lblInventory.Name = "lblInventory";
            lblInventory.Size = new Size(87, 25);
            lblInventory.TabIndex = 7;
            lblInventory.Text = "Inventory";
            // 
            // lblPriceCost
            // 
            lblPriceCost.AutoSize = true;
            lblPriceCost.Location = new Point(88, 273);
            lblPriceCost.Name = "lblPriceCost";
            lblPriceCost.Size = new Size(92, 25);
            lblPriceCost.TabIndex = 8;
            lblPriceCost.Text = "Price/Cost";
            // 
            // lblMax
            // 
            lblMax.AutoSize = true;
            lblMax.Location = new Point(135, 336);
            lblMax.Name = "lblMax";
            lblMax.Size = new Size(45, 25);
            lblMax.TabIndex = 9;
            lblMax.Text = "Max";
            // 
            // lblMin
            // 
            lblMin.AutoSize = true;
            lblMin.Location = new Point(352, 336);
            lblMin.Name = "lblMin";
            lblMin.Size = new Size(42, 25);
            lblMin.TabIndex = 10;
            lblMin.Text = "Min";
            // 
            // txtMax
            // 
            txtMax.Location = new Point(202, 336);
            txtMax.Name = "txtMax";
            txtMax.Size = new Size(116, 31);
            txtMax.TabIndex = 11;
            // 
            // txtPriceCost
            // 
            txtPriceCost.Location = new Point(202, 273);
            txtPriceCost.Name = "txtPriceCost";
            txtPriceCost.Size = new Size(192, 31);
            txtPriceCost.TabIndex = 12;
            // 
            // txtInventory
            // 
            txtInventory.Location = new Point(202, 218);
            txtInventory.Name = "txtInventory";
            txtInventory.Size = new Size(192, 31);
            txtInventory.TabIndex = 13;
            // 
            // txtName
            // 
            txtName.Location = new Point(202, 162);
            txtName.Name = "txtName";
            txtName.Size = new Size(192, 31);
            txtName.TabIndex = 14;
            // 
            // txtID
            // 
            txtID.Location = new Point(202, 105);
            txtID.Name = "txtID";
            txtID.ReadOnly = true;
            txtID.Size = new Size(192, 31);
            txtID.TabIndex = 15;
            txtID.TextChanged += Tct_TextChanged;
            // 
            // txtMin
            // 
            txtMin.Location = new Point(413, 333);
            txtMin.Name = "txtMin";
            txtMin.Size = new Size(116, 31);
            txtMin.TabIndex = 16;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(366, 498);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(112, 34);
            btnSave.TabIndex = 17;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += BtnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(518, 498);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(112, 34);
            btnCancel.TabIndex = 18;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += BtnCancel_Click;
            // 
            // AddPartForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(682, 556);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(txtMin);
            Controls.Add(txtID);
            Controls.Add(txtName);
            Controls.Add(txtInventory);
            Controls.Add(txtPriceCost);
            Controls.Add(txtMax);
            Controls.Add(lblMin);
            Controls.Add(lblMax);
            Controls.Add(lblPriceCost);
            Controls.Add(lblInventory);
            Controls.Add(lblName);
            Controls.Add(lblID);
            Controls.Add(txtSource);
            Controls.Add(lblSource);
            Controls.Add(radioOutsourced);
            Controls.Add(radioInHouse);
            Controls.Add(lblTitle);
            Name = "AddPartForm";
            Text = "Add Part Form";
            Load += AddPartForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private RadioButton radioInHouse;
        private RadioButton radioOutsourced;
        private Label lblSource;
        private TextBox txtSource;
        private Label lblID;
        private Label lblName;
        private Label lblInventory;
        private Label lblPriceCost;
        private Label lblMax;
        private Label lblMin;
        private TextBox txtMax;
        private TextBox txtPriceCost;
        private TextBox txtInventory;
        private TextBox txtName;
        private TextBox txtID;
        private TextBox txtMin;
        private Button btnSave;
        private Button btnCancel;
    }
}