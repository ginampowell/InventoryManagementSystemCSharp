using InventorySystem.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace InventorySystem
{
    public partial class AddProductForm : Form
    {

        private BindingList<Part> associatedParts = new BindingList<Part>();
        public AddProductForm()
        {
            InitializeComponent();
            SetupDataSources();
        }

        private void SetupDataSources()
        {
            dgvCandidateParts.DataSource = Inventory.AllParts;
            dgvAssociatedParts.DataSource = associatedParts;
            txtID.Text = GetNextProductID().ToString();

        }

        private int GetNextProductID()
        {
            if (Inventory.Products.Count == 0) return 1;
            return Inventory.Products.Max(p => p.ProductID) + 1;
        }

        private bool TryParseDecimal(string input, out decimal result)
        {
            return decimal.TryParse(input, out result);
        }

        private bool TryParseInt(string input, out int result)
        {
            return int.TryParse(input, out result);
        }

        private void HighlightError(TextBox textBox, string message)
        {
            textBox.BackColor = Color.Red;
        }

        private void ResetTextBoxColors()
        {
            TextBox[] inputFields = { txtName, txtInventory, txtPrice, txtMin, txtMax };
            foreach (TextBox tb in inputFields)
            {
                tb.BackColor = SystemColors.Window;
            }
        }




        private void bttnDelete_Click(object sender, EventArgs e)
        {
            if (dgvAssociatedParts.CurrentRow == null || dgvAssociatedParts.CurrentRow.DataBoundItem == null)
            {
                MessageBox.Show("Please select an Associated Part to remove.", "Selection Error", MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Error);
                return;
            }

            Part partToRemove = (Part)dgvAssociatedParts.CurrentRow.DataBoundItem;

            DialogResult result = MessageBox.Show($"Are you sure you want to remove {partToRemove.Name} from this product?", "Confirm Deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                associatedParts.Remove(partToRemove);
            }



        }



        private void bttnSave_Click(object sender, EventArgs e)
        {
            ResetTextBoxColors();

            decimal price;
            int min;
            int max;
            int inv;
            string errorMessage = "";

            bool isPriceValid = TryParseDecimal(txtPrice.Text, out price);
            if (!isPriceValid)
            {
                HighlightError(txtPrice, "Price must be a number.");
                errorMessage += "Price must be a number.\n";
            }

            bool isInvValid = TryParseInt(txtInventory.Text, out inv);
            if (!isInvValid)
            {
                HighlightError(txtInventory, "Inventory must be a whole number.");
                errorMessage += "Inventory must be a whole number.\n";
            }

            bool isMinValid = TryParseInt(txtMin.Text, out min);
            if (!isMinValid)
            {
                HighlightError(txtMin, "Min must be a whole number.");
                errorMessage += "Min must be a whole number.\n";
            }

            bool isMaxValid = TryParseInt(txtMax.Text, out max);
            if (!isMaxValid)
            {
                HighlightError(txtMax, "Max must be a whole number");
                errorMessage += "Max must be a whole number\n";
            }
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                HighlightError(txtName, "Name cannot be empty.");
                errorMessage += "Name cannot be empty\n";
            }

            if (isMinValid && isMaxValid && isInvValid)
            {
                if (min >= max)
                {
                    HighlightError(txtMin, "Min must be less than Max.");
                    HighlightError(txtMax, "Max must be greater than Min.");
                    errorMessage += "Min must be less than Max.\n Max must be greater than Min.\n";

                    isMinValid = isMaxValid = false;
                }

                if (inv < min || inv > max)
                {
                    HighlightError(txtInventory, "Inventory must be between Min and Max.");
                    errorMessage += "Inventory must be between Min and Max.\n";
                    isInvValid = false;
                }

            }


            decimal partsTotalCost = associatedParts.Sum(part => part.Price);
            if (isPriceValid && price < partsTotalCost)
            {
                HighlightError(txtPrice, "Product Price must be greater than the total cost of its Associated Parts.\n");
                errorMessage += "Product Price must be greater than the total cost of its Associated Parts.\n";
            }

            if (!string.IsNullOrWhiteSpace(errorMessage))
            {
                MessageBox.Show(errorMessage, "Validation Error!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            int productID = int.Parse(txtID.Text);

            Product newProduct = new Product
            {
                ProductID = productID,
                Name = txtName.Text,
                Price = price,
                InStock = inv,
                Min = min,
                Max = max

            };

            foreach (Part p in associatedParts)
            {
                newProduct.addAssociatedPart(p);

            }

            Inventory.addProduct(newProduct);

            this.Close();

        }


        private void bttnAdd_Click(object sender, EventArgs e)
        {
            if (dgvCandidateParts.CurrentRow == null || dgvCandidateParts.CurrentRow.DataBoundItem == null)
            {

                MessageBox.Show("Please select a Part to add.", "Selection Error", MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Error);
                return;
            }

            Part selectedPart = (Part)dgvCandidateParts.CurrentRow.DataBoundItem;
            associatedParts.Add(selectedPart);
        }

        private void bttnCancel_Click(object sender, EventArgs e)
        {

            DialogResult result = MessageBox.Show(
                "Are you sure you want to cancel? All data will be lost.",
                "Confirm Cancel",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void bttnSearch_Click(object sender, EventArgs e)
        {
            string searchTerm = txtSearch.Text;

            BindingList<Part> results = Inventory.SearchParts(searchTerm);
            dgvCandidateParts.DataSource = results;

            if (results.Count == 0 && !string.IsNullOrWhiteSpace(searchTerm))
            {
                MessageBox.Show("No parts found matching your search criteria.", "Search Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }

}
