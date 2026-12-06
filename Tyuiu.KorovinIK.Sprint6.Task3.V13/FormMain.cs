using System.Drawing.Drawing2D;
using Tyuiu.KorovinIK.Sprint6.Task3.V13.Lib;

namespace Tyuiu.KorovinIK.Sprint6.Task3.V13
{
    public partial class FormMain_KIK : Form
    {
        public FormMain_KIK()
        {
            InitializeComponent();
        }
        DataService ds = new DataService();

        int[,] mtrx = new int[5, 5]
        {
            {-7,   34,   -2,   25,    5 },
            {-16,  -12,   30,   -3,   17 },
            {3,  -15,   12,    5,   -5 },
            {17,   22,  -3 ,  32,  -11 },
            { 9,   28,   1,   -9,   -2 }
        };
        private void buttonCalculate_KIK_Click(object sender, EventArgs e)
        {
            int rowCount = mtrx.GetLength(0);
            int columnCount = mtrx.GetLength(1);

            int[] sortedRows = Enumerable.Range(0, rowCount)
                .OrderBy(row => mtrx[row, 1])
                .ToArray();

            dataGridViewResult_KIK.ColumnCount = columnCount;
            dataGridViewResult_KIK.RowCount = rowCount;

            for (int row = 0; row < rowCount; row++)
            {
                for (int column = 0; column < columnCount; column++)
                {
                    dataGridViewResult_KIK.Rows[row].Cells[column].Value =
                        mtrx[sortedRows[row], column];
                }
            }
        }

        private void FormMain_KIK_Load(object sender, EventArgs e)
        {
            int rows = mtrx.GetLength(0);
            int colums = mtrx.Length / rows;

            dataGridViewFunction_KIK.ColumnCount = colums;
            dataGridViewFunction_KIK.RowCount = rows;

            for (int i = 0; i < colums; i++)
            {
                dataGridViewFunction_KIK.Columns[i].Width = 40;
            }

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < colums; j++)
                {
                    dataGridViewFunction_KIK.Rows[i].Cells[j].Value = Convert.ToString(mtrx[i, j]);
                }
            }
        }

        private void buttonHelp_KIK_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 3 выполнил студент группы ИСТНБ-26-1 Коровин Илья Константинович", "Справка");
        }
    }
}
