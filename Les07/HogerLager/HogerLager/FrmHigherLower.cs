using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HogerLager
{
    public partial class FrmHigherLower : Form
    {

        #region globals

        int randomNumber;
        // bijhouden hoeveel beurten we hebben
        int tries = 3;

        #endregion

        public FrmHigherLower()
        {
            InitializeComponent();
        }

        #region methods

        // methode die controleert of een cijfer
        // gelijk is aan het random cijfer
        // en op basis daarvan een antwoord zin genereert
        private string Guess(int guessedNumber)
        {
            if (guessedNumber == randomNumber)
            {
                return "Goed geraden, het cijfer was " + randomNumber;
            }
            else
            {
                if (guessedNumber > randomNumber)
                {
                    return "Probeer nog eens, het cijfer is kleiner - je kan nog "
                        + tries + " keer proberen";
                }
                else
                {
                    return "Probeer nog eens, het cijfer is groter - je kan nog "
                        + tries + " keer proberen";
                }
            }
        }

        #endregion

        // Load wordt uitgevoerd bij het inladen/opstarten van het programma
        private void FrmHigherLower_Load(object sender, EventArgs e)
        {
            // random number generator aanmaken
            Random rnd = new Random();

            // random cijfer aanmaken vanaf 1 tot en met 5
            randomNumber = rnd.Next(1, 6);
            Console.WriteLine(randomNumber.ToString());

            // grootst mogelijke cijfer met int
            //Console.WriteLine(int.MaxValue);
        }

        private void btnGuess_Click(object sender, EventArgs e)
        {
            // bij iedere klik aantal beurten verminderen
            tries--;

            // cijfer uitlezen
            int guessedNumber = Convert.ToInt32(txtGuess.Text);

            // methode uitvoeren om te controleren en feedback te maken
            string feedback = Guess(guessedNumber);

            // feedback tonen in messagebox
            MessageBox.Show(feedback);

            // programma afsluiten na drie keer proberen
            if (tries == 0 || guessedNumber == randomNumber)
            {
                Close();
            }
        }
    }
}
