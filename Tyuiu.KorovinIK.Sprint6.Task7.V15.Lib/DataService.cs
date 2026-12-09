using System.IO;
using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.KorovinIK.Sprint6.Task7.V15.Lib
{
    public class DataService : ISprint6Task7V15
    {
        public int[,] GetMatrix(string path)
        {
            string[] lines = File.ReadAllLines(path);
            int rows = lines.Length;

            char[] separators = new char[] { ';', ',' };

            int cols = lines[0].Split(separators).Length;

            int[,] matrix = new int[rows, cols];

            for (int i = 0; i < rows; i++)
            {
                string[] values = lines[i].Split(separators);

                for (int j = 0; j < cols; j++)
                {
                    if (j < values.Length)
                    {
                        matrix[i, j] = Convert.ToInt32(values[j]);
                    }
                    else
                    {
                        matrix[i, j] = 0;
                    }
                }
            }

            int xCol = 6;
            if (cols > xCol)
            {
                for (int i = 0; i < rows; i++)
                {
                    if (matrix[i, xCol] < 10 && matrix[i, xCol] % 3 == 0)
                    {
                        matrix[i, xCol] = 3;
                    }
                }
            }

            return matrix;
        }
    }
}
