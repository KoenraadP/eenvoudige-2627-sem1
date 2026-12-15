using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bestelling
{
    public partial class FrmBestelling : Form
    {
        // globale list maken voor items die besteld worden
        // list wordt onmiddellijk al geïnitialiseerd
        List<string> orderItems = new List<string>();

        public FrmBestelling()
        {
            InitializeComponent();
        }

        #region methods

        // methode om listbox te updaten
        private void UpdateOrder()
        {
            // listbox eerst leegmaken
            lbxOrder.Items.Clear();

            // alle elementen binnen list orderItems overlopen
            // en één per één toevoegen aan visuele element listbox
            foreach (var item in orderItems)
            {
                lbxOrder.Items.Add(item);
            }
        }

        // methode om alle geselecteerde items te verwijderen uit list
        private void DeleteItems()
        {
            // via foreach alle elemente uit 'geselecteerde items' overlopen
            foreach(var item in lbxOrder.SelectedItems)
            {
                // verwijderen uit de list
                orderItems.Remove(item.ToString());
            }
        }

        // methode om summary op te bouwen die geplaatst
        // moet worden in txtSummary
        private string GenerateSummary()
        {
            string output = "";

            // alle elementen in list overlopen
            // .Distinct() zorgt dat er geen duplicaten zijn
            foreach (var item in orderItems.Distinct())
            {
                output += item.ToString() 
                        + " x "
                        + orderItems.Count(x => x == item)
                        + "\r\n";
            }

            return output;
        }

        // methode om string te 'capitalisen'
        // eerste letter hoofdletter, andere letters klein
        private string Capitalise(string input)
        {
            string output = "";

            // eerste letter string omzetten naar hoofdletter
            output += char.ToUpper(input[0]);
            // rest van string omzetten naar kleine letters
            output += input.Substring(1).ToLower();

            // eventuele spaties voor en na string nog wegnemen
            return output.Trim();
        }

        #endregion

        private void btnAdd_Click(object sender, EventArgs e)
        {
            // controleren of textbox 'niet' leeg is
            if (txtItem.Text != "")
            {
                // input van textbox toevoegen aan list
                orderItems.Add(Capitalise(txtItem.Text));

                // methode uitvoeren om listbox te updaten
                UpdateOrder();

                // textbox weer leeg maken
                txtItem.Clear();
            }            
        }

        private void FrmBestelling_Load(object sender, EventArgs e)
        {
            // focus op txtItem zetten zodat we onmiddellijk
            // hierin kunnen typen
            txtItem.TabIndex = 0;

            // zorgen dat btnAdd ingesteld staat
            // als AcceptButton --> dit zorgt dat
            // we gewoon op enter moeten drukken
            // om de knop te activeren
            AcceptButton = btnAdd;

            // zorgen dat er meer dan één item kan geselecteerd
            // worden in de listbox
            lbxOrder.SelectionMode = SelectionMode.MultiExtended;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            // methode uitvoeren om alle geselecteerde elementen
            // uit de list te verwijderen
            DeleteItems();

            // listbox opnieuw updaten
            UpdateOrder();
        }

        private void btnSummary_Click(object sender, EventArgs e)
        {
            txtSummary.Text = GenerateSummary();
        }
    }
}
