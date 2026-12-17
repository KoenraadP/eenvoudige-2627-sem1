using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace TotalPrice
{
    public partial class frmTotalPrice : Form
    {      
        // global list
        List<Decimal> allPrices = new List<Decimal>();

        public frmTotalPrice()
        {
            InitializeComponent();
        }

        private void frmTotalPrice_Load(object sender, EventArgs e)
        {
            // label leegmaken
            lblTotalPrice.Text = "";
            // enter toets koppelen aan add knop
            AcceptButton = btnAddPrice;
        }

        private void btnAddPrice_Click(object sender, EventArgs e)
        {
            try
            {
                // prijs omzetten naar decimal
                decimal newPrice = Convert.ToDecimal(txtPrice.Text);

                // toevoegen aan list
                allPrices.Add(newPrice);

                // toevoegen aan listbox
                lbxPrices.Items.Add(newPrice);

                // textbox leegmaken
                txtPrice.Clear();
            }
            catch (FormatException)
            {
                MessageBox.Show("Vul een cijfer in!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnCalculateTotalPrice_Click(object sender, EventArgs e)
        {
            lblTotalPrice.Text = allPrices.Sum().ToString();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            // list leegmaken
            allPrices.Clear();
            // listbox leegmaken
            lbxPrices.Items.Clear();
            // label leegmaken
            lblTotalPrice.ResetText();
            // cursor weer in textbox plaatsen
            txtPrice.Focus();
        }
    }
}
