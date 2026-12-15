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

        #endregion

        private void btnAdd_Click(object sender, EventArgs e)
        {
            // input van textbox toevoegen aan list
            orderItems.Add(txtItem.Text);

            // methode uitvoeren om listbox te updaten
            UpdateOrder();

            // textbox weer leeg maken
            txtItem.Clear();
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
        }
    }
}
