using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.KorovinIK.Sprint6.Task4.V16.Lib
{
    public class DataService : ISprint6Task4V16
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int lenght = stopValue - startValue + 1;
            double[] valueArray = new double[lenght];

            for (int i = 0; i < lenght; i++)
            {
                int x = startValue + i;
                double z = x - 0.4;

                if (z == 0)
                {
                    valueArray[i] = 0;
                    continue;
                }

                double y = (Math.Cos(x) / z) + (Math.Sin(x) * 8*x) + 2;
                valueArray[i] = Math.Round(y, 2);
            }
            return valueArray;
        }
    }
}
