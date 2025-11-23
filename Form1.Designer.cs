namespace InventorySystem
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
            label2 = new Label();
            label3 = new Label();
            partsDataGridView = new DataGridView();
            productsDataGridView = new DataGridView();
            bttnSearchParts = new Button();
            bttnSearchProducts = new Button();
            txtSearchParts = new TextBox();
            txtSearchProducts = new TextBox();
            bttnAddParts = new Button();
            bttnModifyParts = new Button();
            bttnDeleteParts = new Button();
            bttnAddProducts = new Button();
            bttnModifyProducts = new Button();
            bttnDeleteProducts = new Button();
            button9 = new Button();
            ((System.ComponentModel.ISupportInitialize)partsDataGridView).BeginInit();
            ((System.ComponentModel.ISupportInitialize)productsDataGridView).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(259, 25);
            label1.TabIndex = 0;
            label1.Text = "Inventory Management System";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(54, 142);
            label2.Name = "label2";
            label2.Size = new Size(50, 25);
            label2.TabIndex = 1;
            label2.Text = "Parts";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(683, 142);
            label3.Name = "label3";
            label3.Size = new Size(82, 25);
            label3.TabIndex = 2;
            label3.Text = "Products";
            // 
            // partsDataGridView
            // 
            partsDataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            partsDataGridView.Location = new Point(54, 184);
            partsDataGridView.Name = "partsDataGridView";
            partsDataGridView.RowHeadersWidth = 62;
            partsDataGridView.Size = new Size(568, 170);
            partsDataGridView.TabIndex = 3;
            // 
            // productsDataGridView
            // 
            productsDataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            productsDataGridView.Location = new Point(683, 184);
            productsDataGridView.Name = "productsDataGridView";
            productsDataGridView.RowHeadersWidth = 62;
            productsDataGridView.Size = new Size(568, 170);
            productsDataGridView.TabIndex = 4;
            // 
            // bttnSearchParts
            // 
            bttnSearchParts.Location = new Point(285, 124);
            bttnSearchParts.Name = "bttnSearchParts";
            bttnSearchParts.Size = new Size(74, 33);
            bttnSearchParts.TabIndex = 5;
            bttnSearchParts.Text = "Search";
            bttnSearchParts.UseVisualStyleBackColor = true;
            bttnSearchParts.Click += bttnSearchParts_Click;
            // 
            // bttnSearchProducts
            // 
            bttnSearchProducts.Location = new Point(918, 122);
            bttnSearchProducts.Name = "bttnSearchProducts";
            bttnSearchProducts.Size = new Size(74, 33);
            bttnSearchProducts.TabIndex = 6;
            bttnSearchProducts.Text = "Search";
            bttnSearchProducts.UseVisualStyleBackColor = true;
            bttnSearchProducts.Click += bttnSearchProducts_Click;
            // 
            // txtSearchParts
            // 
            txtSearchParts.Location = new Point(380, 124);
            txtSearchParts.Name = "txtSearchParts";
            txtSearchParts.Size = new Size(242, 31);
            txtSearchParts.TabIndex = 7;
            // 
            // txtSearchProducts
            // 
            txtSearchProducts.Location = new Point(1009, 122);
            txtSearchProducts.Name = "txtSearchProducts";
            txtSearchProducts.Size = new Size(242, 31);
            txtSearchProducts.TabIndex = 8;
            // 
            // bttnAddParts
            // 
            bttnAddParts.Location = new Point(274, 369);
            bttnAddParts.Name = "bttnAddParts";
            bttnAddParts.Size = new Size(112, 34);
            bttnAddParts.TabIndex = 9;
            bttnAddParts.Text = "Add";
            bttnAddParts.UseVisualStyleBackColor = true;
            bttnAddParts.Click += bttnAddParts_Click;
            // 
            // bttnModifyParts
            // 
            bttnModifyParts.Location = new Point(392, 369);
            bttnModifyParts.Name = "bttnModifyParts";
            bttnModifyParts.Size = new Size(112, 34);
            bttnModifyParts.TabIndex = 10;
            bttnModifyParts.Text = "Modify";
            bttnModifyParts.UseVisualStyleBackColor = true;
            bttnModifyParts.Click += bttnModifyParts_Click;
            // 
            // bttnDeleteParts
            // 
            bttnDeleteParts.Location = new Point(510, 369);
            bttnDeleteParts.Name = "bttnDeleteParts";
            bttnDeleteParts.Size = new Size(112, 34);
            bttnDeleteParts.TabIndex = 11;
            bttnDeleteParts.Text = "Delete";
            bttnDeleteParts.UseVisualStyleBackColor = true;
            bttnDeleteParts.Click += bttnDeleteParts_Click;
            // 
            // bttnAddProducts
            // 
            bttnAddProducts.Location = new Point(903, 369);
            bttnAddProducts.Name = "bttnAddProducts";
            bttnAddProducts.Size = new Size(112, 34);
            bttnAddProducts.TabIndex = 12;
            bttnAddProducts.Text = "Add";
            bttnAddProducts.UseVisualStyleBackColor = true;
            bttnAddProducts.Click += bttnAddProducts_Click;
            // 
            // bttnModifyProducts
            // 
            bttnModifyProducts.Location = new Point(1021, 369);
            bttnModifyProducts.Name = "bttnModifyProducts";
            bttnModifyProducts.Size = new Size(112, 34);
            bttnModifyProducts.TabIndex = 13;
            bttnModifyProducts.Text = "Modify";
            bttnModifyProducts.UseVisualStyleBackColor = true;
            bttnModifyProducts.Click += bttnModifyProducts_Click;
            // 
            // bttnDeleteProducts
            // 
            bttnDeleteProducts.Location = new Point(1139, 369);
            bttnDeleteProducts.Name = "bttnDeleteProducts";
            bttnDeleteProducts.Size = new Size(112, 34);
            bttnDeleteProducts.TabIndex = 14;
            bttnDeleteProducts.Text = "Delete";
            bttnDeleteProducts.UseVisualStyleBackColor = true;
            bttnDeleteProducts.Click += bttnDeleteProduct_Click;
            // 
            // button9
            // 
            button9.Location = new Point(1139, 442);
            button9.Name = "button9";
            button9.Size = new Size(112, 34);
            button9.TabIndex = 15;
            button9.Text = "Exit";
            button9.UseVisualStyleBackColor = true;
            button9.Click += bttnExit_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1304, 518);
            Controls.Add(button9);
            Controls.Add(bttnDeleteProducts);
            Controls.Add(bttnModifyProducts);
            Controls.Add(bttnAddProducts);
            Controls.Add(bttnDeleteParts);
            Controls.Add(bttnModifyParts);
            Controls.Add(bttnAddParts);
            Controls.Add(txtSearchProducts);
            Controls.Add(txtSearchParts);
            Controls.Add(bttnSearchProducts);
            Controls.Add(bttnSearchParts);
            Controls.Add(productsDataGridView);
            Controls.Add(partsDataGridView);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Inventory Management System";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)partsDataGridView).EndInit();
            ((System.ComponentModel.ISupportInitialize)productsDataGridView).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private DataGridView partsDataGridView;
        private DataGridView productsDataGridView;
        private Button bttnSearchParts;
        private Button bttnSearchProducts;
        private TextBox txtSearchParts;
        private TextBox txtSearchProducts;
        private Button bttnAddParts;
        private Button bttnModifyParts;
        private Button bttnDeleteParts;
        private Button bttnAddProducts;
        private Button bttnModifyProducts;
        private Button bttnDeleteProducts;
        private Button button9;
    }
}
