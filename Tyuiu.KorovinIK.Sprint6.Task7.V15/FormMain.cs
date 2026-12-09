using System.Globalization;
using Tyuiu.KorovinIK.Sprint6.Task7.V15.Lib;

namespace Tyuiu.KorovinIK.Sprint6.Task7.V15
{
    public partial class FormMain_KIK : Form
    {
        private readonly DataService dataService = new();
        private string? inputFilePath;
        private int[,]? resultMatrix;

        public FormMain_KIK()
        {
            InitializeComponent();
            openFileDialogTask_KIK.InitialDirectory = AppContext.BaseDirectory;
        }

        private void FormMain_KIK_Load(object? sender, EventArgs e)
        {
            SetMatrixSize(dataGridViewFunction_KIK, 50, 50);
            SetMatrixSize(dataGridViewResult_KIK, 50, 50);
        }

        private void buttonOpenFail_KIK_Click(object? sender, EventArgs e)
        {
            if (openFileDialogTask_KIK.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            string path = openFileDialogTask_KIK.FileName;
            int[,] matrix;
            try
            {
                matrix = LoadMatrix(path);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or FormatException or OverflowException)
            {
                MessageBox.Show(this, ex.Message, "Не удалось открыть файл", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            ShowInputMatrix(matrix, path);
        }

        private void ShowInputMatrix(int[,] matrix, string path)
        {
            inputFilePath = path;
            resultMatrix = null;
            FillMatrix(dataGridViewFunction_KIK, matrix);
            SetMatrixSize(dataGridViewResult_KIK, matrix.GetLength(0), matrix.GetLength(1));
            buttonResulte_KIK.Enabled = true;
            buttonSaveFile_KIK.Enabled = false;
        }

        private void buttonResulte_KIK_Click(object? sender, EventArgs e)
        {
            if (inputFilePath == null)
            {
                return;
            }

            try
            {
                resultMatrix = dataService.GetMatrix(inputFilePath);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or FormatException
                or OverflowException or IndexOutOfRangeException)
            {
                MessageBox.Show(this, ex.Message, "Не удалось обработать матрицу", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            FillMatrix(dataGridViewResult_KIK, resultMatrix);
            buttonSaveFile_KIK.Enabled = true;
        }

        private void buttonSaveFile_KIK_Click(object? sender, EventArgs e)
        {
            if (resultMatrix == null)
            {
                return;
            }

            saveFileDialogMatrix_KIK.FileName = "OutPutFileTask7.csv";
            if (saveFileDialogMatrix_KIK.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            try
            {
                SaveMatrix(saveFileDialogMatrix_KIK.FileName, resultMatrix);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                MessageBox.Show(this, ex.Message, "Не удалось сохранить файл", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonInfo_KIK_Click(object? sender, EventArgs e)
        {
            using FormAbout formAbout = new();
            formAbout.ShowDialog(this);
        }

        private static int[,] LoadMatrix(string path)
        {
            string[] lines = File.ReadAllLines(path);
            if (lines.Length == 0)
            {
                throw new FormatException("В CSV-файле нет строк с данными.");
            }

            char[] separators = [';', ','];
            int columns = lines[0].Split(separators).Length;
            if (columns < 7)
            {
                throw new FormatException("В матрице должно быть не меньше семи столбцов.");
            }

            int[,] matrix = new int[lines.Length, columns];
            for (int row = 0; row < lines.Length; row++)
            {
                string[] values = lines[row].Split(separators);
                if (values.Length != columns)
                {
                    throw new FormatException($"В строке {row + 1} должно быть {columns} значений.");
                }

                for (int column = 0; column < columns; column++)
                {
                    matrix[row, column] = int.Parse(values[column]);
                }
            }

            return matrix;
        }

        private static void SetMatrixSize(DataGridView grid, int rows, int columns)
        {
            grid.Rows.Clear();
            grid.ColumnCount = columns;
            grid.RowCount = rows;
            foreach (DataGridViewColumn column in grid.Columns)
            {
                column.Width = 40;
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
            }
        }

        private static void FillMatrix(DataGridView grid, int[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int columns = matrix.GetLength(1);
            SetMatrixSize(grid, rows, columns);
            for (int row = 0; row < rows; row++)
            {
                for (int column = 0; column < columns; column++)
                {
                    grid[column, row].Value = matrix[row, column];
                }
            }
        }

        private static void SaveMatrix(string path, int[,] matrix)
        {
            using StreamWriter writer = new(path);
            int rows = matrix.GetLength(0);
            int columns = matrix.GetLength(1);
            string[] values = new string[columns];
            for (int row = 0; row < rows; row++)
            {
                for (int column = 0; column < columns; column++)
                {
                    values[column] = matrix[row, column].ToString(CultureInfo.InvariantCulture);
                }

                writer.WriteLine(string.Join(';', values));
            }
        }
    }
}
