using tyuiu.cources.programming.interfaces.Sprint2;

namespace Tyuiu.OlontsevAS.Sprint2.Task2.V6.Lib
{
    public class DataService : ISprint2Task2V6
    {
        public bool CheckDotInShadedArea(int x, int y)
        {
            if ((x >= 3 && x <= 5 && y >= 3 && y <= 7) ||
                (x >= 9 && x <= 10 && y >= 3 && y <= 12) ||
                (x >= 6 && x <= 8 && y >= 5 && y <= 11) ||
                (x >= 11 && x <= 12 && y >= 5 && y <= 7) ||
                (x >= 3 && x <= 5 && y == 11) ||
                (x >= 7 && x <= 8 && y == 12))
            {
                return true;
            }
            return false;
        }
    }
}
