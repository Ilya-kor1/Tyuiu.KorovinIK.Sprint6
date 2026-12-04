using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.KorovinIK.Sprint6.Task1.V24.Lib
{
    public class DataService : ISprint6Task1V24
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int lenght = stopValue - startValue + 1;
            double[] valueArray = new double[lenght];

            for (int i = 0; i < lenght; i++)
            {
                int x = startValue + i;
                double denominator = x + 1.7;

                if(denominator == 0)
                {
                    valueArray[i] = 0;
                    continue;
                }

                double y = (Math.Sin(x) / denominator) - (Math.Cos(x) * 4 * x) - 6;
                valueArray[i] = Math.Round(y, 2);
            }
            return valueArray;
        }
    }
}
