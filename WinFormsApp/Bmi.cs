using System;

namespace WinFormsApp
{
    public class Bmi
    {
        public Bmi()
        {
        }

        public double Calculate(double height, double weight)
        {
            height /= 100; // convert to meters
            double bmi = weight / (height * height);
            bmi = Math.Round(bmi, 2); // round to 2 decimal places

            return bmi;
        }
    }
}