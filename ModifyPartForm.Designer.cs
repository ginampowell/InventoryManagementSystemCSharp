namespace InventorySystem
{
    partial class ModifyPartForm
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
            ModifyPart = new Label();
            radioInHouse = new RadioButton();
            radioOutsourced = new RadioButton();
            lblID = new Label();
            lblName = new Label();
            lblInventory = new Label();
            lblPriceCost = new Label();
            lblMax = new Label();
            lblMin = new Label();
            lblSource = new Label();
            txtID = new TextBox();
            txtName = new TextBox();
            txtInventory = new TextBox();
            txtPriceCost = new TextBox();
            txtSource = new TextBox();
            txtMax = new TextBox();
            txtMin = new TextBox();
            buttonSave = new Button();
            buttonCancel = new Button();
            label1 = new Label();
            SuspendLayout();
            // 
            // ModifyPart
            // 
            ModifyPart.AutoSize = true;
            ModifyPart.Location = new Point(37, 32);
            ModifyPart.Name = "ModifyPart";
            ModifyPart.Size = new Size(104, 25);
            ModifyPart.TabIndex = 0;
            ModifyPart.Text = "Modify Part";
            // 
            // radioInHouse
            // 
            radioInHouse.AutoSize = true;
            radioInHouse.Location = new Point(192, 28);
            radioInHouse.Name = "radioInHouse";
            radioInHouse.Size = new Size(110, 29);
            radioInHouse.TabIndex = 1;
            radioInHouse.TabStop = true;
            radioInHouse.Text = "In-House";
            radioInHouse.UseVisualStyleBackColor = true;
            radioInHouse.CheckedChanged += radioInHouse_CheckedChanged_1;
            // 
            // radioOutsourced
            // 
            radioOutsourced.AutoSize = true;
            radioOutsourced.Location = new Point(337, 28);
            radioOutsourced.Name = "radioOutsourced";
            radioOutsourced.Size = new Size(130, 29);
            radioOutsourced.TabIndex = 2;
            radioOutsourced.TabStop = true;
            radioOutsourced.Text = "Outsourced";
            radioOutsourced.UseVisualStyleBackColor = true;
            radioOutsourced.CheckedChanged += radioOutsourced_CheckedChanged;
            // 
            // lblID
            // 
            lblID.AutoSize = true;
            lblID.Location = new Point(192, 103);
            lblID.Name = "lblID";
            lblID.Size = new Size(30, 25);
            lblID.TabIndex = 3;
            lblID.Text = "ID";
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(163, 153);
            lblName.Name = "lblName";
            lblName.Size = new Size(59, 25);
            lblName.TabIndex = 4;
            lblName.Text = "Name";
            // 
            // lblInventory
            // 
            lblInventory.AutoSize = true;
            lblInventory.Location = new Point(135, 207);
            lblInventory.Name = "lblInventory";
            lblInventory.Size = new Size(87, 25);
            lblInventory.TabIndex = 5;
            lblInventory.Text = "Inventory";
            // 
            // lblPriceCost
            // 
            lblPriceCost.AutoSize = true;
            lblPriceCost.Location = new Point(130, 264);
            lblPriceCost.Name = "lblPriceCost";
            lblPriceCost.Size = new Size(92, 25);
            lblPriceCost.TabIndex = 6;
            lblPriceCost.Text = "Price/Cost";
            // 
            // lblMax
            // 
            lblMax.AutoSize = true;
            lblMax.Location = new Point(177, 326);
            lblMax.Name = "lblMax";
            lblMax.Size = new Size(45, 25);
            lblMax.TabIndex = 7;
            lblMax.Text = "Max";
            // 
            // lblMin
            // 
            lblMin.AutoSize = true;
            lblMin.Location = new Point(366, 326);
            lblMin.Name = "lblMin";
            lblMin.Size = new Size(42, 25);
            lblMin.TabIndex = 8;
            lblMin.Text = "Min";
            // 
            // lblSource
            // 
            lblSource.AutoSize = true;
            lblSource.Location = new Point(79, 392);
            lblSource.Name = "lblSource";
            lblSource.Size = new Size(101, 25);
            lblSource.TabIndex = 9;
            lblSource.Text = "Machine ID";
            // 
            // txtID
            // 
            txtID.Location = new Point(244, 103);
            txtID.Name = "txtID";
            txtID.Size = new Size(200, 31);
            txtID.TabIndex = 10;
            // 
            // txtName
            // 
            txtName.Location = new Point(244, 153);
            txtName.Name = "txtName";
            txtName.Size = new Size(200, 31);
            txtName.TabIndex = 11;
            // 
            // txtInventory
            // 
            txtInventory.Location = new Point(244, 207);
            txtInventory.Name = "txtInventory";
            txtInventory.Size = new Size(200, 31);
            txtInventory.TabIndex = 12;
            // 
            // txtPriceCost
            // 
            txtPriceCost.Location = new Point(244, 264);
            txtPriceCost.Name = "txtPriceCost";
            txtPriceCost.Size = new Size(200, 31);
            txtPriceCost.TabIndex = 13;
            // 
            // txtSource
            // 
            txtSource.Location = new Point(244, 386);
            txtSource.Name = "txtSource";
            txtSource.Size = new Size(200, 31);
            txtSource.TabIndex = 14;
            // 
            // txtMax
            // 
            txtMax.Location = new Point(244, 326);
            txtMax.Name = "txtMax";
            txtMax.Size = new Size(116, 31);
            txtMax.TabIndex = 15;
            // 
            // txtMin
            // 
            txtMin.Location = new Point(427, 326);
            txtMin.Name = "txtMin";
            txtMin.Size = new Size(116, 31);
            txtMin.TabIndex = 16;
            // 
            // buttonSave
            // 
            buttonSave.Location = new Point(355, 452);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(112, 34);
            buttonSave.TabIndex = 17;
            buttonSave.Text = "Save";
            buttonSave.UseVisualStyleBackColor = true;
            buttonSave.Click += buttonSave_Click;
            // 
            // buttonCancel
            // 
            buttonCancel.Location = new Point(494, 452);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(112, 34);
            buttonCancel.TabIndex = 18;
            buttonCancel.Text = "Cancel";
            buttonCancel.UseVisualStyleBackColor = true;
            buttonCancel.Click += buttonCancel_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(29, 28);
            label1.Name = "label1";
            label1.Size = new Size(104, 25);
            label1.TabIndex = 19;
            label1.Text = "Modify Part";
            // 
            // ModifyPartForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(667, 532);
            Controls.Add(label1);
            Controls.Add(buttonCancel);
            Controls.Add(buttonSave);
            Controls.Add(txtMin);
            Controls.Add(txtMax);
            Controls.Add(txtSource);
            Controls.Add(txtPriceCost);
            Controls.Add(txtInventory);
            Controls.Add(txtName);
            Controls.Add(txtID);
            Controls.Add(lblSource);
            Controls.Add(lblMin);
            Controls.Add(lblMax);
            Controls.Add(lblPriceCost);
            Controls.Add(lblInventory);
            Controls.Add(lblName);
            Controls.Add(lblID);
            Controls.Add(radioOutsourced);
            Controls.Add(radioInHouse);
            Name = "ModifyPartForm";
            Text = "ModifyPartForm";
            ResumeLayout(false);
            PerformLayout();
        }

        private void NewMethod()
        {
            Controls.Add(ModifyPart);
        }

        #endregion

        private Label ModifyPart;
        private RadioButton radioInHouse;
        private RadioButton radioOutsourced;
        private Label lblID;
        private new Label lblName;
        private Label lblInventory;
        private Label lblPriceCost;
        private Label lblMax;
        private Label lblMin;
        private Label lblSource;
        private TextBox txtID;
        private TextBox txtName;
        private TextBox txtInventory;
        private TextBox txtPriceCost;
        private TextBox txtSource;
        private TextBox txtMax;
        private TextBox txtMin;
        private Button buttonSave;
        private Button buttonCancel;
        private Label label1;
    }
}