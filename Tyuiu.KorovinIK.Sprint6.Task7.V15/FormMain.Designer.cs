namespace Tyuiu.KorovinIK.Sprint6.Task7.V15
{
    partial class FormMain_KIK
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            openFileDialogTask_KIK = new OpenFileDialog();
            saveFileDialogMatrix_KIK = new SaveFileDialog();
            groupBoxCondition_KIK = new GroupBox();
            labelCondition_KIK = new Label();
            groupBoxInput_KIK = new GroupBox();
            dataGridViewFunction_KIK = new DataGridView();
            groupBoxOutput_KIK = new GroupBox();
            dataGridViewResult_KIK = new DataGridView();
            buttonOpenFail_KIK = new Button();
            buttonResulte_KIK = new Button();
            buttonSaveFile_KIK = new Button();
            buttonInfo_KIK = new Button();
            tableLayoutPanelMatrix_KIK = new TableLayoutPanel();
            toolTip_KIK = new ToolTip(components);
            groupBoxCondition_KIK.SuspendLayout();
            groupBoxInput_KIK.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewFunction_KIK).BeginInit();
            groupBoxOutput_KIK.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult_KIK).BeginInit();
            tableLayoutPanelMatrix_KIK.SuspendLayout();
            SuspendLayout();
            // 
            // openFileDialogTask_KIK
            // 
            openFileDialogTask_KIK.DefaultExt = "csv";
            openFileDialogTask_KIK.FileName = "InPutDataFileTask7V15.csv";
            openFileDialogTask_KIK.Filter = "CSV-файлы (*.csv)|*.csv|Все файлы (*.*)|*.*";
            openFileDialogTask_KIK.Title = "Открыть матрицу";
            // 
            // saveFileDialogMatrix_KIK
            // 
            saveFileDialogMatrix_KIK.DefaultExt = "csv";
            saveFileDialogMatrix_KIK.Filter = "CSV-файлы (*.csv)|*.csv";
            saveFileDialogMatrix_KIK.Title = "Сохранить результат";
            // 
            // groupBoxCondition_KIK
            // 
            groupBoxCondition_KIK.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            groupBoxCondition_KIK.Controls.Add(labelCondition_KIK);
            groupBoxCondition_KIK.Location = new Point(15, 122);
            groupBoxCondition_KIK.Margin = new Padding(4, 4, 4, 4);
            groupBoxCondition_KIK.Name = "groupBoxCondition_KIK";
            groupBoxCondition_KIK.Padding = new Padding(4, 4, 4, 4);
            groupBoxCondition_KIK.Size = new Size(1308, 136);
            groupBoxCondition_KIK.TabIndex = 0;
            groupBoxCondition_KIK.TabStop = false;
            groupBoxCondition_KIK.Text = "Условие";
            // 
            // labelCondition_KIK
            // 
            labelCondition_KIK.AutoSize = true;
            labelCondition_KIK.Location = new Point(8, 29);
            labelCondition_KIK.Margin = new Padding(4, 0, 4, 0);
            labelCondition_KIK.Name = "labelCondition_KIK";
            labelCondition_KIK.Size = new Size(534, 75);
            labelCondition_KIK.TabIndex = 5;
            labelCondition_KIK.Text = "Загрузить матрицу из InPutDataFileTask7V15.csv.\r\nВ седьмом столбце заменить числа меньше 10, кратные 3, на 3.\r\nПоказать результат и сохранить его в OutPutFileTask7.csv.";
            // 
            // groupBoxInput_KIK
            // 
            groupBoxInput_KIK.Controls.Add(dataGridViewFunction_KIK);
            groupBoxInput_KIK.Dock = DockStyle.Fill;
            groupBoxInput_KIK.Location = new Point(4, 4);
            groupBoxInput_KIK.Margin = new Padding(4, 4, 4, 4);
            groupBoxInput_KIK.Name = "groupBoxInput_KIK";
            groupBoxInput_KIK.Padding = new Padding(4, 4, 4, 4);
            groupBoxInput_KIK.Size = new Size(649, 531);
            groupBoxInput_KIK.TabIndex = 0;
            groupBoxInput_KIK.TabStop = false;
            groupBoxInput_KIK.Text = "Ввод данных:";
            // 
            // dataGridViewFunction_KIK
            // 
            dataGridViewFunction_KIK.AllowUserToAddRows = false;
            dataGridViewFunction_KIK.AllowUserToDeleteRows = false;
            dataGridViewFunction_KIK.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewFunction_KIK.ColumnHeadersVisible = false;
            dataGridViewFunction_KIK.Dock = DockStyle.Fill;
            dataGridViewFunction_KIK.Location = new Point(4, 28);
            dataGridViewFunction_KIK.Margin = new Padding(4, 4, 4, 4);
            dataGridViewFunction_KIK.Name = "dataGridViewFunction_KIK";
            dataGridViewFunction_KIK.ReadOnly = true;
            dataGridViewFunction_KIK.RowHeadersVisible = false;
            dataGridViewFunction_KIK.RowHeadersWidth = 51;
            dataGridViewFunction_KIK.Size = new Size(641, 499);
            dataGridViewFunction_KIK.TabIndex = 0;
            // 
            // groupBoxOutput_KIK
            // 
            groupBoxOutput_KIK.Controls.Add(dataGridViewResult_KIK);
            groupBoxOutput_KIK.Dock = DockStyle.Fill;
            groupBoxOutput_KIK.Location = new Point(661, 4);
            groupBoxOutput_KIK.Margin = new Padding(4, 4, 4, 4);
            groupBoxOutput_KIK.Name = "groupBoxOutput_KIK";
            groupBoxOutput_KIK.Padding = new Padding(4, 4, 4, 4);
            groupBoxOutput_KIK.Size = new Size(650, 531);
            groupBoxOutput_KIK.TabIndex = 0;
            groupBoxOutput_KIK.TabStop = false;
            groupBoxOutput_KIK.Text = "Вывод данных:";
            // 
            // dataGridViewResult_KIK
            // 
            dataGridViewResult_KIK.AllowUserToAddRows = false;
            dataGridViewResult_KIK.AllowUserToDeleteRows = false;
            dataGridViewResult_KIK.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewResult_KIK.ColumnHeadersVisible = false;
            dataGridViewResult_KIK.Dock = DockStyle.Fill;
            dataGridViewResult_KIK.Location = new Point(4, 28);
            dataGridViewResult_KIK.Margin = new Padding(4, 4, 4, 4);
            dataGridViewResult_KIK.Name = "dataGridViewResult_KIK";
            dataGridViewResult_KIK.ReadOnly = true;
            dataGridViewResult_KIK.RowHeadersVisible = false;
            dataGridViewResult_KIK.RowHeadersWidth = 51;
            dataGridViewResult_KIK.Size = new Size(642, 499);
            dataGridViewResult_KIK.TabIndex = 1;
            // 
            // buttonOpenFail_KIK
            // 
            buttonOpenFail_KIK.BackColor = Color.Brown;
            buttonOpenFail_KIK.ForeColor = Color.White;
            buttonOpenFail_KIK.Location = new Point(15, 15);
            buttonOpenFail_KIK.Margin = new Padding(4, 4, 4, 4);
            buttonOpenFail_KIK.Name = "buttonOpenFail_KIK";
            buttonOpenFail_KIK.Size = new Size(165, 100);
            buttonOpenFail_KIK.TabIndex = 2;
            buttonOpenFail_KIK.Text = "Открыть файл";
            toolTip_KIK.SetToolTip(buttonOpenFail_KIK, "Открыть CSV-файл с исходной матрицей");
            buttonOpenFail_KIK.UseVisualStyleBackColor = false;
            buttonOpenFail_KIK.Click += buttonOpenFail_KIK_Click;
            // 
            // buttonResulte_KIK
            // 
            buttonResulte_KIK.BackColor = Color.Linen;
            buttonResulte_KIK.Enabled = false;
            buttonResulte_KIK.Location = new Point(188, 15);
            buttonResulte_KIK.Margin = new Padding(4, 4, 4, 4);
            buttonResulte_KIK.Name = "buttonResulte_KIK";
            buttonResulte_KIK.Size = new Size(178, 100);
            buttonResulte_KIK.TabIndex = 3;
            buttonResulte_KIK.Text = "Выполнить";
            toolTip_KIK.SetToolTip(buttonResulte_KIK, "Обработать седьмой столбец матрицы");
            buttonResulte_KIK.UseVisualStyleBackColor = false;
            buttonResulte_KIK.Click += buttonResulte_KIK_Click;
            // 
            // buttonSaveFile_KIK
            // 
            buttonSaveFile_KIK.BackColor = Color.FromArgb(224, 224, 224);
            buttonSaveFile_KIK.Enabled = false;
            buttonSaveFile_KIK.Location = new Point(372, 15);
            buttonSaveFile_KIK.Margin = new Padding(4, 4, 4, 4);
            buttonSaveFile_KIK.Name = "buttonSaveFile_KIK";
            buttonSaveFile_KIK.Size = new Size(182, 100);
            buttonSaveFile_KIK.TabIndex = 4;
            buttonSaveFile_KIK.Text = "Сохранить файл";
            toolTip_KIK.SetToolTip(buttonSaveFile_KIK, "Сохранить результат в CSV-файл");
            buttonSaveFile_KIK.UseVisualStyleBackColor = false;
            buttonSaveFile_KIK.Click += buttonSaveFile_KIK_Click;
            // 
            // buttonInfo_KIK
            // 
            buttonInfo_KIK.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonInfo_KIK.Location = new Point(1186, 15);
            buttonInfo_KIK.Margin = new Padding(4, 4, 4, 4);
            buttonInfo_KIK.Name = "buttonInfo_KIK";
            buttonInfo_KIK.Size = new Size(136, 100);
            buttonInfo_KIK.TabIndex = 5;
            buttonInfo_KIK.Text = "Справка";
            toolTip_KIK.SetToolTip(buttonInfo_KIK, "О программе");
            buttonInfo_KIK.UseVisualStyleBackColor = true;
            buttonInfo_KIK.Click += buttonInfo_KIK_Click;
            // 
            // tableLayoutPanelMatrix_KIK
            // 
            tableLayoutPanelMatrix_KIK.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tableLayoutPanelMatrix_KIK.ColumnCount = 2;
            tableLayoutPanelMatrix_KIK.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanelMatrix_KIK.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanelMatrix_KIK.Controls.Add(groupBoxInput_KIK, 0, 0);
            tableLayoutPanelMatrix_KIK.Controls.Add(groupBoxOutput_KIK, 1, 0);
            tableLayoutPanelMatrix_KIK.Location = new Point(11, 262);
            tableLayoutPanelMatrix_KIK.Margin = new Padding(4, 4, 4, 4);
            tableLayoutPanelMatrix_KIK.Name = "tableLayoutPanelMatrix_KIK";
            tableLayoutPanelMatrix_KIK.RowCount = 1;
            tableLayoutPanelMatrix_KIK.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanelMatrix_KIK.Size = new Size(1315, 539);
            tableLayoutPanelMatrix_KIK.TabIndex = 6;
            // 
            // FormMain_KIK
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1338, 812);
            Controls.Add(buttonInfo_KIK);
            Controls.Add(buttonSaveFile_KIK);
            Controls.Add(buttonResulte_KIK);
            Controls.Add(buttonOpenFail_KIK);
            Controls.Add(tableLayoutPanelMatrix_KIK);
            Controls.Add(groupBoxCondition_KIK);
            Margin = new Padding(4, 4, 4, 4);
            MinimumSize = new Size(820, 536);
            Name = "FormMain_KIK";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Task 7 | Вариант 15 | Коровин И. К.";
            groupBoxCondition_KIK.ResumeLayout(false);
            groupBoxCondition_KIK.PerformLayout();
            groupBoxInput_KIK.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewFunction_KIK).EndInit();
            groupBoxOutput_KIK.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult_KIK).EndInit();
            tableLayoutPanelMatrix_KIK.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxCondition_KIK;
        private GroupBox groupBoxInput_KIK;
        private DataGridView dataGridViewFunction_KIK;
        private GroupBox groupBoxOutput_KIK;
        private DataGridView dataGridViewResult_KIK;
        private Button buttonOpenFail_KIK;
        private Button buttonResulte_KIK;
        private Button buttonSaveFile_KIK;
        private Label labelCondition_KIK;
        private Button buttonInfo_KIK;
        private OpenFileDialog openFileDialogTask_KIK;
        private SaveFileDialog saveFileDialogMatrix_KIK;
        private TableLayoutPanel tableLayoutPanelMatrix_KIK;
        private ToolTip toolTip_KIK;
    }
}
