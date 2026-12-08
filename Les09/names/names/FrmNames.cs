using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace names
{
    public partial class FrmNames : Form
    {

        #region globals

        string[] names;

        #endregion

        public FrmNames()
        {
            InitializeComponent();
        }

        #region methods

        private bool IsNumber(string input)
        {
            try
            {
                Convert.ToInt32(input);
                return true;
            }
            catch
            {
                return false;
            }
        }

        private bool InRange(int index, string[] array)
        {
            if (index >= 0 && index < array.Length)
            {
                return true;
            }

            return false;
        }

        #endregion

        private void FrmNames_Load(object sender, EventArgs e)
        {
            names = new[] { "Mehdi", "Tessa", "Heven", "Adam", "Kseniia", "Gwen", "Patricija", "Ricardo", "Dünya" };
        }

        private void btnName_Click(object sender, EventArgs e)
        {
            if (IsNumber(txtNumber.Text))
            {
                int chosenIndex = Convert.ToInt32(txtNumber.Text);
                if (InRange(chosenIndex, names))
                {
                    txtName.Text = names[chosenIndex];
                }
                else
                {
                    MessageBox.Show("Geen correct cijfer voor deze array!");
                }
            }
            else
            {
                MessageBox.Show("Enkel cijfers invoeren!");
            }
        }
    }
}
