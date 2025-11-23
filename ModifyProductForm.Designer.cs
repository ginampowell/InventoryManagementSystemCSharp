namespace InventorySystem
{
    partial class ModifyProductForm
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
            lblModifyProduct = new Label();
            lblID = new Label();
            lblName = new Label();
            lblInventory = new Label();
            lblPrice = new Label();
            lblMax = new Label();
            lblMin = new Label();
            txtID = new TextBox();
            txtName = new TextBox();
            txtInventory = new TextBox();
            txtPrice = new TextBox();
            txtMax = new TextBox();
            txtMin = new TextBox();
            dgvCandidateParts = new DataGridView();
            dgvAssociatedParts = new DataGridView();
            bttnCancel = new Button();
            bttnSave = new Button();
            bttnDelete = new Button();
            bttnAdd = new Button();
            txtSearch = new TextBox();
            bttnSearch = new Button();
            label3 = new Label();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvCandidateParts).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvAssociatedParts).BeginInit();
            SuspendLayout();
            // 
            // lblModifyProduct
            // 
            lblModifyProduct.AutoSize = true;
            lblModifyProduct.Location = new Point(44, 45);
            lblModifyProduct.Name = "lblModifyProduct";
            lblModifyProduct.Size = new Size(136, 25);
            lblModifyProduct.TabIndex = 0;
            lblModifyProduct.Text = "Modify Product";
            // 
            // lblID
            // 
            lblID.AutoSize = true;
            lblID.Location = new Point(44, 218);
            lblID.Name = "lblID";
            lblID.Size = new Size(30, 25);
            lblID.TabIndex = 1;
            lblID.Text = "ID";
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(44, 278);
            lblName.Name = "lblName";
            lblName.Size = new Size(59, 25);
            lblName.TabIndex = 2;
            lblName.Text = "Name";
            // 
            // lblInventory
            // 
            lblInventory.AutoSize = true;
            lblInventory.Location = new Point(44, 334);
            lblInventory.Name = "lblInventory";
            lblInventory.Size = new Size(87, 25);
            lblInventory.TabIndex = 3;
            lblInventory.Text = "Inventory";
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.Location = new Point(44, 395);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(49, 25);
            lblPrice.TabIndex = 4;
            lblPrice.Text = "Price";
            // 
            // lblMax
            // 
            lblMax.AutoSize = true;
            lblMax.Location = new Point(44, 466);
            lblMax.Name = "lblMax";
            lblMax.Size = new Size(45, 25);
            lblMax.TabIndex = 5;
            lblMax.Text = "Max";
            // 
            // lblMin
            // 
            lblMin.AutoSize = true;
            lblMin.Location = new Point(250, 466);
            lblMin.Name = "lblMin";
            lblMin.Size = new Size(42, 25);
            lblMin.TabIndex = 6;
            lblMin.Text = "Min";
            // 
            // txtID
            // 
            txtID.Location = new Point(181, 212);
            txtID.Name = "txtID";
            txtID.Size = new Size(199, 31);
            txtID.TabIndex = 7;
            // 
            // txtName
            // 
            txtName.Location = new Point(181, 272);
            txtName.Name = "txtName";
            txtName.Size = new Size(199, 31);
            txtName.TabIndex = 8;
            // 
            // txtInventory
            // 
            txtInventory.Location = new Point(181, 328);
            txtInventory.Name = "txtInventory";
            txtInventory.Size = new Size(199, 31);
            txtInventory.TabIndex = 9;
            // 
            // txtPrice
            // 
            txtPrice.Location = new Point(181, 391);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(199, 31);
            txtPrice.TabIndex = 10;
            // 
            // txtMax
            // 
            txtMax.Location = new Point(105, 463);
            txtMax.Name = "txtMax";
            txtMax.Size = new Size(128, 31);
            txtMax.TabIndex = 11;
            // 
            // txtMin
            // 
            txtMin.Location = new Point(313, 463);
            txtMin.Name = "txtMin";
            txtMin.Size = new Size(128, 31);
            txtMin.TabIndex = 12;
            // 
            // dgvCandidateParts
            // 
            dgvCandidateParts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCandidateParts.Location = new Point(499, 126);
            dgvCandidateParts.Name = "dgvCandidateParts";
            dgvCandidateParts.RowHeadersWidth = 62;
            dgvCandidateParts.Size = new Size(727, 193);
            dgvCandidateParts.TabIndex = 22;
            // 
            // dgvAssociatedParts
            // 
            dgvAssociatedParts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAssociatedParts.Location = new Point(497, 394);
            dgvAssociatedParts.Name = "dgvAssociatedParts";
            dgvAssociatedParts.RowHeadersWidth = 62;
            dgvAssociatedParts.Size = new Size(727, 194);
            dgvAssociatedParts.TabIndex = 31;
            // 
            // bttnCancel
            // 
            bttnCancel.Location = new Point(1114, 659);
            bttnCancel.Name = "bttnCancel";
            bttnCancel.Size = new Size(112, 34);
            bttnCancel.TabIndex = 30;
            bttnCancel.Text = "Cancel";
            bttnCancel.UseVisualStyleBackColor = true;
            bttnCancel.Click += bttnCancel_Click;
            // 
            // bttnSave
            // 
            bttnSave.Location = new Point(963, 659);
            bttnSave.Name = "bttnSave";
            bttnSave.Size = new Size(112, 34);
            bttnSave.TabIndex = 29;
            bttnSave.Text = "Save";
            bttnSave.UseVisualStyleBackColor = true;
            bttnSave.Click += bttnSave_Click;
            // 
            // bttnDelete
            // 
            bttnDelete.Location = new Point(1114, 608);
            bttnDelete.Name = "bttnDelete";
            bttnDelete.Size = new Size(112, 34);
            bttnDelete.TabIndex = 28;
            bttnDelete.Text = "Delete";
            bttnDelete.UseVisualStyleBackColor = true;
            bttnDelete.Click += bttnDelete_Click;
            // 
            // bttnAdd
            // 
            bttnAdd.Location = new Point(1112, 327);
            bttnAdd.Name = "bttnAdd";
            bttnAdd.Size = new Size(112, 34);
            bttnAdd.TabIndex = 27;
            bttnAdd.Text = "Add";
            bttnAdd.UseVisualStyleBackColor = true;
            bttnAdd.Click += bttnAdd_Click;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(890, 64);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(301, 31);
            txtSearch.TabIndex = 26;
            // 
            // bttnSearch
            // 
            bttnSearch.Location = new Point(749, 64);
            bttnSearch.Name = "bttnSearch";
            bttnSearch.Size = new Size(112, 34);
            bttnSearch.TabIndex = 25;
            bttnSearch.Text = "Search";
            bttnSearch.UseVisualStyleBackColor = true;
            bttnSearch.Click += bttnSearch_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(497, 361);
            label3.Name = "label3";
            label3.Size = new Size(279, 25);
            label3.TabIndex = 24;
            label3.Text = "Parts Associated with this Product";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(497, 89);
            label2.Name = "label2";
            label2.Size = new Size(160, 25);
            label2.TabIndex = 23;
            label2.Text = "All Candidate Parts";
            // 
            // ModifyProductForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1280, 723);
            Controls.Add(dgvAssociatedParts);
            Controls.Add(bttnCancel);
            Controls.Add(bttnSave);
            Controls.Add(bttnDelete);
            Controls.Add(bttnAdd);
            Controls.Add(txtSearch);
            Controls.Add(bttnSearch);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(dgvCandidateParts);
            Controls.Add(txtMin);
            Controls.Add(txtMax);
            Controls.Add(txtPrice);
            Controls.Add(txtInventory);
            Controls.Add(txtName);
            Controls.Add(txtID);
            Controls.Add(lblMin);
            Controls.Add(lblMax);
            Controls.Add(lblPrice);
            Controls.Add(lblInventory);
            Controls.Add(lblName);
            Controls.Add(lblID);
            Controls.Add(lblModifyProduct);
            Name = "ModifyProductForm";
            Text = "ModifyProductForm";
            Load += ModifyProductForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvCandidateParts).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvAssociatedParts).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblModifyProduct;
        private Label lblID;
        private Label lblName;
        private Label lblInventory;
        private Label lblPrice;
        private Label lblMax;
        private Label lblMin;
        private TextBox txtID;
        private TextBox txtName;
        private TextBox txtInventory;
        private TextBox txtPrice;
        private TextBox txtMax;
        private TextBox txtMin;
        private DataGridView dgvCandidateParts;
        private DataGridView dgvAssociatedParts;
        private Button bttnCancel;
        private Button bttnSave;
        private Button bttnDelete;
        private Button bttnAdd;
        private TextBox txtSearch;
        private Button bttnSearch;
        private Label label3;
        private Label label2;
    }
}