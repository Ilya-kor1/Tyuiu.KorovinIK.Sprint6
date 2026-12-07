namespace Tyuiu.KorovinIK.Sprint6.Task4.V16
{
    partial class FormMainAll_KIK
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Title title1 = new System.Windows.Forms.DataVisualization.Charting.Title();
            chartFunction_KIK = new System.Windows.Forms.DataVisualization.Charting.Chart();
            groupBoxCondition_KIK = new GroupBox();
            labelCondition_KIK = new Label();
            groupBoxInput_KIK = new GroupBox();
            textBoxStart_KIK = new TextBox();
            textBoxStop_KIK = new TextBox();
            labelStart_KIK = new Label();
            labelStop_KIK = new Label();
            buttonSave_KIK = new Button();
            buttonCalculate_KIK = new Button();
            buttonHelp_KIK = new Button();
            groupBoxOutput_KIK = new GroupBox();
            textBoxResult_KIK = new TextBox();
            ((System.ComponentModel.ISupportInitialize)chartFunction_KIK).BeginInit();
            groupBoxCondition_KIK.SuspendLayout();
            groupBoxInput_KIK.SuspendLayout();
            groupBoxOutput_KIK.SuspendLayout();
            SuspendLayout();
            // 
            // chartFunction_KIK
            // 
            chartFunction_KIK.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            chartArea1.Name = "ChartArea1";
            chartFunction_KIK.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            chartFunction_KIK.Legends.Add(legend1);
            chartFunction_KIK.Location = new Point(319, 30);
            chartFunction_KIK.Name = "chartFunction_KIK";
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Spline;
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            chartFunction_KIK.Series.Add(series1);
            chartFunction_KIK.Size = new Size(811, 439);
            chartFunction_KIK.TabIndex = 0;
            chartFunction_KIK.Text = "chart1";
            title1.Name = "TitleF(X)";
            title1.Text = "График функции F(X)";
            chartFunction_KIK.Titles.Add(title1);
            chartFunction_KIK.Click += chartFunction_KIK_Click;
            // 
            // groupBoxCondition_KIK
            // 
            groupBoxCondition_KIK.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            groupBoxCondition_KIK.Controls.Add(labelCondition_KIK);
            groupBoxCondition_KIK.Location = new Point(0, 0);
            groupBoxCondition_KIK.Name = "groupBoxCondition_KIK";
            groupBoxCondition_KIK.Size = new Size(478, 124);
            groupBoxCondition_KIK.TabIndex = 1;
            groupBoxCondition_KIK.TabStop = false;
            groupBoxCondition_KIK.Text = "Условие";
            // 
            // labelCondition_KIK
            // 
            labelCondition_KIK.AutoSize = true;
            labelCondition_KIK.Location = new Point(3, 27);
            labelCondition_KIK.Name = "labelCondition_KIK";
            labelCondition_KIK.Size = new Size(486, 125);
            labelCondition_KIK.TabIndex = 0;
            labelCondition_KIK.Text = "Потабулировать F(x) = cos(x) / (x − 0,4) + sin(x) · 8x + 2\r\nна диапозоне [−5; 5]\r\nРезультат вывести в textBox и построить график функции.\r\nСохранять результаты в файл OutPutFileTask4V16.txt.\r\n\r\n";
            // 
            // groupBoxInput_KIK
            // 
            groupBoxInput_KIK.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            groupBoxInput_KIK.Controls.Add(textBoxStart_KIK);
            groupBoxInput_KIK.Controls.Add(textBoxStop_KIK);
            groupBoxInput_KIK.Controls.Add(labelStart_KIK);
            groupBoxInput_KIK.Controls.Add(labelStop_KIK);
            groupBoxInput_KIK.Location = new Point(515, 12);
            groupBoxInput_KIK.Name = "groupBoxInput_KIK";
            groupBoxInput_KIK.Size = new Size(279, 112);
            groupBoxInput_KIK.TabIndex = 1;
            groupBoxInput_KIK.TabStop = false;
            groupBoxInput_KIK.Text = "Ввод данных";
            groupBoxInput_KIK.Enter += groupBoxInput_KIK_Enter_1;
            // 
            // textBoxStart_KIK
            // 
            textBoxStart_KIK.Location = new Point(6, 55);
            textBoxStart_KIK.Name = "textBoxStart_KIK";
            textBoxStart_KIK.Size = new Size(131, 31);
            textBoxStart_KIK.TabIndex = 3;
            textBoxStart_KIK.Text = "-5";
            // 
            // textBoxStop_KIK
            // 
            textBoxStop_KIK.Location = new Point(147, 55);
            textBoxStop_KIK.Name = "textBoxStop_KIK";
            textBoxStop_KIK.Size = new Size(132, 31);
            textBoxStop_KIK.TabIndex = 2;
            textBoxStop_KIK.Text = "5";
            // 
            // labelStart_KIK
            // 
            labelStart_KIK.AutoSize = true;
            labelStart_KIK.Location = new Point(0, 27);
            labelStart_KIK.Name = "labelStart_KIK";
            labelStart_KIK.Size = new Size(105, 25);
            labelStart_KIK.TabIndex = 1;
            labelStart_KIK.Text = "Старт шага:";
            // 
            // labelStop_KIK
            // 
            labelStop_KIK.AutoSize = true;
            labelStop_KIK.Location = new Point(143, 27);
            labelStop_KIK.Name = "labelStop_KIK";
            labelStop_KIK.Size = new Size(111, 25);
            labelStop_KIK.TabIndex = 0;
            labelStop_KIK.Text = "Конец шага:";
            // 
            // buttonSave_KIK
            // 
            buttonSave_KIK.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonSave_KIK.BackColor = Color.CornflowerBlue;
            buttonSave_KIK.Cursor = Cursors.Hand;
            buttonSave_KIK.Location = new Point(918, 39);
            buttonSave_KIK.Name = "buttonSave_KIK";
            buttonSave_KIK.Size = new Size(112, 85);
            buttonSave_KIK.TabIndex = 4;
            buttonSave_KIK.Text = "Сохранить";
            buttonSave_KIK.UseVisualStyleBackColor = false;
            buttonSave_KIK.Click += buttonSave_KIK_Click;
            // 
            // buttonCalculate_KIK
            // 
            buttonCalculate_KIK.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonCalculate_KIK.BackColor = Color.Green;
            buttonCalculate_KIK.Cursor = Cursors.Hand;
            buttonCalculate_KIK.Location = new Point(800, 40);
            buttonCalculate_KIK.Name = "buttonCalculate_KIK";
            buttonCalculate_KIK.Size = new Size(112, 85);
            buttonCalculate_KIK.TabIndex = 5;
            buttonCalculate_KIK.Text = "Выполнить";
            buttonCalculate_KIK.UseVisualStyleBackColor = false;
            buttonCalculate_KIK.Click += buttonCalculate_KIK_Click;
            // 
            // buttonHelp_KIK
            // 
            buttonHelp_KIK.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonHelp_KIK.BackColor = Color.DeepSkyBlue;
            buttonHelp_KIK.Cursor = Cursors.Hand;
            buttonHelp_KIK.Location = new Point(1036, 39);
            buttonHelp_KIK.Name = "buttonHelp_KIK";
            buttonHelp_KIK.Size = new Size(112, 85);
            buttonHelp_KIK.TabIndex = 6;
            buttonHelp_KIK.Text = "Справка";
            buttonHelp_KIK.UseVisualStyleBackColor = false;
            buttonHelp_KIK.Click += buttonHelp_KIK_Click_1;
            // 
            // groupBoxOutput_KIK
            // 
            groupBoxOutput_KIK.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            groupBoxOutput_KIK.Controls.Add(textBoxResult_KIK);
            groupBoxOutput_KIK.Controls.Add(chartFunction_KIK);
            groupBoxOutput_KIK.Location = new Point(12, 130);
            groupBoxOutput_KIK.Name = "groupBoxOutput_KIK";
            groupBoxOutput_KIK.Size = new Size(1136, 475);
            groupBoxOutput_KIK.TabIndex = 7;
            groupBoxOutput_KIK.TabStop = false;
            groupBoxOutput_KIK.Text = "Вывод данных";
            // 
            // textBoxResult_KIK
            // 
            textBoxResult_KIK.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            textBoxResult_KIK.Font = new Font("Consolas", 8F);
            textBoxResult_KIK.Location = new Point(0, 30);
            textBoxResult_KIK.Multiline = true;
            textBoxResult_KIK.Name = "textBoxResult_KIK";
            textBoxResult_KIK.ScrollBars = ScrollBars.Vertical;
            textBoxResult_KIK.Size = new Size(313, 439);
            textBoxResult_KIK.TabIndex = 1;
            // 
            // FormMainAll_KIK
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1160, 617);
            Controls.Add(groupBoxOutput_KIK);
            Controls.Add(buttonHelp_KIK);
            Controls.Add(groupBoxInput_KIK);
            Controls.Add(buttonSave_KIK);
            Controls.Add(buttonCalculate_KIK);
            Controls.Add(groupBoxCondition_KIK);
            MinimumSize = new Size(990, 420);
            Name = "FormMainAll_KIK";
            Text = "Спринт 6 | Таск 4 | Вариант 16 | Коровин И. К.";
            ((System.ComponentModel.ISupportInitialize)chartFunction_KIK).EndInit();
            groupBoxCondition_KIK.ResumeLayout(false);
            groupBoxCondition_KIK.PerformLayout();
            groupBoxInput_KIK.ResumeLayout(false);
            groupBoxInput_KIK.PerformLayout();
            groupBoxOutput_KIK.ResumeLayout(false);
            groupBoxOutput_KIK.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.DataVisualization.Charting.Chart chartFunction_KIK;
        private GroupBox groupBoxCondition_KIK;
        private GroupBox groupBoxInput_KIK;
        private TextBox textBoxStart_KIK;
        private TextBox textBoxStop_KIK;
        private Label labelStart_KIK;
        private Label labelStop_KIK;
        private Button buttonHelp_KIK;
        private Button buttonSave_KIK;
        private Button buttonCalculate_KIK;
        private GroupBox groupBoxOutput_KIK;
        private TextBox textBoxResult_KIK;
        private Label labelCondition_KIK;
    }
}
