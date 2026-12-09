namespace Tyuiu.KorovinIK.Sprint6.Task5.V7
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Title title1 = new System.Windows.Forms.DataVisualization.Charting.Title();
            chartFunction_KIK = new System.Windows.Forms.DataVisualization.Charting.Chart();
            groupBoxCondition_KIK = new GroupBox();
            labelCondition_KIK = new Label();
            buttonOpen_KIK = new Button();
            buttonCalculate_KIK = new Button();
            buttonHelp_KIK = new Button();
            groupBoxOutput_KIK = new GroupBox();
            dataGridViewNums_KIK = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)chartFunction_KIK).BeginInit();
            groupBoxCondition_KIK.SuspendLayout();
            groupBoxOutput_KIK.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewNums_KIK).BeginInit();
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
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            chartFunction_KIK.Series.Add(series1);
            chartFunction_KIK.Size = new Size(811, 439);
            chartFunction_KIK.TabIndex = 0;
            chartFunction_KIK.Text = "chart1";
            title1.Name = "FilteredNumbers";
            title1.Text = "Числа больше 5";
            chartFunction_KIK.Titles.Add(title1);
            // 
            // groupBoxCondition_KIK
            // 
            groupBoxCondition_KIK.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            groupBoxCondition_KIK.Controls.Add(labelCondition_KIK);
            groupBoxCondition_KIK.Location = new Point(0, 0);
            groupBoxCondition_KIK.Name = "groupBoxCondition_KIK";
            groupBoxCondition_KIK.Size = new Size(670, 124);
            groupBoxCondition_KIK.TabIndex = 1;
            groupBoxCondition_KIK.TabStop = false;
            groupBoxCondition_KIK.Text = "Условие";
            // 
            // labelCondition_KIK
            // 
            labelCondition_KIK.AutoSize = true;
            labelCondition_KIK.Location = new Point(3, 27);
            labelCondition_KIK.Name = "labelCondition_KIK";
            labelCondition_KIK.Size = new Size(501, 75);
            labelCondition_KIK.TabIndex = 0;
            labelCondition_KIK.Text = "Прочитать из файла список из 20 чисел.\r\nВывести в таблицу числа больше 5 и построить диаграмму.\r\nОкруглить значения до трёх знаков после запятой.";
            // 
            // buttonOpen_KIK
            // 
            buttonOpen_KIK.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonOpen_KIK.BackColor = Color.CornflowerBlue;
            buttonOpen_KIK.Cursor = Cursors.Hand;
            buttonOpen_KIK.Location = new Point(918, 39);
            buttonOpen_KIK.Name = "buttonOpen_KIK";
            buttonOpen_KIK.Size = new Size(112, 85);
            buttonOpen_KIK.TabIndex = 4;
            buttonOpen_KIK.Text = "Открыть файл";
            buttonOpen_KIK.UseVisualStyleBackColor = false;
            buttonOpen_KIK.Click += buttonOpen_KIK_Click;
            // 
            // buttonCalculate_KIK
            // 
            buttonCalculate_KIK.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonCalculate_KIK.BackColor = Color.Green;
            buttonCalculate_KIK.Cursor = Cursors.Hand;
            buttonCalculate_KIK.Location = new Point(800, 39);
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
            buttonHelp_KIK.Click += buttonHelp_KIK_Click;
            // 
            // groupBoxOutput_KIK
            // 
            groupBoxOutput_KIK.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            groupBoxOutput_KIK.Controls.Add(dataGridViewNums_KIK);
            groupBoxOutput_KIK.Controls.Add(chartFunction_KIK);
            groupBoxOutput_KIK.Location = new Point(12, 130);
            groupBoxOutput_KIK.Name = "groupBoxOutput_KIK";
            groupBoxOutput_KIK.Size = new Size(1136, 475);
            groupBoxOutput_KIK.TabIndex = 7;
            groupBoxOutput_KIK.TabStop = false;
            groupBoxOutput_KIK.Text = "Вывод данных";
            // 
            // dataGridViewNums_KIK
            // 
            dataGridViewNums_KIK.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewNums_KIK.Location = new Point(3, 30);
            dataGridViewNums_KIK.Name = "dataGridViewNums_KIK";
            dataGridViewNums_KIK.RowHeadersVisible = false;
            dataGridViewNums_KIK.RowHeadersWidth = 62;
            dataGridViewNums_KIK.Size = new Size(310, 439);
            dataGridViewNums_KIK.TabIndex = 1;
            // 
            // FormMain_KIK
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1160, 617);
            Controls.Add(groupBoxOutput_KIK);
            Controls.Add(buttonHelp_KIK);
            Controls.Add(buttonOpen_KIK);
            Controls.Add(buttonCalculate_KIK);
            Controls.Add(groupBoxCondition_KIK);
            MinimumSize = new Size(990, 420);
            Name = "FormMain_KIK";
            Text = "Спринт 6 | Таск 5 | Вариант 7 | Коровин И. К.";
            Load += FormMain_Load;
            ((System.ComponentModel.ISupportInitialize)chartFunction_KIK).EndInit();
            groupBoxCondition_KIK.ResumeLayout(false);
            groupBoxCondition_KIK.PerformLayout();
            groupBoxOutput_KIK.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewNums_KIK).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.DataVisualization.Charting.Chart chartFunction_KIK;
        private GroupBox groupBoxCondition_KIK;
        private Button buttonHelp_KIK;
        private Button buttonOpen_KIK;
        private Button buttonCalculate_KIK;
        private GroupBox groupBoxOutput_KIK;
        private Label labelCondition_KIK;
        private DataGridView dataGridViewNums_KIK;
    }
}
