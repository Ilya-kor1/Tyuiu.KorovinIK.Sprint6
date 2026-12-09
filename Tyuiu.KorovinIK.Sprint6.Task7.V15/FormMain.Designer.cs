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
            dataGridViewFunction_KIK = new DataGridView();
            dataGridViewResult_KIK = new DataGridView();
            buttonOpenFail_KIK = new Button();
            buttonSaveFile_KIK = new Button();
            buttonResulte_KIK = new Button();
            buttonInfo_KIK = new Button();
            labelCondition_KIK = new Label();
            groupBoxCondition_KIK = new GroupBox();
            groupBoxOutput_KIK = new GroupBox();
            groupBoxInput_KIK = new GroupBox();
            tableLayoutPanelMatrix_KIK = new TableLayoutPanel();
            openFileDialogTask_KIK = new OpenFileDialog();
            saveFileDialogMatrix_KIK = new SaveFileDialog();
            toolTip_KIK = new ToolTip(components);
            components.Add(openFileDialogTask_KIK);
            components.Add(saveFileDialogMatrix_KIK);
            ((System.ComponentModel.ISupportInitialize)dataGridViewFunction_KIK).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult_KIK).BeginInit();
            groupBoxCondition_KIK.SuspendLayout();
            groupBoxOutput_KIK.SuspendLayout();
            groupBoxInput_KIK.SuspendLayout();
            tableLayoutPanelMatrix_KIK.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridViewFunction_KIK
            // 
            dataGridViewFunction_KIK.AllowUserToAddRows = false;
            dataGridViewFunction_KIK.AllowUserToDeleteRows = false;
            dataGridViewFunction_KIK.ColumnHeadersVisible = false;
            dataGridViewFunction_KIK.Dock = DockStyle.Fill;
            dataGridViewFunction_KIK.Name = "dataGridViewFunction_KIK";
            dataGridViewFunction_KIK.ReadOnly = true;
            dataGridViewFunction_KIK.RowHeadersVisible = false;
            dataGridViewFunction_KIK.RowTemplate.Height = 24;
            dataGridViewFunction_KIK.TabIndex = 0;
            // 
            // dataGridViewResult_KIK
            // 
            dataGridViewResult_KIK.AllowUserToAddRows = false;
            dataGridViewResult_KIK.AllowUserToDeleteRows = false;
            dataGridViewResult_KIK.ColumnHeadersVisible = false;
            dataGridViewResult_KIK.Dock = DockStyle.Fill;
            dataGridViewResult_KIK.Name = "dataGridViewResult_KIK";
            dataGridViewResult_KIK.ReadOnly = true;
            dataGridViewResult_KIK.RowHeadersVisible = false;
            dataGridViewResult_KIK.RowTemplate.Height = 24;
            dataGridViewResult_KIK.TabIndex = 1;
            // 
            // buttonOpenFail_KIK
            // 
            buttonOpenFail_KIK.FlatStyle = FlatStyle.Flat;
            buttonOpenFail_KIK.Location = new Point(8, 2);
            buttonOpenFail_KIK.Name = "buttonOpenFail_KIK";
            buttonOpenFail_KIK.Size = new Size(112, 46);
            buttonOpenFail_KIK.TabIndex = 0;
            buttonOpenFail_KIK.Text = "Открыть файл";
            buttonOpenFail_KIK.UseVisualStyleBackColor = true;
            buttonOpenFail_KIK.Click += buttonOpenFail_KIK_Click;
            toolTip_KIK.SetToolTip(buttonOpenFail_KIK, "Открыть CSV-файл с исходной матрицей");
            // 
            // buttonSaveFile_KIK
            // 
            buttonSaveFile_KIK.Enabled = false;
            buttonSaveFile_KIK.FlatStyle = FlatStyle.Flat;
            buttonSaveFile_KIK.Location = new Point(248, 2);
            buttonSaveFile_KIK.Name = "buttonSaveFile_KIK";
            buttonSaveFile_KIK.Size = new Size(112, 46);
            buttonSaveFile_KIK.TabIndex = 2;
            buttonSaveFile_KIK.Text = "Сохранить";
            buttonSaveFile_KIK.UseVisualStyleBackColor = true;
            buttonSaveFile_KIK.Click += buttonSaveFile_KIK_Click;
            toolTip_KIK.SetToolTip(buttonSaveFile_KIK, "Сохранить результат в CSV-файл");
            // 
            // buttonResulte_KIK
            // 
            buttonResulte_KIK.Enabled = false;
            buttonResulte_KIK.FlatStyle = FlatStyle.Flat;
            buttonResulte_KIK.Location = new Point(128, 2);
            buttonResulte_KIK.Name = "buttonResulte_KIK";
            buttonResulte_KIK.Size = new Size(112, 46);
            buttonResulte_KIK.TabIndex = 1;
            buttonResulte_KIK.Text = "Выполнить";
            buttonResulte_KIK.UseVisualStyleBackColor = true;
            buttonResulte_KIK.Click += buttonResulte_KIK_Click;
            toolTip_KIK.SetToolTip(buttonResulte_KIK, "Обработать седьмой столбец матрицы");
            // 
            // buttonInfo_KIK
            // 
            buttonInfo_KIK.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonInfo_KIK.FlatStyle = FlatStyle.Flat;
            buttonInfo_KIK.Location = new Point(730, 2);
            buttonInfo_KIK.Name = "buttonInfo_KIK";
            buttonInfo_KIK.Size = new Size(58, 46);
            buttonInfo_KIK.TabIndex = 3;
            buttonInfo_KIK.Text = "?";
            buttonInfo_KIK.UseVisualStyleBackColor = true;
            buttonInfo_KIK.Click += buttonInfo_KIK_Click;
            toolTip_KIK.SetToolTip(buttonInfo_KIK, "О программе");
            // 
            // labelCondition_KIK
            // 
            labelCondition_KIK.AutoSize = true;
            labelCondition_KIK.Location = new Point(6, 28);
            labelCondition_KIK.Name = "labelCondition_KIK";
            labelCondition_KIK.Size = new Size(534, 75);
            labelCondition_KIK.TabIndex = 8;
            labelCondition_KIK.Text = "Загрузить матрицу из InPutDataFileTask7V15.csv.\r\nВ седьмом столбце заменить числа меньше 10, кратные 3, на 3.\r\nПоказать результат и сохранить его в OutPutFileTask7.csv.";
            // 
            // groupBoxCondition_KIK
            // 
            groupBoxCondition_KIK.Controls.Add(labelCondition_KIK);
            groupBoxCondition_KIK.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            groupBoxCondition_KIK.Location = new Point(12, 53);
            groupBoxCondition_KIK.Name = "groupBoxCondition_KIK";
            groupBoxCondition_KIK.Size = new Size(776, 108);
            groupBoxCondition_KIK.TabIndex = 9;
            groupBoxCondition_KIK.TabStop = false;
            groupBoxCondition_KIK.Text = "Условие";
            // 
            // groupBoxOutput_KIK
            // 
            groupBoxOutput_KIK.Controls.Add(dataGridViewResult_KIK);
            groupBoxOutput_KIK.Dock = DockStyle.Fill;
            groupBoxOutput_KIK.Name = "groupBoxOutput_KIK";
            groupBoxOutput_KIK.TabIndex = 0;
            groupBoxOutput_KIK.TabStop = false;
            groupBoxOutput_KIK.Text = "Вывод";
            // 
            // groupBoxInput_KIK
            // 
            groupBoxInput_KIK.Controls.Add(dataGridViewFunction_KIK);
            groupBoxInput_KIK.Dock = DockStyle.Fill;
            groupBoxInput_KIK.Name = "groupBoxInput_KIK";
            groupBoxInput_KIK.TabIndex = 0;
            groupBoxInput_KIK.TabStop = false;
            groupBoxInput_KIK.Text = "Ввод";
            // 
            // tableLayoutPanelMatrix_KIK
            //
            tableLayoutPanelMatrix_KIK.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tableLayoutPanelMatrix_KIK.ColumnCount = 2;
            tableLayoutPanelMatrix_KIK.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanelMatrix_KIK.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanelMatrix_KIK.Controls.Add(groupBoxInput_KIK, 0, 0);
            tableLayoutPanelMatrix_KIK.Controls.Add(groupBoxOutput_KIK, 1, 0);
            tableLayoutPanelMatrix_KIK.Location = new Point(8, 164);
            tableLayoutPanelMatrix_KIK.Name = "tableLayoutPanelMatrix_KIK";
            tableLayoutPanelMatrix_KIK.RowCount = 1;
            tableLayoutPanelMatrix_KIK.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanelMatrix_KIK.Size = new Size(784, 315);
            tableLayoutPanelMatrix_KIK.TabIndex = 10;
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
            // toolTip_KIK
            //
            toolTip_KIK.IsBalloon = true;
            toolTip_KIK.ToolTipIcon = ToolTipIcon.Info;
            //
            // FormMain_KIK
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 487);
            Controls.Add(tableLayoutPanelMatrix_KIK);
            Controls.Add(groupBoxCondition_KIK);
            Controls.Add(buttonInfo_KIK);
            Controls.Add(buttonResulte_KIK);
            Controls.Add(buttonSaveFile_KIK);
            Controls.Add(buttonOpenFail_KIK);
            MinimumSize = new Size(760, 385);
            Name = "FormMain_KIK";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Task 7 | Вариант 15 | Коровин И. К.";
            Load += FormMain_KIK_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewFunction_KIK).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult_KIK).EndInit();
            groupBoxCondition_KIK.ResumeLayout(false);
            groupBoxCondition_KIK.PerformLayout();
            groupBoxOutput_KIK.ResumeLayout(false);
            groupBoxInput_KIK.ResumeLayout(false);
            tableLayoutPanelMatrix_KIK.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridViewFunction_KIK;
        private DataGridView dataGridViewResult_KIK;
        private Button buttonOpenFail_KIK;
        private Button buttonSaveFile_KIK;
        private Button buttonResulte_KIK;
        private Button buttonInfo_KIK;
        private Label labelCondition_KIK;
        private GroupBox groupBoxCondition_KIK;
        private GroupBox groupBoxOutput_KIK;
        private GroupBox groupBoxInput_KIK;
        private TableLayoutPanel tableLayoutPanelMatrix_KIK;
        private OpenFileDialog openFileDialogTask_KIK;
        private SaveFileDialog saveFileDialogMatrix_KIK;
        private ToolTip toolTip_KIK;
    }
}
