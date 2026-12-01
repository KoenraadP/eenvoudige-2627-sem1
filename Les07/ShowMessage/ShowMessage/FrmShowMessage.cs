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
        private string RepeatMessage(string message)
        {
            string output = "";

            for (int i = 0; i < 5; i++)
            {
                output += message + "\r\n";
            }

            return output;
        }

        #endregion

        private void btnShowMessage_Click(object sender, EventArgs e)
        {

        }
    }
}
