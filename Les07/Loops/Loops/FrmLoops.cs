using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Loops
{
    public partial class FrmLoops : Form
    {
        public FrmLoops()
        {
            InitializeComponent();
        }

        #region methods

        private void ForLoop()
        {
            // variabele om volledige output in te maken
            // voordat ik deze in de textbox zet
            string output = "                 ";

            // for loop die de cijfers 1 tot en met 10
            // toevoegt aan de output variabele
            for (int i = 1; i <= 10; i++)
            {
                // toevoegen aan output
                output += i;
                // 'enter' toevoegen
                output += "\r\n";
                //output += Environment.NewLine;
            }

            // output in textbox plaatsen
            // Trim uitvoeren om alle spaties en witregels
            // voor en na de string weg te snijden
            txtLoop.Text = output.Trim();
        }

        // maak dezelfde methode maar deze keer met while en niet met for
        private void WhileLoop()
        {
            string output = "";

            int i = 1;

            while (i <= 10)
            {
                output += i;
                output += "\r\n";
                i++;
            }

            txtLoop.Text = output.Trim();
        }

        #endregion

        private void btnLoop_Click(object sender, EventArgs e)
        {
            //ForLoop();
            WhileLoop();
        }
    }
}
