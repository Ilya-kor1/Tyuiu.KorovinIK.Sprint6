using System.Globalization;
using Tyuiu.KorovinIK.Sprint6.Task7.V15.Lib;

namespace Tyuiu.KorovinIK.Sprint6.Task7.V15
{
    public partial class FormMain_KIK : Form
    {
        private readonly DataService ds = new();
        private string? openFilePath;

        public FormMain_KIK()
        {
            InitializeComponent();
            openFileDialogTask_KIK.InitialDirectory = AppContext.BaseDirectory;
        }

        private void buttonResulte_KIK_Click(object? sender, EventArgs e)
        {
            if (openFilePath == null)
            {
                return;
            }

            try
            {
                int[,] arrayValues = ds.GetMatrix(openFilePath);

                int rows = arrayValues.GetLength(0);
                int cols = arrayValues.GetLength(1);
                dataGridViewResult_KIK.Rows.Clear();
                dataGridViewResult_KIK.Columns.Clear();

                for (int i = 0; i < cols; i++)
                {
                    dataGridViewResult_KIK.Columns.Add("outCol" + i, "");
                    dataGridViewResult_KIK.Columns[i].Width = 40;
                }
                for (int r = 0; r < rows; r++)
                {
                    dataGridViewResult_KIK.Rows.Add();

                    for (int c = 0; c < cols; c++)
                    {
                        dataGridViewResult_KIK.Rows[r].Cells[c].Value = arrayValues[r, c];
                    }
                }
                buttonSaveFile_KIK.Enabled = true;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or FormatException
                or OverflowException or IndexOutOfRangeException)
            {
                MessageBox.Show(this, "Ошибка при обработке: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonInfo_KIK_Click(object? sender, EventArgs e)
        {
            MessageBox.Show(this, "Спринт 6. Задание 7. Вариант 15. Выполнил Коровин И. К.",
                "О программе", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void buttonOpenFail_KIK_Click(object? sender, EventArgs e)
        {
            if (openFileDialogTask_KIK.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            string path = openFileDialogTask_KIK.FileName;
            try
            {
                ShowInputMatrix(LoadMatrix(path), path);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or FormatException or OverflowException)
            {
                MessageBox.Show(this, "Ошибка при чтении файла: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowInputMatrix(int[,] arrayValues, string path)
        {
            int rows = arrayValues.GetLength(0);
            int cols = arrayValues.GetLength(1);

            dataGridViewFunction_KIK.Rows.Clear();
            dataGridViewFunction_KIK.Columns.Clear();
            dataGridViewResult_KIK.Rows.Clear();
            dataGridViewResult_KIK.Columns.Clear();
            for (int i = 0; i < cols; i++)
            {
                dataGridViewFunction_KIK.Columns.Add("col" + i, "");
                dataGridViewResult_KIK.Columns.Add("outCol" + i, "");
                dataGridViewFunction_KIK.Columns[i].Width = 40;
                dataGridViewResult_KIK.Columns[i].Width = 40;
            }

            for (int r = 0; r < rows; r++)
            {
                dataGridViewFunction_KIK.Rows.Add();
                for (int c = 0; c < cols; c++)
                {
                    dataGridViewFunction_KIK.Rows[r].Cells[c].Value = arrayValues[r, c];
                }
            }

            dataGridViewResult_KIK.RowCount = rows;
            openFilePath = path;
            buttonResulte_KIK.Enabled = true;
            buttonSaveFile_KIK.Enabled = false;
        }

        private static int[,] LoadMatrix(string path)
        {
            string[] lines = File.ReadAllLines(path);
            if (lines.Length == 0)
            {
                throw new FormatException("CSV-файл пуст.");
            }

            char[] separators = [';', ','];
            int cols = lines[0].Split(separators).Length;
            if (cols < 7)
            {
                throw new FormatException("В матрице должно быть не меньше семи столбцов.");
            }

            int[,] matrix = new int[lines.Length, cols];
            for (int r = 0; r < lines.Length; r++)
            {
                string[] values = lines[r].Split(separators);
                if (values.Length != cols)
                {
                    throw new FormatException($"В строке {r + 1} должно быть {cols} значений.");
                }

                for (int c = 0; c < cols; c++)
                {
                    matrix[r, c] = Convert.ToInt32(values[c], CultureInfo.InvariantCulture);
                }
            }

            return matrix;
        }

        private void buttonSaveFile_KIK_Click(object? sender, EventArgs e)
        {
            saveFileDialogMatrix_KIK.FileName = "OutPutFileTask7.csv";
            if (saveFileDialogMatrix_KIK.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            try
            {
                SaveMatrix(saveFileDialogMatrix_KIK.FileName, dataGridViewResult_KIK);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                MessageBox.Show(this, "Ошибка при сохранении файла: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void SaveMatrix(string path, DataGridView grid)
        {
            using StreamWriter writer = new(path);
            int rows = grid.Rows.Count;
            int columns = grid.Columns.Count;
            string[] values = new string[columns];

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    values[j] = Convert.ToString(grid.Rows[i].Cells[j].Value, CultureInfo.InvariantCulture) ?? "";
                }
                writer.WriteLine(string.Join(';', values));
            }
        }
    }
}
