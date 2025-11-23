using InventorySystem.Models;
using System.ComponentModel;
using System.Windows.Forms;

namespace InventorySystem
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void bttnModifyParts_Click(object sender, EventArgs e)
        {
            if (partsDataGridView.CurrentRow == null)
            {
                MessageBox.Show("Please select a Part first.", "Missing Selection");
                return;
            }

            Part partToModify = (Part)partsDataGridView.CurrentRow.DataBoundItem;
            ModifyPartForm modifyPartForm = new ModifyPartForm(partToModify);
            modifyPartForm.ShowDialog();
            partsDataGridView.ClearSelection();
        }

        private void bttnModifyProducts_Click(object sender, EventArgs e)
        {
            if (productsDataGridView.CurrentRow == null)
            {
                MessageBox.Show("Please select a Product first.", "Missing Selection");
                return;
            }

            Product productToModify = (Product)productsDataGridView.CurrentRow.DataBoundItem;
            ModifyProductForm modifyProductForm = new ModifyProductForm(productToModify);
            modifyProductForm.ShowDialog();
            productsDataGridView.ClearSelection();
        }

        private void bttnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            partsDataGridView.DataSource = Inventory.AllParts;
            productsDataGridView.DataSource = Inventory.Products;
        }

        private void bttnAddParts_Click(object sender, EventArgs e)
        {
            AddPartForm addPartForm = new AddPartForm();
            addPartForm.ShowDialog();
        }

        private void bttnAddProducts_Click(object sender, EventArgs e)
        {
            AddProductForm addProductForm = new AddProductForm();
            addProductForm.ShowDialog();
        }

        private void bttnDeleteParts_Click(object sender, EventArgs e)
        {
            if (partsDataGridView.CurrentRow == null)
            {
                MessageBox.Show("Please select a part to delete.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else if (partsDataGridView.CurrentRow.DataBoundItem == null)
            {
                MessageBox.Show("Please select a part to delete.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Part partToDelete = (Part)partsDataGridView.CurrentRow.DataBoundItem;

            if (Inventory.IsPartAssociatedWithAnyProduct(partToDelete.PartID))
            {
                MessageBox.Show("This part cannot be deleted because it is associated with one or more products.",
                    "Deletion Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DialogResult result = MessageBox.Show($"Are you sure you want to delete the part: {partToDelete.Name}?",
                "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                bool success = Inventory.deletePart(partToDelete);

                if (success)
                {
                    MessageBox.Show("Deletion completed!", "Successful",
                     MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                else
                {
                    MessageBox.Show("An error occurred during deletion.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

        }

        private void bttnDeleteProduct_Click(object sender, EventArgs e)
        {
            if (productsDataGridView.CurrentRow == null)
            {
                MessageBox.Show("Please select a product to delete.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else if (productsDataGridView.CurrentRow.DataBoundItem == null)
            {
                MessageBox.Show("Please select a product to delete.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Product productToDelete = (Product)productsDataGridView.CurrentRow.DataBoundItem;

            if (productToDelete.AssociatedParts.Count > 0)
            {
                MessageBox.Show("This product cannot be deleted because it is associated with one or more parts.",
                    "Deletion Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DialogResult result = MessageBox.Show($"Are you sure you want to delete the product: {productToDelete.Name}?",
                "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                bool success = Inventory.removeProduct(productToDelete);

                if (success)
                {
                    MessageBox.Show("Deletion completed!", "Successful",
                     MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                else
                {
                    MessageBox.Show("An error occurred during deletion.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
            }
        }

        private void bttnSearchParts_Click(object sender, EventArgs e)
        {
            string searchTerm = txtSearchParts.Text;

            BindingList<Part> results = Inventory.SearchParts(searchTerm);
            partsDataGridView.DataSource = results;

            if (results.Count == 0 && !string.IsNullOrWhiteSpace(searchTerm))
            {
                MessageBox.Show("No parts found matching your search criteria.", "Search Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void bttnSearchProducts_Click(object sender, EventArgs e)
        {
            string searchTerm = txtSearchProducts.Text;

            BindingList<Product> results = Inventory.SearchProducts(searchTerm);
            productsDataGridView.DataSource = results;

            if (results.Count == 0 && !string.IsNullOrWhiteSpace (searchTerm))
            {
                MessageBox.Show("No products found using your search criteria.", "Search Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

        }
    }
}
