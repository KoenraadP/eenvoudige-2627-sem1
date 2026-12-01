using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ShowMessage
{
    public partial class FrmShowMessage : Form
    {
        public FrmShowMessage()
        {
            InitializeComponent();
        }

        #region methods

        // methode die ingevoerde tekst
        // 5 keer na elkaar plaatst met telkens
        // een enter (new line) na de tekst
        private string RepeatMessage(string message, int amount)
        {
            string output = "";
            //int amount = Convert.ToInt32(txtAmount.Text);

            for (int i = 0; i < amount; i++)
            {
                output += message + "\r\n";
            }

            return output;
        }

        #endregion

        private void btnShowMessage_Click(object sender, EventArgs e)
        {
            // tekst uitlezen
            string input = txtMessage.Text;
            int amount = Convert.ToInt32(txtAmount.Text);

            // uitvoer genereren met methode
            string output = RepeatMessage(input, amount);

            // tonen in tweede textbox
            txtOutput.Text = output;

            // alternatief in één lijn code
            //txtOutput.Text = RepeatMessage(txtMessage.Text);
        }
    }
}
