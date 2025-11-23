using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using InventorySystem.Models;

namespace InventorySystem
{

    public partial class ModifyPartForm : Form
    {
        public Part CurrentPart { get; set; }
        public ModifyPartForm()
        {
            InitializeComponent();
        }

        public ModifyPartForm(Part partToModify)
        {
            InitializeComponent();
            CurrentPart = partToModify;
            LoadPartData(CurrentPart);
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
            TextBox[] inputFields = { txtName, txtInventory, txtPriceCost, txtMin, txtMax, txtSource };
            foreach (TextBox tb in inputFields)
            {
                tb.BackColor = SystemColors.Window;
            }
        }




        private void LoadPartData(Part part)
        {
            txtID.Text = part.PartID.ToString();
            txtName.Text = part.Name;
            txtInventory.Text = part.InStock.ToString();
            txtPriceCost.Text = part.Price.ToString();
            txtMin.Text = part.Min.ToString();
            txtMax.Text = part.Max.ToString();

            if (part is InHouse inhousePart)
            {
                radioInHouse.Checked = true;
                lblSource.Text = "Machine ID";
                txtSource.Text = inhousePart.MachineID.ToString();
            }

            else if (part is Outsourced outsourcedPart)
            { 
                radioOutsourced.Checked = true;
                lblSource.Text = "Company Name";
                txtSource.Text = outsourcedPart.CompanyName;
            }


        }



        private void buttonSave_Click(object sender, EventArgs e)
        {
            ResetTextBoxColors();

            decimal price;
            int min;
            int max;
            int inv;
            string errorMessage = "";

            bool isPriceValid = TryParseDecimal(txtPriceCost.Text, out price);
            if (!isPriceValid)
            {
                HighlightError(txtPriceCost, "Price must be a number.");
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

            bool isSourceValid = true;

            if (radioInHouse.Checked)
            {
                if (!int.TryParse(txtSource.Text, out int machineID))
                {
                    HighlightError(txtSource, "Machine ID must be a valid whole number.");
                    errorMessage += "Machine ID must be a valid whole number.";
                    isSourceValid = false;

                }
            }

            else if (radioOutsourced.Checked)
            {
                if (string.IsNullOrWhiteSpace(txtSource.Text))
                {
                    HighlightError(txtSource, "Company Name cannot be empty.");
                    errorMessage += "Company Name cannot be empty.";

                    isSourceValid = false;
                }
            }

            bool hasError = !isPriceValid || !isInvValid || !isMinValid || !isMaxValid || !isSourceValid || string.IsNullOrWhiteSpace(txtName.Text);

            if (hasError)
            {
                MessageBox.Show("Please correct the highlighted errors before saving.", "Validation Error!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int partID = CurrentPart.PartID;
            Part updatedPart;

            if (radioInHouse.Checked)
            {
                updatedPart = new InHouse
                {
                    PartID = partID,
                    Name = txtName.Text,
                    Price = price,
                    InStock = (int)inv,
                    Min = (int)min,
                    Max = (int)max,
                    MachineID = int.Parse(txtSource.Text)
                };


            }

            else
            {
                updatedPart = new Outsourced
                {
                    PartID = partID,
                    Name = txtName.Text,
                    Price = price,
                    InStock = (int)inv,
                    Min = (int)min,
                    Max = (int)max,
                    CompanyName = txtSource.Text
                };


            }

            Inventory.updatePart(partID, updatedPart);

            this.Close();
        }


        private void radioOutsourced_CheckedChanged(object sender, EventArgs e)
        {
            if (radioOutsourced.Checked)
            {
                lblSource.Text = "Company Name";
                txtSource.Clear();
            }
        }

        private void buttonCancel_Click(object sender, EventArgs e)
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

        private void radioInHouse_CheckedChanged_1(object sender, EventArgs e)
        {
            if (radioInHouse.Checked)
            {
                lblSource.Text = "Machine ID";
                txtSource.Clear();
            }
        }
    }
}
