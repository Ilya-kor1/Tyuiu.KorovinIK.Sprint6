using Tyuiu.KorovinIK.Sprint6.Task4.V16.Lib;
namespace Tyuiu.KorovinIK.Sprint6.Task4.V16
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

                //this.chartFunction_KIK.Titles.Add ("График функции F(X)");
                this.chartFunction_KIK.ChartAreas[0].AxisX.Title = "Ось X";
                this.chartFunction_KIK.ChartAreas[0].AxisY.Title = "Ось Y";

                textBoxResult_KIK.Text = "";

                chartFunction_KIK.Series[0].Points.Clear();
                for (int i = 0; i < len; i++)
                {
                    this.chartFunction_KIK.Series[0].Points.AddXY(startStep, valueArray[i]);
                    textBoxResult_KIK.AppendText(valueArray[i] + Environment.NewLine);
                    startStep++;
                }
            }

            catch
            {
                MessageBox.Show("Введены неверные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonSave_KIK_Click(object sender, EventArgs e)
        {
            try
            {
                string path = $@"{Directory.GetCurrentDirectory()}\OutPutFileTask4V16.txt";
                File.WriteAllText(path, textBoxResult_KIK.Text);

                DialogResult dialogResult = MessageBox.Show("Файл" + path + "сохранено успешно!\n Открыть его в блокноте ?", "Сообщение", MessageBoxButtons.YesNo, MessageBoxIcon.Information);

                if (dialogResult == DialogResult.Yes)
                {
                    System.Diagnostics.Process txt = new System.Diagnostics.Process();
                    txt.StartInfo.FileName = "notepad.exe";
                    txt.StartInfo.Arguments = path;
                    txt.Start();

                }
            }
            catch
            {
                MessageBox.Show("Сбой при сохранение файла", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }



        private void buttonHelp_KIK_Click_1(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 4 выполнил студент группы ИСТНБ-26-1 Коровин Илья Константинович", "Справка");
        }

        private void groupBoxInput_KIK_Enter(object sender, EventArgs e)
        {

        }

        private void groupBoxInput_KIK_Enter_1(object sender, EventArgs e)
        {

        }

        private void chartFunction_KIK_Click(object sender, EventArgs e)
        {

        }
    }
}
