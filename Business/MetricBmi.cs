using System;

namespace Business
{
    public interface IBmi
    {
        double Calculate(double height, double weight);
    }

    public class StandardBmi : IBmi
    {
        public double Calculate(double height, double weight)
        {
            // implement standard BMI calculation
            // height in inches, weight in pounds
            double bmi = (weight * 703) / (height * height);
            bmi = Math.Round(bmi, 2); // round to 2 decimal places
            return bmi;
        }
    }

    public class MetricBmi : IBmi
    {
        public MetricBmi()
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