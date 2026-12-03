using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Les08_loops
{
    public partial class FrmSommetjes : Form
    {
        public FrmSommetjes()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // max uitlezen en opslaan in variabele
            int max = Convert.ToInt32(txtMax.Text);

            // operator uitlezen en opslaan in variabele
            string operation = txtOperator.Text;

            // Random initialiseren
            Random rnd = new Random();

            // uitvoer variabele
            string output = "";

            // 10 keer random cijfer maken met for loop
            for (int i = 0; i < 10; i++)
            {
                // random cijfers maken vanaf 0 tot en met max
                int randomNumber = rnd.Next(max + 1);
                int randomNumber2 = rnd.Next(max + 1);

                // controleren of tweede cijfer hetzelfde is als eerste cijfer
                // while loop --> blijven tweede cijfer aanmaken tot het
                // zeker niet meer hetzelfde is als het eerste cijfer
                while (randomNumber == randomNumber2)
                {
                    randomNumber2 = rnd.Next(max + 1);
                }

                // cijfer toevoegen aan output en een witregel toevoegen
                output += randomNumber 
                        + " " + operation 
                        + " " + randomNumber2 
                        + "\r\n";
            }

            // output in textbox plaatsen
            txtOutput.Text = output;
        }
    }
}
