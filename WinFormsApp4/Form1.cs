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

        private MeasureType GetMeasureType(ComboBox comboBox)
        {
            MeasureType measureType;
            switch (comboBox.Text)
            {
                case "куб.м.":
                    measureType = MeasureType.cbm;
                    break;
                case "мл.":
                    measureType = MeasureType.ml;
                    break;
                case "л.":
                    measureType = MeasureType.l;
                    break;
                case "барр.":
                    measureType = MeasureType.bbl;
                    break;
                default:
                    measureType = MeasureType.cbm;
                    break;
            }
            return measureType;
        }

        private void Calculate()
        {
            try
            {
                var firstValue = double.Parse(txtFirst.Text);
                var secondValue = double.Parse(txtSecond.Text);

                MeasureType firstType = GetMeasureType(cmbFirstType);
                MeasureType secondType = GetMeasureType(cmbSecondType);
                MeasureType resultType = GetMeasureType(cmbResultType);

                var firstVolume = new Volume(firstValue, firstType);
                var secondVolume = new Volume(secondValue, secondType);

                Volume resultVolume;

                switch (cmbOperation.Text)
                {
                    case "+":
                        resultVolume = firstVolume + secondVolume;
                        break;
                    case "-":
                        resultVolume = firstVolume - secondVolume;
                        break;
                    case "*":
                        resultVolume = firstValue * secondVolume;
                        break;
                    default:
                        resultVolume = new Volume(0, MeasureType.cbm);
                        break;
                }

                txtResult.Text = resultVolume.To(resultType).Verbose();

                bool comparisonResult = false;

                switch (cmbOperation.Text)
                {
                    case ">":
                        comparisonResult = firstVolume > secondVolume;
                        break;
                    case "<":
                        comparisonResult = firstVolume < secondVolume;
                        break;
                    case "==":
                        comparisonResult = firstVolume == secondVolume;
                        break;
                    case "!=":
                        comparisonResult = firstVolume != secondVolume;
                        break;
                }

                txtResultBul.Text = comparisonResult.ToString();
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

        private void cmbFirstType_SelectedIndexChanged(object sender, EventArgs e)
        {
            Calculate();
        }

        private void cmbSecondType_SelectedIndexChanged(object sender, EventArgs e)
        {
            Calculate();
        }

        private void cmbResultType_SelectedIndexChanged(object sender, EventArgs e)
        {
            Calculate();
        }
    }
}
