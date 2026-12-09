using System.Globalization;
using Tyuiu.KorovinIK.Sprint6.Task7.V15.Lib;

namespace Tyuiu.KorovinIK.Sprint6.Task7.V15
{
    public partial class FormMain_KIK : Form
    {
        private readonly DataService dataService = new();
        private int[,]? inputMatrix;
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

            int[,] matrix;
            try
            {
                matrix = DataService.LoadMatrix(openFileDialogTask_KIK.FileName);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or FormatException)
            {
                MessageBox.Show(this, ex.Message, "Не удалось открыть файл", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            ShowInputMatrix(matrix);
        }

        private void ShowInputMatrix(int[,] matrix)
        {
            inputMatrix = matrix;
            resultMatrix = null;
            FillMatrix(dataGridViewFunction_KIK, matrix);
            SetMatrixSize(dataGridViewResult_KIK, matrix.GetLength(0), matrix.GetLength(1));
            buttonResulte_KIK.Enabled = true;
            buttonSaveFile_KIK.Enabled = false;
        }

        private void buttonResulte_KIK_Click(object? sender, EventArgs e)
        {
            if (inputMatrix == null)
            {
                return;
            }

            resultMatrix = dataService.GetMatrix(inputMatrix);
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
