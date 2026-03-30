namespace WinFormsApp4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void txtFirst_TextChanged(object sender, EventArgs e)
        {
            try
            {
                var firstValue = double.Parse(txtFirst.Text);
                var secondValue = double.Parse(txtSecond.Text);

                var firstVolume = new Volume(firstValue, MeasureType.cbm);
                var secondVolume = new Volume(secondValue, MeasureType.cbm);

                var sumVolume = firstVolume + secondVolume;

                txtResult.Text = sumVolume.Verbose();
            }
            catch (FormatException)
            {

            }
        }

        private void txtSecond_TextChanged(object sender, EventArgs e)
        {
            try
            {
                var firstValue = double.Parse(txtFirst.Text);
                var secondValue = double.Parse(txtSecond.Text);

                var firstVolume = new Volume(firstValue, MeasureType.cbm);
                var secondVolume = new Volume(secondValue, MeasureType.cbm);

                var sumVolume = firstVolume + secondVolume;

                txtResult.Text = sumVolume.Verbose();
            }
            catch (FormatException)
            {

            }
        }
    }
}
