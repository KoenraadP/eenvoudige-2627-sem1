using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace arrays
{
    public partial class FrmArrays : Form
    {

        #region globals

        // declareren van de array (naam vastleggen maar nog geen inhoud)
        int[] numbers;

        #endregion

        public FrmArrays()
        {
            InitializeComponent();
        }

        #region methods

        // methode die een opgegeven array
        // opvult met random cijfers van 1 t/m 100
        private void RandomNumbers(int[] array)
        {
            Random rnd = new Random();

            // for loop die alle vakjes in de array
            // overloopt en opvult met een random cijfer
            for (int i = 0; i < array.Length; i++)
            {
                array[i] = rnd.Next(1, 101);
            }
        }

        // methode die alle elementen uit een array
        // toevoegt aan een listbox
        private void UpdateBox(int[] array, ListBox box)
        {
            // listbox eerst leeg maken voor de update
            box.Items.Clear();

            // foreach overloopt alle elementen binnen de array
            // var --> wordt automatisch aangepast naar correcte data type
            // in dit geval wordt dat dus 'int'
            foreach (var number in array)
            {
                // ieder apart cijfer toevoegen aan listbox
                box.Items.Add(number);
            }
        }

        #endregion

        private void btnNumbers_Click(object sender, EventArgs e)
        {
            // array met integers maken
            // in dit voorbeeld met 10 vaste elementen
            //int[] numbers = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            string[] names = { "Adam", "Tessa", "Mehdi" };

            // eerste element uit array toevoegen aan listbox
            //lbxArrayDemo.Items.Add(numbers[0]);
            //lbxArrayDemo.Items.Add(numbers.First());

            // laatste element toevoegen aan listbox
            //lbxArrayDemo.Items.Add(numbers[numbers.Length - 1]);
            //lbxArrayDemo.Items.Add(numbers.Last());

            RandomNumbers(numbers);
            UpdateBox(numbers, lbxArrayDemo);
        }

        // Load = wordt uitgevoerd bij opstarten
        private void FrmArrays_Load(object sender, EventArgs e)
        {
            // numbers array initialiseren --> vastleggen hoe groot de array is
            numbers = new int[100];
        }
    }
}
