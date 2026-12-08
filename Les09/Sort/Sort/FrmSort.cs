using System;
using System.Windows.Forms;

namespace Sort
{
    public partial class FrmSort : Form
    {
        int[] numbers;
        TextBox[] TextBoxesUp;
        TextBox[] TextBoxesDown;

        public FrmSort()
        {
            InitializeComponent();
        }

        private void BtnSort_Click(object sender, EventArgs e)
        {           
            Array.Sort(numbers);

            for (int i = 0; i < TextBoxesDown.Length; i++)
            {
                TextBoxesDown[i].Text = numbers[i].ToString();
            }
        }

        private void FrmSort_Load(object sender, EventArgs e)
        {
            numbers = new int[5];
            Random rnd = new Random();
            TextBoxesUp = new[] { txt1, txt2, txt3, txt4, txt5 };
            TextBoxesDown = new[] { txt6, txt7, txt8, txt9, txt10 };

            for (int i = 0; i < numbers.Length; i++)
            {
                int randomNumber = rnd.Next(1, 1001);
                numbers[i] = randomNumber;
                TextBoxesUp[i].Text = randomNumber.ToString();
            }
        }
    }
}
