namespace InventorySystem
{
    partial class AddProductForm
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
            label1 = new Label();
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
            label2 = new Label();
            label3 = new Label();
            bttnSearch = new Button();
            txtSearch = new TextBox();
            bttnAdd = new Button();
            bttnDelete = new Button();
            bttnSave = new Button();
            bttnCancel = new Button();
            dgvCandidateParts = new DataGridView();
            dgvAssociatedParts = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvCandidateParts).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvAssociatedParts).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(41, 41);
            label1.Name = "label1";
            label1.Size = new Size(113, 25);
            label1.TabIndex = 0;
            label1.Text = "Add Product";
            // 
            // lblID
            // 
            lblID.AutoSize = true;
            lblID.Location = new Point(41, 228);
            lblID.Name = "lblID";
            lblID.Size = new Size(30, 25);
            lblID.TabIndex = 1;
            lblID.Text = "ID";
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(41, 281);
            lblName.Name = "lblName";
            lblName.Size = new Size(59, 25);
            lblName.TabIndex = 2;
            lblName.Text = "Name";
            // 
            // lblInventory
            // 
            lblInventory.AutoSize = true;
            lblInventory.Location = new Point(37, 336);
            lblInventory.Name = "lblInventory";
            lblInventory.Size = new Size(87, 25);
            lblInventory.TabIndex = 3;
            lblInventory.Text = "Inventory";
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.Location = new Point(37, 395);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(49, 25);
            lblPrice.TabIndex = 4;
            lblPrice.Text = "Price";
            // 
            // lblMax
            // 
            lblMax.AutoSize = true;
            lblMax.Location = new Point(41, 460);
            lblMax.Name = "lblMax";
            lblMax.Size = new Size(45, 25);
            lblMax.TabIndex = 5;
            lblMax.Text = "Max";
            // 
            // lblMin
            // 
            lblMin.AutoSize = true;
            lblMin.Location = new Point(247, 460);
            lblMin.Name = "lblMin";
            lblMin.Size = new Size(42, 25);
            lblMin.TabIndex = 6;
            lblMin.Text = "Min";
            // 
            // txtID
            // 
            txtID.Location = new Point(162, 225);
            txtID.Name = "txtID";
            txtID.Size = new Size(214, 31);
            txtID.TabIndex = 7;
            // 
            // txtName
            // 
            txtName.Location = new Point(162, 278);
            txtName.Name = "txtName";
            txtName.Size = new Size(214, 31);
            txtName.TabIndex = 8;
            // 
            // txtInventory
            // 
            txtInventory.Location = new Point(162, 330);
            txtInventory.Name = "txtInventory";
            txtInventory.Size = new Size(214, 31);
            txtInventory.TabIndex = 9;
            // 
            // txtPrice
            // 
            txtPrice.Location = new Point(162, 389);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(214, 31);
            txtPrice.TabIndex = 10;
            // 
            // txtMax
            // 
            txtMax.Location = new Point(102, 454);
            txtMax.Name = "txtMax";
            txtMax.Size = new Size(129, 31);
            txtMax.TabIndex = 11;
            // 
            // txtMin
            // 
            txtMin.Location = new Point(305, 454);
            txtMin.Name = "txtMin";
            txtMin.Size = new Size(129, 31);
            txtMin.TabIndex = 12;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(591, 136);
            label2.Name = "label2";
            label2.Size = new Size(160, 25);
            label2.TabIndex = 13;
            label2.Text = "All Candidate Parts";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(591, 408);
            label3.Name = "label3";
            label3.Size = new Size(279, 25);
            label3.TabIndex = 14;
            label3.Text = "Parts Associated with this Product";
            // 
            // bttnSearch
            // 
            bttnSearch.Location = new Point(878, 89);
            bttnSearch.Name = "bttnSearch";
            bttnSearch.Size = new Size(112, 34);
            bttnSearch.TabIndex = 15;
            bttnSearch.Text = "Search";
            bttnSearch.UseVisualStyleBackColor = true;
            bttnSearch.Click += bttnSearch_Click;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(1019, 89);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(301, 31);
            txtSearch.TabIndex = 16;
            // 
            // bttnAdd
            // 
            bttnAdd.Location = new Point(1206, 374);
            bttnAdd.Name = "bttnAdd";
            bttnAdd.Size = new Size(112, 34);
            bttnAdd.TabIndex = 17;
            bttnAdd.Text = "Add";
            bttnAdd.UseVisualStyleBackColor = true;
            bttnAdd.Click += bttnAdd_Click;
            // 
            // bttnDelete
            // 
            bttnDelete.Location = new Point(1208, 655);
            bttnDelete.Name = "bttnDelete";
            bttnDelete.Size = new Size(112, 34);
            bttnDelete.TabIndex = 18;
            bttnDelete.Text = "Delete";
            bttnDelete.UseVisualStyleBackColor = true;
            bttnDelete.Click += bttnDelete_Click;
            // 
            // bttnSave
            // 
            bttnSave.Location = new Point(1057, 706);
            bttnSave.Name = "bttnSave";
            bttnSave.Size = new Size(112, 34);
            bttnSave.TabIndex = 19;
            bttnSave.Text = "Save";
            bttnSave.UseVisualStyleBackColor = true;
            bttnSave.Click += bttnSave_Click;
            // 
            // bttnCancel
            // 
            bttnCancel.Location = new Point(1208, 706);
            bttnCancel.Name = "bttnCancel";
            bttnCancel.Size = new Size(112, 34);
            bttnCancel.TabIndex = 20;
            bttnCancel.Text = "Cancel";
            bttnCancel.UseVisualStyleBackColor = true;
            bttnCancel.Click += bttnCancel_Click;
            // 
            // dgvCandidateParts
            // 
            dgvCandidateParts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCandidateParts.Location = new Point(591, 167);
            dgvCandidateParts.Name = "dgvCandidateParts";
            dgvCandidateParts.RowHeadersWidth = 62;
            dgvCandidateParts.Size = new Size(727, 193);
            dgvCandidateParts.TabIndex = 21;
            // 
            // dgvAssociatedParts
            // 
            dgvAssociatedParts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAssociatedParts.Location = new Point(591, 441);
            dgvAssociatedParts.Name = "dgvAssociatedParts";
            dgvAssociatedParts.RowHeadersWidth = 62;
            dgvAssociatedParts.Size = new Size(727, 194);
            dgvAssociatedParts.TabIndex = 22;
            // 
            // AddProductForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1397, 764);
            Controls.Add(dgvAssociatedParts);
            Controls.Add(dgvCandidateParts);
            Controls.Add(bttnCancel);
            Controls.Add(bttnSave);
            Controls.Add(bttnDelete);
            Controls.Add(bttnAdd);
            Controls.Add(txtSearch);
            Controls.Add(bttnSearch);
            Controls.Add(label3);
            Controls.Add(label2);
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
            Controls.Add(label1);
            Name = "AddProductForm";
            Text = "AddProductForm";
            ((System.ComponentModel.ISupportInitialize)dgvCandidateParts).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvAssociatedParts).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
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
        private Label label2;
        private Label label3;
        private Button bttnSearch;
        private TextBox txtSearch;
        private Button bttnAdd;
        private Button bttnDelete;
        private Button bttnSave;
        private Button bttnCancel;
        private DataGridView dgvCandidateParts;
        private DataGridView dgvAssociatedParts;
    }
}