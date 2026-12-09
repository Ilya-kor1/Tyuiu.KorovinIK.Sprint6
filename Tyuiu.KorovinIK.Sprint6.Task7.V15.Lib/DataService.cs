using System.Globalization;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.KorovinIK.Sprint6.Task7.V15.Lib
{
    public class DataService : ISprint6Task7V15
    {
        public int[,] GetMatrix(string path)
        {
            string[] lines = File.ReadAllLines(path);
            int rows = lines.Length;
            char[] separators = [';', ','];
            int columns = lines[0].Split(separators).Length;
            int[,] matrix = new int[rows, columns];

            for (int row = 0; row < rows; row++)
            {
                string[] values = lines[row].Split(separators);

                for (int column = 0; column < columns; column++)
                {
                    matrix[row, column] = int.Parse(values[column]);
                }
            }

            const int targetColumn = 6;

            for (int row = 0; row < rows; row++)
            {
                int value = matrix[row, targetColumn];

                if (value < 10 && value % 3 == 0)
                {
                    matrix[row, targetColumn] = 3;
                }
            }

            return matrix;
        }
    }
}
