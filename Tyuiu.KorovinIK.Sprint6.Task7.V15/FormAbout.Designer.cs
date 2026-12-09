namespace Tyuiu.KorovinIK.Sprint6.Task7.V15
{
    partial class FormAbout
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pictureBox1 = new PictureBox();
            labelInfo_KIK = new Label();
            buttonOk_KIK = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.FormAboutPhoto;
            pictureBox1.Location = new Point(12, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(247, 268);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // labelInfo_KIK
            // 
            labelInfo_KIK.AutoSize = true;
            labelInfo_KIK.Location = new Point(321, 9);
            labelInfo_KIK.Name = "labelInfo_KIK";
            labelInfo_KIK.Size = new Size(457, 225);
            labelInfo_KIK.TabIndex = 1;
            labelInfo_KIK.Text = "Разработчик: Коровин И. К.\r\nГруппа: ИСТНб-26-1\r\n\r\nПрограмма разработана в рамках изучения языка C#\r\n\r\nТюменский индустриальный университет (c) 2026\r\nВысшая школа цифровых технологий  2026\r\n\r\nВнутреннее имя: Tyuiu.KorovinIK.Sprint6.Task7.V15";
            // 
            // buttonOk_KIK
            // 
            buttonOk_KIK.Location = new Point(666, 237);
            buttonOk_KIK.Name = "buttonOk_KIK";
            buttonOk_KIK.Size = new Size(112, 34);
            buttonOk_KIK.TabIndex = 2;
            buttonOk_KIK.Text = "Ok";
            buttonOk_KIK.UseVisualStyleBackColor = true;
            buttonOk_KIK.DialogResult = DialogResult.OK;
            // 
            // FormAbout
            // 
            AcceptButton = buttonOk_KIK;
            CancelButton = buttonOk_KIK;
            AutoScaleMode = AutoScaleMode.None;
            ClientSize = new Size(789, 280);
            Controls.Add(buttonOk_KIK);
            Controls.Add(labelInfo_KIK);
            Controls.Add(pictureBox1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormAbout";
            StartPosition = FormStartPosition.CenterParent;
            Text = "О программе ";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Label labelInfo_KIK;
        private Button buttonOk_KIK;
    }
}