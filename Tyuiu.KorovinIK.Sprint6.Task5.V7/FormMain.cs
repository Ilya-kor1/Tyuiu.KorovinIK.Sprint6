using Tyuiu.KorovinIK.Sprint6.Task5.V7.Lib;
namespace Tyuiu.KorovinIK.Sprint6.Task5.V7
{
    public partial class FormMain_KIK : Form
    {
        public FormMain_KIK()
        {
            InitializeComponent();
        }

        DataService ds = new DataService();

        string path = @"C:\Users\Пользователь\source\repos\Tyuiu.KorovinIK.Sprint6\Tyuiu.KorovinIK.Sprint6.Task5.V7\InPutDataFileTask5V7.txt";

        private void buttonCalculate_KIK_Click(object sender, EventArgs e)
        {
            dataGridViewNums_KIK.ColumnCount = 2;
            dataGridViewNums_KIK.Columns[0].Width = 100;
            dataGridViewNums_KIK.Columns[1].Width = 100;

            this.chartFunction_KIK.ChartAreas[0].AxisX.Title = "Ось X";
            this.chartFunction_KIK.ChartAreas[0].AxisY.Title = "Ось Y";

            double[] numMuss = ds.LoadFromDataFile(path);
            dataGridViewNums_KIK.Rows.Clear();
            chartFunction_KIK.Series[0].Points.Clear();

            for (int i = 0; i < numMuss.Length; i++)
            {
                dataGridViewNums_KIK.Rows.Add(Convert.ToString(i), numMuss[i].ToString("F3"));
                chartFunction_KIK.Series[0].Points.AddXY(i, numMuss[i]);
            }
        }

        private void buttonOpen_KIK_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process txt = new System.Diagnostics.Process();
            txt.StartInfo.FileName = "notepad.exe";
            txt.StartInfo.Arguments = path;
            txt.Start();
        }

        private void buttonHelp_KIK_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 5 выполнил студент группы ИСТНБ-26-1 Коровин Илья Константинович", "Справка");
        }

        private void FormMain_Load(object sender, EventArgs e)
        {

        }
    }
}
