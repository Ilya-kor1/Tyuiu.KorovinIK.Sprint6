using Tyuiu.KorovinIK.Sprint6.Task6.V10.Lib;
namespace Tyuiu.KorovinIK.Sprint6.Task6.V10
{
    public partial class FormMain_KIK : Form
    {
        public FormMain_KIK()
        {
            InitializeComponent();
        }
        string openFilePath;
        DataService ds = new DataService();

        private void buttonHelp_KIK_Click(object sender, EventArgs e)
        {
            FormAbout formAbout = new FormAbout();
            formAbout.ShowDialog();
        }



        private void buttonOpenFail_KIK_Click(object sender, EventArgs e)
        {
            openFileDialogTask_KIK.ShowDialog();
            openFilePath = openFileDialogTask_KIK.FileName;
            textBoxLoadFile_KIK.Text = File.ReadAllText(openFilePath);
            groupBoxOutput_KIK.Text = groupBoxOutput_KIK.Text + " " + openFileDialogTask_KIK.FileName;
            buttonSaveFile_KIK.Enabled = true;
        }

        private void buttonSaveFile_KIK_Click(object sender, EventArgs e)
        {
            string str = "w";
            textBoxRes_KIK.Text= ds.CollectTextFromFile( openFilePath);
        }

        private void FormMain_KIK_Load(object sender, EventArgs e)
        {

        }
    }
}
