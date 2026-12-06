using Tyuiu.KorovinIK.Sprint6.Task2.V20.Lib;
namespace Tyuiu.KorovinIK.Sprint6.Task2.V20
{
    public partial class FormMainAll_KIK : Form
    {
        public FormMainAll_KIK()
        {
            InitializeComponent();
        }
        DataService ds = new DataService();

        private void buttonCalculate_KIK_Click(object sender, EventArgs e)
        {
            try
            {
                int startStep = Convert.ToInt32(textBoxStart_KIK.Text);
                int stopStep = Convert.ToInt32(textBoxStop_KIK.Text);

                int len = ds.GetMassFunction(startStep, stopStep).Length;

                double[] valueArray;
                valueArray = new double[len];

                valueArray = ds.GetMassFunction(startStep, stopStep);

                dataGridViewFunction_KIK.Rows.Clear();
                chartFunction_KIK.Series[0].Points.Clear();
                chartFunction_KIK.Titles.Clear();

                this.chartFunction_KIK.Titles.Add("График функции F(X)");

                this.chartFunction_KIK.ChartAreas[0].AxisX.Title = "Ось X";
                this.chartFunction_KIK.ChartAreas[0].AxisY.Title = "Ось Y";

                for (int i = 0; i <= len - 1; i++)
                {
                    this.dataGridViewFunction_KIK.Rows.Add(Convert.ToString(startStep), Convert.ToString(valueArray[i]));

                    this.chartFunction_KIK.Series[0].Points.AddXY(startStep, valueArray[i]);

                    startStep++;
                }
            }
            catch
            {
                MessageBox.Show("Введены неверные данные ", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void buttonHelp_KIK_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 2 выполнил студент группы ИСТНБ-26-1 Коровин Илья Константинович", "Справка");
        }

        private void buttonCalculate_KIK_MouseEnter(object sender, EventArgs e)
        {
            buttonCalculate_KIK.BackColor = Color.Red;
        }

        private void buttonCalculate_KIK_MouseLeave(object sender, EventArgs e)
        {
            buttonCalculate_KIK.BackColor = Color.Green;
        }

        private void buttonCalculate_KIK_MouseDown(object sender, MouseEventArgs e)
        {
            buttonCalculate_KIK.BackColor = Color.Blue;
        }

        private void buttonCalculate_KIK_MouseUp(object sender, MouseEventArgs e)
        {
            buttonCalculate_KIK.BackColor = Color.Red;
        }

        private void dataGridViewFunction_KIK_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
