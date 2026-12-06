using System;
using System.Collections.Generic;
using System.Text;

namespace Methods
{
    public class MathShortcuts
    {
        public static double Add(double a, double b)
        {
            double output = a + b;
            return output;
        }

        public static void AddAll(double[] numbers)
        {
            double sum = 0;
            foreach (double n in numbers)
            {
                sum += n;
            }
            Console.WriteLine($"The sum of all numbers is: {sum}");
        }
    }
}
