using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace sorting
{
    public partial class FrmSorting : Form
    {
        #region globals

        // globale array declareren
        int[] numbers;

        #endregion

        public FrmSorting()
        {
            InitializeComponent();
        }

        #region methods

        private void UpdateBox(int[] array, ListBox box)
        {
            // listbox leegmaken voor update
            box.Items.Clear();

            // ieder element in array tonen in listbox
            foreach (var number in array)
            {
                box.Items.Add(number);
            }
        }

        #endregion

        // 100 random cijfers vanaf 1 t/m 1000 maken
        // toevoegen aan array
        // toevoegen aan eerste listbox
        private void btnRandom_Click(object sender, EventArgs e)
        {
            Random rnd = new Random();

            for (int i = 0; i < numbers.Length; i++)
            {
                numbers[i] = rnd.Next(1, 1001);
            }

            UpdateBox(numbers, lbxRandom);
        }

        private void FrmSorting_Load(object sender, EventArgs e)
        {
            // array initialiseren op 100 plaatsen/indexen
            numbers = new int[100];
        }

        private void btnSort_Click(object sender, EventArgs e)
        {
            // array sorteren van klein naar groot
            Array.Sort(numbers);

            // tonen in tweede listbox
            UpdateBox(numbers, lbxSorted);
        }

        private void btnThree_Click(object sender, EventArgs e)
        {
            lbxThree.Items.Clear();

            for (int i = 0; i < 3; i++)
            {
                lbxThree.Items.Add(numbers[i]);
            }
        }
    }
}
