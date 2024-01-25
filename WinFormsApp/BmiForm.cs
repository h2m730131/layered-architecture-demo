using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace WinFormsApp
{
    public partial class BmiForm : Form
    {
        private readonly List<double> _bmiHistory = new();

        public BmiForm()
        {
            InitializeComponent();
        }

        private void calculateButton_Click(object sender, EventArgs e)
        {
            try
            {
                var height = double.Parse(heightTextBox.Text);
                var weight = double.Parse(weightTextBox.Text);
                var bmi = CalculateBmi(height, weight);
                resultTextBox.Text = bmi.ToString();

                _bmiHistory.Add(bmi);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), nameof(calculateButton_Click));
            }
        }

        private double CalculateBmi(double height, double weight)
        {
            height /= 100; // convert to meters
            double bmi = weight / (height * height);
            bmi = Math.Round(bmi, 2); // round to 2 decimal places

            return bmi;
        }

        private void clearButton_Click(object sender, EventArgs e)
        {
            heightTextBox.Text = "";
            weightTextBox.Text = "";
            resultTextBox.Text = "";
        }

        private void historyButton_Click(object sender, EventArgs e)
        {
            string history = string.Join(Environment.NewLine, _bmiHistory);
            MessageBox.Show(history, "BMI History");
        }
    }
}