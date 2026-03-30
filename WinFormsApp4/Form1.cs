namespace WinFormsApp4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        
            var measureItems = new string[]
            {
                "куб.м.",
                "мл.",
                "л.",
                "барр.",
            };

            cmbFirstType.DataSource = new List<string>(measureItems);
            cmbSecondType.DataSource = new List<string>(measureItems);
            cmbResultType.DataSource = new List<string>(measureItems);
    }

        private void Calculate()
        {
            try
            {
                var firstValue = double.Parse(txtFirst.Text);
                var secondValue = double.Parse(txtSecond.Text);

                var firstVolume = new Volume(firstValue, MeasureType.cbm);
                var secondVolume = new Volume(secondValue, MeasureType.cbm);

                Volume resultVolume;

                switch (cmbOperation.Text)
                {
                    case "+":
                        resultVolume = firstVolume + secondVolume;
                        break;
                    case "-":
                        resultVolume = firstVolume - secondVolume;
                        break;
                    default:
                        resultVolume = new Volume(0, MeasureType.cbm);
                        break;
                }

                txtResult.Text = resultVolume.Verbose();
            }
            catch (FormatException)
            {

            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void txtFirst_TextChanged(object sender, EventArgs e)
        {
            Calculate();
        }

        private void txtSecond_TextChanged(object sender, EventArgs e)
        {
            Calculate();
        }

        private void cmbOperation_SelectedIndexChanged(object sender, EventArgs e)
        {
            Calculate();
        }
    }
}
