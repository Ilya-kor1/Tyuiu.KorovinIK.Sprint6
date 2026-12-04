using Tyuiu.KorovinIK.Sprint6.Task1.V24.Lib;

namespace Tyuiu.KorovinIK.Sprint6.Task1.V24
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

                double[] valueArray = ds.GetMassFunction(startStep, stopStep);
                textBoxResult_KIK.Text = "";
                textBoxResult_KIK.AppendText("+----------+----------+" + Environment.NewLine);
                textBoxResult_KIK.AppendText("|    X     |   f(x)   |" + Environment.NewLine);
                textBoxResult_KIK.AppendText("+----------+----------+" + Environment.NewLine);

                for (int i = 0; i < valueArray.Length; i++)
                {
                    textBoxResult_KIK.AppendText($"|{startStep + i,10}|{valueArray[i],10:F2}|" + Environment.NewLine);
                }
                textBoxResult_KIK.AppendText("+----------+----------+" + Environment.NewLine);
            }
            catch
            {
                MessageBox.Show("Введены неверные данные ", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonHelp_KIK_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 1 выполнил студент группы ИСТНБ-26-1 Коровин Илья Константинович", "Справка");
        }
    }
}
