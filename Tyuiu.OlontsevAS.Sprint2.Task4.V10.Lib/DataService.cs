using System;
using tyuiu.cources.programming.interfaces.Sprint2;

namespace Tyuiu.OlontsevAS.Sprint2.Task4.V10.Lib
{
    public class DataService : ISprint2Task4V10
    {
        public double Calculate(double x, double y)
        {
            double z = x * 2 < y + 3
                ? Math.Pow(1 + 3.0 / Math.Pow(y, 2), x)
                : y + 10 * x - (5.0 / x);
            return Math.Round(z, 3);
        }
    }
}
