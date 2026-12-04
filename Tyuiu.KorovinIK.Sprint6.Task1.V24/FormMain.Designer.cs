namespace Tyuiu.KorovinIK.Sprint6.Task1.V24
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMainAll_KIK));
            groupBoxCondition_KIK = new GroupBox();
            labelCondition_KIK = new Label();
            groupBoxOutput_KIK = new GroupBox();
            textBoxResult_KIK = new TextBox();
            labelResult_KIK = new Label();
            groupBoxInput_KIK = new GroupBox();
            textBoxStop_KIK = new TextBox();
            textBoxStart_KIK = new TextBox();
            labelStop_KIK = new Label();
            labelStart_KIK = new Label();
            buttonCalculate_KIK = new Button();
            buttonHelp_KIK = new Button();
            groupBoxCondition_KIK.SuspendLayout();
            groupBoxOutput_KIK.SuspendLayout();
            groupBoxInput_KIK.SuspendLayout();
            SuspendLayout();
            // 
            // groupBoxCondition_KIK
            // 
            groupBoxCondition_KIK.Controls.Add(labelCondition_KIK);
            groupBoxCondition_KIK.Location = new Point(12, 23);
            groupBoxCondition_KIK.Name = "groupBoxCondition_KIK";
            groupBoxCondition_KIK.Size = new Size(484, 249);
            groupBoxCondition_KIK.TabIndex = 0;
            groupBoxCondition_KIK.TabStop = false;
            groupBoxCondition_KIK.Text = "Условие";
            // 
            // labelCondition_KIK
            // 
            labelCondition_KIK.AutoSize = true;
            labelCondition_KIK.Location = new Point(0, 27);
            labelCondition_KIK.Name = "labelCondition_KIK";
            labelCondition_KIK.Size = new Size(463, 150);
            labelCondition_KIK.TabIndex = 0;
            labelCondition_KIK.Text = resources.GetString("labelCondition_KIK.Text");
            // 
            // groupBoxOutput_KIK
            // 
            groupBoxOutput_KIK.Controls.Add(textBoxResult_KIK);
            groupBoxOutput_KIK.Controls.Add(labelResult_KIK);
            groupBoxOutput_KIK.Font = new Font("Microsoft Sans Serif", 8.25F);
            groupBoxOutput_KIK.Location = new Point(502, 23);
            groupBoxOutput_KIK.Name = "groupBoxOutput_KIK";
            groupBoxOutput_KIK.Size = new Size(286, 415);
            groupBoxOutput_KIK.TabIndex = 1;
            groupBoxOutput_KIK.TabStop = false;
            groupBoxOutput_KIK.Text = "Вывод данных";
            // 
            // textBoxResult_KIK
            // 
            textBoxResult_KIK.Font = new Font("Consolas", 8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            textBoxResult_KIK.Location = new Point(0, 65);
            textBoxResult_KIK.Multiline = true;
            textBoxResult_KIK.Name = "textBoxResult_KIK";
            textBoxResult_KIK.ReadOnly = true;
            textBoxResult_KIK.ScrollBars = ScrollBars.Vertical;
            textBoxResult_KIK.Size = new Size(274, 338);
            textBoxResult_KIK.TabIndex = 7;
            // 
            // labelResult_KIK
            // 
            labelResult_KIK.AutoSize = true;
            labelResult_KIK.Location = new Point(0, 37);
            labelResult_KIK.Name = "labelResult_KIK";
            labelResult_KIK.Size = new Size(102, 20);
            labelResult_KIK.TabIndex = 6;
            labelResult_KIK.Text = "Результат:";
            // 
            // groupBoxInput_KIK
            // 
            groupBoxInput_KIK.Controls.Add(textBoxStop_KIK);
            groupBoxInput_KIK.Controls.Add(textBoxStart_KIK);
            groupBoxInput_KIK.Controls.Add(labelStop_KIK);
            groupBoxInput_KIK.Controls.Add(labelStart_KIK);
            groupBoxInput_KIK.Location = new Point(12, 278);
            groupBoxInput_KIK.Name = "groupBoxInput_KIK";
            groupBoxInput_KIK.Size = new Size(324, 160);
            groupBoxInput_KIK.TabIndex = 2;
            groupBoxInput_KIK.TabStop = false;
            groupBoxInput_KIK.Text = "Ввод данных";
            // 
            // textBoxStop_KIK
            // 
            textBoxStop_KIK.Location = new Point(168, 98);
            textBoxStop_KIK.Name = "textBoxStop_KIK";
            textBoxStop_KIK.Size = new Size(150, 31);
            textBoxStop_KIK.TabIndex = 3;
            textBoxStop_KIK.Text = "5";
            // 
            // textBoxStart_KIK
            // 
            textBoxStart_KIK.Location = new Point(6, 98);
            textBoxStart_KIK.Name = "textBoxStart_KIK";
            textBoxStart_KIK.Size = new Size(150, 31);
            textBoxStart_KIK.TabIndex = 2;
            textBoxStart_KIK.Text = "-5";
            // 
            // labelStop_KIK
            // 
            labelStop_KIK.AutoSize = true;
            labelStop_KIK.Location = new Point(168, 70);
            labelStop_KIK.Name = "labelStop_KIK";
            labelStop_KIK.Size = new Size(111, 25);
            labelStop_KIK.TabIndex = 1;
            labelStop_KIK.Text = "Конец шага:";
            // 
            // labelStart_KIK
            // 
            labelStart_KIK.AutoSize = true;
            labelStart_KIK.Location = new Point(6, 70);
            labelStart_KIK.Name = "labelStart_KIK";
            labelStart_KIK.Size = new Size(105, 25);
            labelStart_KIK.TabIndex = 0;
            labelStart_KIK.Text = "Старт шага:";
            // 
            // buttonCalculate_KIK
            // 
            buttonCalculate_KIK.BackColor = Color.Green;
            buttonCalculate_KIK.Location = new Point(360, 361);
            buttonCalculate_KIK.Name = "buttonCalculate_KIK";
            buttonCalculate_KIK.Size = new Size(112, 77);
            buttonCalculate_KIK.TabIndex = 4;
            buttonCalculate_KIK.Text = "Выполнить";
            buttonCalculate_KIK.UseVisualStyleBackColor = false;
            buttonCalculate_KIK.Click += buttonCalculate_KIK_Click;
            // 
            // buttonHelp_KIK
            // 
            buttonHelp_KIK.BackColor = Color.DeepSkyBlue;
            buttonHelp_KIK.Location = new Point(360, 293);
            buttonHelp_KIK.Name = "buttonHelp_KIK";
            buttonHelp_KIK.Size = new Size(112, 62);
            buttonHelp_KIK.TabIndex = 5;
            buttonHelp_KIK.Text = "Справка";
            buttonHelp_KIK.UseVisualStyleBackColor = false;
            buttonHelp_KIK.Click += buttonHelp_KIK_Click;
            // 
            // FormMainAll_KIK
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(buttonHelp_KIK);
            Controls.Add(buttonCalculate_KIK);
            Controls.Add(groupBoxInput_KIK);
            Controls.Add(groupBoxOutput_KIK);
            Controls.Add(groupBoxCondition_KIK);
            Name = "FormMainAll_KIK";
            Text = "Спринт 6 | Таск 1 | Вариант 24 | Коровин И. К.";
            groupBoxCondition_KIK.ResumeLayout(false);
            groupBoxCondition_KIK.PerformLayout();
            groupBoxOutput_KIK.ResumeLayout(false);
            groupBoxOutput_KIK.PerformLayout();
            groupBoxInput_KIK.ResumeLayout(false);
            groupBoxInput_KIK.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxCondition_KIK;
        private GroupBox groupBoxOutput_KIK;
        private GroupBox groupBoxInput_KIK;
        private Label labelStart_KIK;
        private Label labelStop_KIK;
        private TextBox textBoxStop_KIK;
        private TextBox textBoxStart_KIK;
        private Button buttonCalculate_KIK;
        private Button buttonHelp_KIK;
        private Label labelResult_KIK;
        private Label labelCondition_KIK;
        private TextBox textBoxResult_KIK;
    }
}
