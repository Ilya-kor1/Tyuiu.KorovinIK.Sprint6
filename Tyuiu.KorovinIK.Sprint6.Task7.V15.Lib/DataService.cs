using System.Globalization;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.KorovinIK.Sprint6.Task7.V15.Lib
{
    public class DataService : ISprint6Task7V15
    {
        private const int TargetColumn = 6;

        public int[,] GetMatrix(string path)
        {
            return GetMatrix(LoadMatrix(path));
        }

        public static int[,] LoadMatrix(string path)
        {
            string fileData = File.ReadAllText(path);
            string[] lines = fileData.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries);
            if (lines.Length == 0)
            {
                throw new FormatException("В CSV-файле нет строк с данными.");
            }

            int rows = lines.Length;
            int columns = lines[0].Split(';').Length;
            if (columns <= TargetColumn)
            {
                throw new FormatException("В матрице должно быть не меньше семи столбцов.");
            }

            int[,] matrix = new int[rows, columns];
            for (int row = 0; row < rows; row++)
            {
                string[] values = lines[row].Split(';');
                if (values.Length != columns)
                {
                    throw new FormatException($"В строке {row + 1} должно быть {columns} значений.");
                }

                for (int column = 0; column < columns; column++)
                {
                    if (!int.TryParse(values[column], NumberStyles.Integer, CultureInfo.InvariantCulture, out int value))
                    {
                        throw new FormatException($"В строке {row + 1}, столбце {column + 1} ожидается целое число.");
                    }

                    matrix[row, column] = value;
                }
            }

            return matrix;
        }

        public int[,] GetMatrix(int[,] matrix)
        {
            if (matrix.GetLength(1) <= TargetColumn)
            {
                throw new ArgumentException("В матрице должно быть не меньше семи столбцов.", nameof(matrix));
            }

            int[,] result = (int[,])matrix.Clone();
            for (int row = 0; row < result.GetLength(0); row++)
            {
                int value = result[row, TargetColumn];
                if (value < 10 && value % 3 == 0)
                {
                    result[row, TargetColumn] = 3;
                }
            }

            return result;
        }
    }
}
