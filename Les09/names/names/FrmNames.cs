using System;
using System.ComponentModel.Design.Serialization;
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

        // methode om te controleren of een string
        // kan omgezet worden naar een int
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

        // methode om te controleren of een opgegeven
        // cijfer een correcte index is voor een array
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
            // array initialiseren met specifieke namen
            names = new[] { "Mehdi", "Tessa", "Heven", "Adam", 
                "Kseniia", "Gwen", "Patricija", "Ricardo", "Dünya",
                "Koenraad"};
        }

        private void btnName_Click(object sender, EventArgs e)
        {
            // korte versie met enkel de range check
            int index = Convert.ToInt32(txtNumber.Text);

            //if (index >=0 && index < names.Length)
            {
                txtName.Text = names[index];
            }
            //else
            {
                MessageBox.Show("Kies een cijfer tussen 0 en "
                                + (names.Length - 1));
            }
            
            // langere versie met aparte validatie methodes

            //txtName.Text = names[Convert.ToInt32(txtNumber.Text)]

            /*if (IsNumber(txtNumber.Text))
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
            }*/
        }
    }
}
