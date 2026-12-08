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
        public FrmArrays()
        {
            InitializeComponent();
        }

        private void btnNumbers_Click(object sender, EventArgs e)
        {
            // array met integers maken
            // in dit voorbeeld met 10 vaste elementen
            int[] numbers = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

            // eerste element uit array toevoegen aan listbox
            lbxArrayDemo.Items.Add(numbers[0]);
            lbxArrayDemo.Items.Add(numbers.First());

            // laatste element toevoegen aan listbox
            lbxArrayDemo.Items.Add(numbers[numbers.Length - 1]);
            lbxArrayDemo.Items.Add(numbers.Last());
        }
    }
}
