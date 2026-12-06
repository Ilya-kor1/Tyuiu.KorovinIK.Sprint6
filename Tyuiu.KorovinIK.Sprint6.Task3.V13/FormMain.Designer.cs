namespace Tyuiu.KorovinIK.Sprint6.Task3.V13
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain_KIK));
            groupBoxCondition_KIK = new GroupBox();
            labelCondition_KIK = new Label();
            dataGridViewFunction_KIK = new DataGridView();
            groupBoxOutput_KIK = new GroupBox();
            dataGridViewResult_KIK = new DataGridView();
            buttonHelp_KIK = new Button();
            buttonCalculate_KIK = new Button();
            groupBoxCondition_KIK.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewFunction_KIK).BeginInit();
            groupBoxOutput_KIK.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult_KIK).BeginInit();
            SuspendLayout();
            // 
            // groupBoxCondition_KIK
            // 
            groupBoxCondition_KIK.Controls.Add(labelCondition_KIK);
            groupBoxCondition_KIK.Controls.Add(dataGridViewFunction_KIK);
            groupBoxCondition_KIK.Location = new Point(12, 12);
            groupBoxCondition_KIK.Name = "groupBoxCondition_KIK";
            groupBoxCondition_KIK.Size = new Size(530, 235);
            groupBoxCondition_KIK.TabIndex = 0;
            groupBoxCondition_KIK.TabStop = false;
            groupBoxCondition_KIK.Text = "Условие";
            // 
            // labelCondition_KIK
            // 
            labelCondition_KIK.Location = new Point(12, 24);
            labelCondition_KIK.Name = "labelCondition_KIK";
            labelCondition_KIK.Size = new Size(290, 190);
            labelCondition_KIK.TabIndex = 0;
            labelCondition_KIK.Text = resources.GetString("labelCondition_KIK.Text");
            // 
            // dataGridViewFunction_KIK
            // 
            dataGridViewFunction_KIK.AllowUserToAddRows = false;
            dataGridViewFunction_KIK.ColumnHeadersHeight = 34;
            dataGridViewFunction_KIK.Location = new Point(305, 24);
            dataGridViewFunction_KIK.Name = "dataGridViewFunction_KIK";
            dataGridViewFunction_KIK.ReadOnly = true;
            dataGridViewFunction_KIK.RowHeadersVisible = false;
            dataGridViewFunction_KIK.RowHeadersWidth = 62;
            dataGridViewFunction_KIK.Size = new Size(213, 198);
            dataGridViewFunction_KIK.TabIndex = 1;
            // 
            // groupBoxOutput_KIK
            // 
            groupBoxOutput_KIK.Controls.Add(dataGridViewResult_KIK);
            groupBoxOutput_KIK.Location = new Point(552, 12);
            groupBoxOutput_KIK.Name = "groupBoxOutput_KIK";
            groupBoxOutput_KIK.Size = new Size(240, 235);
            groupBoxOutput_KIK.TabIndex = 1;
            groupBoxOutput_KIK.TabStop = false;
            groupBoxOutput_KIK.Text = "Вывод данных";
            // 
            // dataGridViewResult_KIK
            // 
            dataGridViewResult_KIK.AllowUserToAddRows = false;
            dataGridViewResult_KIK.ColumnHeadersHeight = 34;
            dataGridViewResult_KIK.Location = new Point(12, 24);
            dataGridViewResult_KIK.Name = "dataGridViewResult_KIK";
            dataGridViewResult_KIK.ReadOnly = true;
            dataGridViewResult_KIK.RowHeadersVisible = false;
            dataGridViewResult_KIK.RowHeadersWidth = 62;
            dataGridViewResult_KIK.Size = new Size(216, 198);
            dataGridViewResult_KIK.TabIndex = 0;
            // 
            // buttonHelp_KIK
            // 
            buttonHelp_KIK.Location = new Point(605, 257);
            buttonHelp_KIK.Name = "buttonHelp_KIK";
            buttonHelp_KIK.Size = new Size(80, 29);
            buttonHelp_KIK.TabIndex = 2;
            buttonHelp_KIK.Text = "Справка";
            buttonHelp_KIK.Click += buttonHelp_KIK_Click;
            // 
            // buttonCalculate_KIK
            // 
            buttonCalculate_KIK.Location = new Point(691, 257);
            buttonCalculate_KIK.Name = "buttonCalculate_KIK";
            buttonCalculate_KIK.Size = new Size(101, 29);
            buttonCalculate_KIK.TabIndex = 3;
            buttonCalculate_KIK.Text = "Выполнить";
            buttonCalculate_KIK.Click += buttonCalculate_KIK_Click;
            // 
            // FormMain_KIK
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(804, 298);
            Controls.Add(groupBoxCondition_KIK);
            Controls.Add(groupBoxOutput_KIK);
            Controls.Add(buttonHelp_KIK);
            Controls.Add(buttonCalculate_KIK);
            Name = "FormMain_KIK";
            Text = "Спринт 6 | Таск 3 | Вариант 13 | Коровин И. К.";
            Load += FormMain_KIK_Load;
            groupBoxCondition_KIK.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewFunction_KIK).EndInit();
            groupBoxOutput_KIK.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult_KIK).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxCondition_KIK;
        private Label labelCondition_KIK;
        private DataGridView dataGridViewFunction_KIK;
        private GroupBox groupBoxOutput_KIK;
        private DataGridView dataGridViewResult_KIK;
        private Button buttonHelp_KIK;
        private Button buttonCalculate_KIK;
    }
}
