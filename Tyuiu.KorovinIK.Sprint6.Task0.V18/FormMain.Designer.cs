namespace Tyuiu.KorovinIK.Sprint6.Task0.V18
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
            groupBoxCondition_KIK = new GroupBox();
            labelCondition_KIK = new Label();
            labelFormula_KIK = new Label();
            groupBoxInput_KIK = new GroupBox();
            labelX_KIK = new Label();
            textBoxX_KIK = new TextBox();
            groupBoxOutput_KIK = new GroupBox();
            labelResult_KIK = new Label();
            textBoxResult_KIK = new TextBox();
            buttonHelp_KIK = new Button();
            buttonCalculate_KIK = new Button();
            groupBoxCondition_KIK.SuspendLayout();
            groupBoxInput_KIK.SuspendLayout();
            groupBoxOutput_KIK.SuspendLayout();
            SuspendLayout();
            // 
            // groupBoxCondition_KIK
            // 
            groupBoxCondition_KIK.Controls.Add(labelCondition_KIK);
            groupBoxCondition_KIK.Controls.Add(labelFormula_KIK);
            groupBoxCondition_KIK.Location = new Point(16, 14);
            groupBoxCondition_KIK.Name = "groupBoxCondition_KIK";
            groupBoxCondition_KIK.Size = new Size(768, 226);
            groupBoxCondition_KIK.TabIndex = 0;
            groupBoxCondition_KIK.TabStop = false;
            groupBoxCondition_KIK.Text = "Условие";
            groupBoxCondition_KIK.Enter += groupBoxCondition_KIK_Enter;
            // 
            // labelCondition_KIK
            // 
            labelCondition_KIK.AutoSize = true;
            labelCondition_KIK.Location = new Point(16, 36);
            labelCondition_KIK.Name = "labelCondition_KIK";
            labelCondition_KIK.Size = new Size(362, 25);
            labelCondition_KIK.TabIndex = 0;
            labelCondition_KIK.Text = "Вычислить значение выражения при x = 3.";
            labelCondition_KIK.Click += labelCondition_KIK_Click;
            // 
            // labelFormula_KIK
            // 
            labelFormula_KIK.Location = new Point(500, 48);
            labelFormula_KIK.Name = "labelFormula_KIK";
            labelFormula_KIK.Size = new Size(260, 70);
            labelFormula_KIK.TabIndex = 1;
            labelFormula_KIK.Text = "y(x) = (x³ − 8) / (2x²)";
            labelFormula_KIK.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // groupBoxInput_KIK
            // 
            groupBoxInput_KIK.Controls.Add(labelX_KIK);
            groupBoxInput_KIK.Controls.Add(textBoxX_KIK);
            groupBoxInput_KIK.Location = new Point(16, 250);
            groupBoxInput_KIK.Name = "groupBoxInput_KIK";
            groupBoxInput_KIK.Size = new Size(480, 122);
            groupBoxInput_KIK.TabIndex = 1;
            groupBoxInput_KIK.TabStop = false;
            groupBoxInput_KIK.Text = "Ввод данных";
            // 
            // labelX_KIK
            // 
            labelX_KIK.AutoSize = true;
            labelX_KIK.Location = new Point(16, 34);
            labelX_KIK.Name = "labelX_KIK";
            labelX_KIK.Size = new Size(131, 25);
            labelX_KIK.TabIndex = 0;
            labelX_KIK.Text = "Переменная x:";
            labelX_KIK.Click += labelX_KIK_Click;
            // 
            // textBoxX_KIK
            // 
            textBoxX_KIK.Location = new Point(16, 68);
            textBoxX_KIK.Name = "textBoxX_KIK";
            textBoxX_KIK.ReadOnly = true;
            textBoxX_KIK.Size = new Size(160, 31);
            textBoxX_KIK.TabIndex = 1;
            textBoxX_KIK.Text = "3";
            textBoxX_KIK.TextChanged += textBoxX_KIK_TextChanged;
            // 
            // groupBoxOutput_KIK
            // 
            groupBoxOutput_KIK.Controls.Add(labelResult_KIK);
            groupBoxOutput_KIK.Controls.Add(textBoxResult_KIK);
            groupBoxOutput_KIK.Location = new Point(508, 250);
            groupBoxOutput_KIK.Name = "groupBoxOutput_KIK";
            groupBoxOutput_KIK.Size = new Size(276, 122);
            groupBoxOutput_KIK.TabIndex = 2;
            groupBoxOutput_KIK.TabStop = false;
            groupBoxOutput_KIK.Text = "Вывод данных";
            // 
            // labelResult_KIK
            // 
            labelResult_KIK.AutoSize = true;
            labelResult_KIK.Location = new Point(16, 34);
            labelResult_KIK.Name = "labelResult_KIK";
            labelResult_KIK.Size = new Size(93, 25);
            labelResult_KIK.TabIndex = 0;
            labelResult_KIK.Text = "Результат:";
            labelResult_KIK.Click += labelResult_KIK_Click;
            // 
            // textBoxResult_KIK
            // 
            textBoxResult_KIK.Location = new Point(16, 68);
            textBoxResult_KIK.Name = "textBoxResult_KIK";
            textBoxResult_KIK.ReadOnly = true;
            textBoxResult_KIK.Size = new Size(242, 31);
            textBoxResult_KIK.TabIndex = 1;
            // 
            // buttonHelp_KIK
            // 
            buttonHelp_KIK.AccessibleName = "Справка";
            buttonHelp_KIK.Location = new Point(508, 390);
            buttonHelp_KIK.Name = "buttonHelp_KIK";
            buttonHelp_KIK.Size = new Size(54, 42);
            buttonHelp_KIK.TabIndex = 3;
            buttonHelp_KIK.Text = "?";
            buttonHelp_KIK.Click += ButtonHelp_KIK_Click;
            // 
            // buttonCalculate_KIK
            // 
            buttonCalculate_KIK.Location = new Point(574, 390);
            buttonCalculate_KIK.Name = "buttonCalculate_KIK";
            buttonCalculate_KIK.Size = new Size(210, 42);
            buttonCalculate_KIK.TabIndex = 4;
            buttonCalculate_KIK.Text = "Выполнить";
            buttonCalculate_KIK.Click += ButtonCalculate_KIK_Click;
            // 
            // FormMainAll_KIK
            // 
            AcceptButton = buttonCalculate_KIK;
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(groupBoxCondition_KIK);
            Controls.Add(groupBoxInput_KIK);
            Controls.Add(groupBoxOutput_KIK);
            Controls.Add(buttonHelp_KIK);
            Controls.Add(buttonCalculate_KIK);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormMainAll_KIK";
            Text = "Спринт 6 | Таск 0 | Вариант 18 | Коровин И. К.";
            Load += FormMain_Load;
            groupBoxCondition_KIK.ResumeLayout(false);
            groupBoxCondition_KIK.PerformLayout();
            groupBoxInput_KIK.ResumeLayout(false);
            groupBoxInput_KIK.PerformLayout();
            groupBoxOutput_KIK.ResumeLayout(false);
            groupBoxOutput_KIK.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private GroupBox groupBoxCondition_KIK;
        private Label labelCondition_KIK;
        private Label labelFormula_KIK;
        private GroupBox groupBoxInput_KIK;
        private Label labelX_KIK;
        private TextBox textBoxX_KIK;
        private GroupBox groupBoxOutput_KIK;
        private Label labelResult_KIK;
        private TextBox textBoxResult_KIK;
        private Button buttonHelp_KIK;
        private Button buttonCalculate_KIK;
    }
}
