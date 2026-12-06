using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.KorovinIK.Sprint6.Task2.V20.Lib
{
    public class DataService : ISprint6Task2V20
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int lenght = stopValue - startValue + 1;
            double[] valueArray = new double[lenght];

            for (int i = 0; i < lenght; i++)
            {
                int x = startValue + i;
                double z = x + 1.2;

                if (z == 0)
                {
                    valueArray[i] = 0;
                    continue;
                }

                double y = (Math.Sin(x) / z) - (Math.Sin(x) * 2) - 2*x;
                valueArray[i] = Math.Round(y, 2);
            }
            return valueArray;
        }
    }
}
