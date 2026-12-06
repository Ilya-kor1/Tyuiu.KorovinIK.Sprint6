namespace Tyuiu.KorovinIK.Sprint6.Task2.V20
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
            groupBoxCondition_KIK = new GroupBox();
            labelCondition_KIK = new Label();
            groupBoxInput_KIK = new GroupBox();
            labelStart_KIK = new Label();
            labelStop_KIK = new Label();
            textBoxStop_KIK = new TextBox();
            textBoxStart_KIK = new TextBox();
            buttonCalculate_KIK = new Button();
            buttonHelp_KIK = new Button();
            groupBoxOutput_KIK = new GroupBox();
            chartFunction_KIK = new System.Windows.Forms.DataVisualization.Charting.Chart();
            labelResult_KIK = new Label();
            dataGridViewFunction_KIK = new DataGridView();
            ColumnX_KIK = new DataGridViewTextBoxColumn();
            ColumnFx = new DataGridViewTextBoxColumn();
            groupBoxCondition_KIK.SuspendLayout();
            groupBoxInput_KIK.SuspendLayout();
            groupBoxOutput_KIK.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartFunction_KIK).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewFunction_KIK).BeginInit();
            SuspendLayout();
            // 
            // groupBoxCondition_KIK
            // 
            groupBoxCondition_KIK.Controls.Add(labelCondition_KIK);
            groupBoxCondition_KIK.Location = new Point(12, 12);
            groupBoxCondition_KIK.Name = "groupBoxCondition_KIK";
            groupBoxCondition_KIK.Size = new Size(580, 321);
            groupBoxCondition_KIK.TabIndex = 0;
            groupBoxCondition_KIK.TabStop = false;
            groupBoxCondition_KIK.Text = "Условие";
            // 
            // labelCondition_KIK
            // 
            labelCondition_KIK.AutoSize = true;
            labelCondition_KIK.Location = new Point(6, 27);
            labelCondition_KIK.Name = "labelCondition_KIK";
            labelCondition_KIK.Size = new Size(541, 75);
            labelCondition_KIK.TabIndex = 0;
            labelCondition_KIK.Text = "Протабулировать функцию \r\nF(x) = sin(x) / (x + 1,2) − sin(x) · 2 − 2x\r\nРезультат вывести в DataGridView и посторить график функиции\r\n";
            // 
            // groupBoxInput_KIK
            // 
            groupBoxInput_KIK.Controls.Add(labelStart_KIK);
            groupBoxInput_KIK.Controls.Add(labelStop_KIK);
            groupBoxInput_KIK.Controls.Add(textBoxStop_KIK);
            groupBoxInput_KIK.Controls.Add(textBoxStart_KIK);
            groupBoxInput_KIK.Location = new Point(12, 339);
            groupBoxInput_KIK.Name = "groupBoxInput_KIK";
            groupBoxInput_KIK.Size = new Size(344, 99);
            groupBoxInput_KIK.TabIndex = 1;
            groupBoxInput_KIK.TabStop = false;
            groupBoxInput_KIK.Text = "Ввод данных";
            // 
            // labelStart_KIK
            // 
            labelStart_KIK.AutoSize = true;
            labelStart_KIK.Location = new Point(0, 42);
            labelStart_KIK.Name = "labelStart_KIK";
            labelStart_KIK.Size = new Size(105, 25);
            labelStart_KIK.TabIndex = 2;
            labelStart_KIK.Text = "Старт шага:";
            // 
            // labelStop_KIK
            // 
            labelStop_KIK.AutoSize = true;
            labelStop_KIK.Location = new Point(178, 42);
            labelStop_KIK.Name = "labelStop_KIK";
            labelStop_KIK.Size = new Size(111, 25);
            labelStop_KIK.TabIndex = 3;
            labelStop_KIK.Text = "Конец шага:";
            // 
            // textBoxStop_KIK
            // 
            textBoxStop_KIK.Location = new Point(178, 70);
            textBoxStop_KIK.Name = "textBoxStop_KIK";
            textBoxStop_KIK.Size = new Size(150, 31);
            textBoxStop_KIK.TabIndex = 4;
            textBoxStop_KIK.Text = "5";
            // 
            // textBoxStart_KIK
            // 
            textBoxStart_KIK.Location = new Point(6, 70);
            textBoxStart_KIK.Name = "textBoxStart_KIK";
            textBoxStart_KIK.Size = new Size(150, 31);
            textBoxStart_KIK.TabIndex = 5;
            textBoxStart_KIK.Text = "-5";
            // 
            // buttonCalculate_KIK
            // 
            buttonCalculate_KIK.BackColor = Color.Green;
            buttonCalculate_KIK.Location = new Point(465, 343);
            buttonCalculate_KIK.Name = "buttonCalculate_KIK";
            buttonCalculate_KIK.Size = new Size(127, 101);
            buttonCalculate_KIK.TabIndex = 2;
            buttonCalculate_KIK.Text = "Выполнить";
            buttonCalculate_KIK.UseVisualStyleBackColor = false;
            buttonCalculate_KIK.Click += buttonCalculate_KIK_Click;
            buttonCalculate_KIK.MouseDown += buttonCalculate_KIK_MouseDown;
            buttonCalculate_KIK.MouseEnter += buttonCalculate_KIK_MouseEnter;
            buttonCalculate_KIK.MouseLeave += buttonCalculate_KIK_MouseLeave;
            buttonCalculate_KIK.MouseUp += buttonCalculate_KIK_MouseUp;
            // 
            // buttonHelp_KIK
            // 
            buttonHelp_KIK.BackColor = Color.DeepSkyBlue;
            buttonHelp_KIK.Location = new Point(362, 343);
            buttonHelp_KIK.Name = "buttonHelp_KIK";
            buttonHelp_KIK.Size = new Size(97, 101);
            buttonHelp_KIK.TabIndex = 3;
            buttonHelp_KIK.Text = "Справка";
            buttonHelp_KIK.UseVisualStyleBackColor = false;
            buttonHelp_KIK.Click += buttonHelp_KIK_Click;
            // 
            // groupBoxOutput_KIK
            // 
            groupBoxOutput_KIK.Controls.Add(chartFunction_KIK);
            groupBoxOutput_KIK.Controls.Add(labelResult_KIK);
            groupBoxOutput_KIK.Controls.Add(dataGridViewFunction_KIK);
            groupBoxOutput_KIK.Location = new Point(598, 12);
            groupBoxOutput_KIK.Name = "groupBoxOutput_KIK";
            groupBoxOutput_KIK.Size = new Size(661, 432);
            groupBoxOutput_KIK.TabIndex = 1;
            groupBoxOutput_KIK.TabStop = false;
            groupBoxOutput_KIK.Text = "Вывод данных";
            // 
            // chartFunction_KIK
            // 
            chartArea1.AxisX.IsLabelAutoFit = false;
            chartArea1.AxisX.LabelStyle.Angle = 1;
            chartArea1.AxisX.LabelStyle.Interval = 0D;
            chartArea1.Name = "ChartArea1";
            chartFunction_KIK.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            chartFunction_KIK.Legends.Add(legend1);
            chartFunction_KIK.Location = new Point(181, 27);
            chartFunction_KIK.Name = "chartFunction_KIK";
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Spline;
            series1.IsVisibleInLegend = false;
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            chartFunction_KIK.Series.Add(series1);
            chartFunction_KIK.Size = new Size(480, 405);
            chartFunction_KIK.TabIndex = 7;
            chartFunction_KIK.Text = "A";
            // 
            // labelResult_KIK
            // 
            labelResult_KIK.AutoSize = true;
            labelResult_KIK.Location = new Point(6, 27);
            labelResult_KIK.Name = "labelResult_KIK";
            labelResult_KIK.Size = new Size(93, 25);
            labelResult_KIK.TabIndex = 6;
            labelResult_KIK.Text = "Результат:";
            // 
            // dataGridViewFunction_KIK
            // 
            dataGridViewFunction_KIK.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewFunction_KIK.Columns.AddRange(new DataGridViewColumn[] { ColumnX_KIK, ColumnFx });
            dataGridViewFunction_KIK.Location = new Point(6, 55);
            dataGridViewFunction_KIK.Name = "dataGridViewFunction_KIK";
            dataGridViewFunction_KIK.RowHeadersVisible = false;
            dataGridViewFunction_KIK.RowHeadersWidth = 62;
            dataGridViewFunction_KIK.Size = new Size(169, 371);
            dataGridViewFunction_KIK.TabIndex = 0;
            dataGridViewFunction_KIK.CellContentClick += dataGridViewFunction_KIK_CellContentClick;
            // 
            // ColumnX_KIK
            // 
            ColumnX_KIK.HeaderText = "X";
            ColumnX_KIK.MinimumWidth = 8;
            ColumnX_KIK.Name = "ColumnX_KIK";
            ColumnX_KIK.Width = 70;
            // 
            // ColumnFx
            // 
            ColumnFx.HeaderText = "F(X)";
            ColumnFx.MinimumWidth = 8;
            ColumnFx.Name = "ColumnFx";
            ColumnFx.Width = 70;
            // 
            // FormMainAll_KIK
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1271, 450);
            Controls.Add(groupBoxOutput_KIK);
            Controls.Add(buttonHelp_KIK);
            Controls.Add(buttonCalculate_KIK);
            Controls.Add(groupBoxInput_KIK);
            Controls.Add(groupBoxCondition_KIK);
            Name = "FormMainAll_KIK";
            Text = "Спринт 6 | Таск 2 | Вариант 20 | Коровин И. К.";
            groupBoxCondition_KIK.ResumeLayout(false);
            groupBoxCondition_KIK.PerformLayout();
            groupBoxInput_KIK.ResumeLayout(false);
            groupBoxInput_KIK.PerformLayout();
            groupBoxOutput_KIK.ResumeLayout(false);
            groupBoxOutput_KIK.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)chartFunction_KIK).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewFunction_KIK).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxCondition_KIK;
        private Label labelCondition_KIK;
        private GroupBox groupBoxInput_KIK;
        private Label labelStart_KIK;
        private Label labelStop_KIK;
        private TextBox textBoxStop_KIK;
        private TextBox textBoxStart_KIK;
        private Button buttonCalculate_KIK;
        private Button buttonHelp_KIK;
        private GroupBox groupBoxOutput_KIK;
        private DataGridView dataGridViewFunction_KIK;
        private DataGridViewTextBoxColumn ColumnX_KIK;
        private DataGridViewTextBoxColumn ColumnFx;
        private Label labelResult_KIK;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartFunction_KIK;
    }
}
