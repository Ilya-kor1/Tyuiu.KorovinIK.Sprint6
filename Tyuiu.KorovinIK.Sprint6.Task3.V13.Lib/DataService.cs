using System.Runtime.Serialization.Formatters;
using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.KorovinIK.Sprint6.Task3.V13.Lib
{
    public class DataService : ISprint6Task3V13
    {
        public int[,] Calculate(int[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int colums = matrix.Length / rows;

            int count = 0;

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < rows - 1 - i; j++)
                {
                    if (matrix[j, 1] > matrix[j + 1, 1])
                    {
                        int temp = matrix[j, 1];
                        matrix[j, 1] = matrix[j + 1, 1];
                        matrix[j + 1, 1] = temp;
                    }
                }

            }
            return matrix;
        }
    }
}
