using System.Globalization;
using Tyuiu.KorovinIK.Sprint6.Task0.V18.Lib;

namespace Tyuiu.KorovinIK.Sprint6.Task0.V18
{
    public partial class FormMainAll_KIK : Form
    {
        private const int InputX = 3;
        private readonly DataService dataService = new();

        public FormMainAll_KIK()
        {
            InitializeComponent();
            textBoxX_KIK.Text = InputX.ToString(CultureInfo.CurrentCulture);
        }

        private void ButtonCalculate_KIK_Click(object? sender, EventArgs e)
        {
            textBoxResult_KIK.Text = dataService.Calculate(InputX).ToString("F3", CultureInfo.CurrentCulture);
        }

        private void ButtonHelp_KIK_Click(object? sender, EventArgs e)
        {
            MessageBox.Show(this, "Нажмите «Выполнить», чтобы вычислить значение при x = 3.",
                "Справка", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void textBoxX_KIK_TextChanged(object sender, EventArgs e)
        {

        }

        private void FormMain_Load(object sender, EventArgs e)
        {

        }

        private void labelCondition_KIK_Click(object sender, EventArgs e)
        {

        }

        private void groupBoxCondition_KIK_Enter(object sender, EventArgs e)
        {

        }

        private void labelX_KIK_Click(object sender, EventArgs e)
        {

        }

        private void labelResult_KIK_Click(object sender, EventArgs e)
        {

        }
    }
}