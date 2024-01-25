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
                double height = double.Parse(heightTextBox.Text) / 100; // convert cm to m
                double weight = double.Parse(weightTextBox.Text);
                double bmi = weight / (height * height);
                bmi = Math.Round(bmi, 2); // round to 2 decimal places
                resultTextBox.Text = bmi.ToString();
                _bmiHistory.Add(bmi);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), nameof(calculateButton_Click));
            }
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