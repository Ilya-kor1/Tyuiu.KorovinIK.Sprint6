namespace Tyuiu.KorovinIK.Sprint6.Task6.V10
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain_KIK));
            buttonOpenFail_KIK = new Button();
            buttonSaveFile_KIK = new Button();
            buttonHelp_KIK = new Button();
            groupBoxCondition_KIK = new GroupBox();
            labelCondition_KIK = new Label();
            openFileDialogTask_KIK = new OpenFileDialog();
            toolTip_KIK = new ToolTip(components);
            textBoxResulte_KIK = new TextBox();
            groupBoxInput_KIK = new GroupBox();
            textBoxLoadFile_KIK = new TextBox();
            groupBoxOutput_KIK = new GroupBox();
            textBoxRes_KIK = new TextBox();
            tableLayoutPanelInter_KIK = new TableLayoutPanel();
            panelCommands_KIK = new Panel();
            splitContainerText_KIK = new SplitContainer();
            groupBoxCondition_KIK.SuspendLayout();
            groupBoxInput_KIK.SuspendLayout();
            groupBoxOutput_KIK.SuspendLayout();
            tableLayoutPanelInter_KIK.SuspendLayout();
            panelCommands_KIK.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainerText_KIK).BeginInit();
            splitContainerText_KIK.Panel1.SuspendLayout();
            splitContainerText_KIK.Panel2.SuspendLayout();
            splitContainerText_KIK.SuspendLayout();
            SuspendLayout();
            // 
            // buttonOpenFail_KIK
            // 
            buttonOpenFail_KIK.Location = new Point(6, 12);
            buttonOpenFail_KIK.Name = "buttonOpenFail_KIK";
            buttonOpenFail_KIK.Size = new Size(171, 89);
            buttonOpenFail_KIK.TabIndex = 0;
            buttonOpenFail_KIK.Text = "Открыть файл";
            toolTip_KIK.SetToolTip(buttonOpenFail_KIK, "Открыть файл\r\nВыберите нужный файл для обработке");
            buttonOpenFail_KIK.UseVisualStyleBackColor = true;
            buttonOpenFail_KIK.Click += buttonOpenFail_KIK_Click;
            // 
            // buttonSaveFile_KIK
            // 
            buttonSaveFile_KIK.Location = new Point(192, 12);
            buttonSaveFile_KIK.Name = "buttonSaveFile_KIK";
            buttonSaveFile_KIK.Size = new Size(155, 89);
            buttonSaveFile_KIK.TabIndex = 1;
            buttonSaveFile_KIK.Text = "Выполнить";
            toolTip_KIK.SetToolTip(buttonSaveFile_KIK, "Производит посик файла вхождений символов \"w\"\r\nи конкатинирует строки в которых находиться \r\nэти символы ");
            buttonSaveFile_KIK.UseVisualStyleBackColor = true;
            buttonSaveFile_KIK.Click += buttonSaveFile_KIK_Click;
            // 
            // buttonHelp_KIK
            // 
            buttonHelp_KIK.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonHelp_KIK.Location = new Point(727, 33);
            buttonHelp_KIK.Name = "buttonHelp_KIK";
            buttonHelp_KIK.Size = new Size(137, 46);
            buttonHelp_KIK.TabIndex = 2;
            buttonHelp_KIK.Text = "О программе ";
            buttonHelp_KIK.UseVisualStyleBackColor = true;
            buttonHelp_KIK.Click += buttonHelp_KIK_Click;
            // 
            // groupBoxCondition_KIK
            // 
            groupBoxCondition_KIK.Controls.Add(labelCondition_KIK);
            groupBoxCondition_KIK.Dock = DockStyle.Fill;
            groupBoxCondition_KIK.Location = new Point(3, 111);
            groupBoxCondition_KIK.Name = "groupBoxCondition_KIK";
            groupBoxCondition_KIK.Size = new Size(877, 148);
            groupBoxCondition_KIK.TabIndex = 3;
            groupBoxCondition_KIK.TabStop = false;
            groupBoxCondition_KIK.Text = "Условие";
            // 
            // labelCondition_KIK
            // 
            labelCondition_KIK.Dock = DockStyle.Fill;
            labelCondition_KIK.Location = new Point(3, 27);
            labelCondition_KIK.Name = "labelCondition_KIK";
            labelCondition_KIK.Size = new Size(871, 118);
            labelCondition_KIK.TabIndex = 0;
            labelCondition_KIK.Text = resources.GetString("labelCondition_KIK.Text");
            // 
            // openFileDialogTask_KIK
            // 
            openFileDialogTask_KIK.FileName = "openFileDialog1";
            // 
            // toolTip_KIK
            // 
            toolTip_KIK.ToolTipIcon = ToolTipIcon.Info;
            toolTip_KIK.ToolTipTitle = "Подсказка ";
            // 
            // textBoxResulte_KIK
            // 
            textBoxResulte_KIK.Location = new Point(20, 59);
            textBoxResulte_KIK.Multiline = true;
            textBoxResulte_KIK.Name = "textBoxResulte_KIK";
            textBoxResulte_KIK.ScrollBars = ScrollBars.Vertical;
            textBoxResulte_KIK.Size = new Size(274, 68);
            textBoxResulte_KIK.TabIndex = 0;
            // 
            // groupBoxInput_KIK
            // 
            groupBoxInput_KIK.Controls.Add(textBoxLoadFile_KIK);
            groupBoxInput_KIK.Dock = DockStyle.Fill;
            groupBoxInput_KIK.Location = new Point(0, 0);
            groupBoxInput_KIK.Name = "groupBoxInput_KIK";
            groupBoxInput_KIK.Size = new Size(436, 317);
            groupBoxInput_KIK.TabIndex = 4;
            groupBoxInput_KIK.TabStop = false;
            groupBoxInput_KIK.Text = "Ввод";
            // 
            // textBoxLoadFile_KIK
            // 
            textBoxLoadFile_KIK.Dock = DockStyle.Fill;
            textBoxLoadFile_KIK.Location = new Point(3, 27);
            textBoxLoadFile_KIK.Multiline = true;
            textBoxLoadFile_KIK.Name = "textBoxLoadFile_KIK";
            textBoxLoadFile_KIK.ScrollBars = ScrollBars.Vertical;
            textBoxLoadFile_KIK.Size = new Size(430, 287);
            textBoxLoadFile_KIK.TabIndex = 0;
            // 
            // groupBoxOutput_KIK
            // 
            groupBoxOutput_KIK.Controls.Add(textBoxRes_KIK);
            groupBoxOutput_KIK.Dock = DockStyle.Fill;
            groupBoxOutput_KIK.Location = new Point(0, 0);
            groupBoxOutput_KIK.Name = "groupBoxOutput_KIK";
            groupBoxOutput_KIK.Size = new Size(437, 317);
            groupBoxOutput_KIK.TabIndex = 1;
            groupBoxOutput_KIK.TabStop = false;
            groupBoxOutput_KIK.Text = "Вывод";
            // 
            // textBoxRes_KIK
            // 
            textBoxRes_KIK.Dock = DockStyle.Fill;
            textBoxRes_KIK.Location = new Point(3, 27);
            textBoxRes_KIK.Multiline = true;
            textBoxRes_KIK.Name = "textBoxRes_KIK";
            textBoxRes_KIK.ScrollBars = ScrollBars.Vertical;
            textBoxRes_KIK.Size = new Size(431, 287);
            textBoxRes_KIK.TabIndex = 0;
            // 
            // tableLayoutPanelInter_KIK
            // 
            tableLayoutPanelInter_KIK.ColumnCount = 1;
            tableLayoutPanelInter_KIK.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanelInter_KIK.Controls.Add(panelCommands_KIK, 0, 0);
            tableLayoutPanelInter_KIK.Controls.Add(groupBoxCondition_KIK, 0, 1);
            tableLayoutPanelInter_KIK.Controls.Add(splitContainerText_KIK, 0, 2);
            tableLayoutPanelInter_KIK.Dock = DockStyle.Fill;
            tableLayoutPanelInter_KIK.Location = new Point(0, 0);
            tableLayoutPanelInter_KIK.Name = "tableLayoutPanelInter_KIK";
            tableLayoutPanelInter_KIK.RowCount = 3;
            tableLayoutPanelInter_KIK.RowStyles.Add(new RowStyle(SizeType.Absolute, 108F));
            tableLayoutPanelInter_KIK.RowStyles.Add(new RowStyle(SizeType.Absolute, 154F));
            tableLayoutPanelInter_KIK.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanelInter_KIK.Size = new Size(883, 585);
            tableLayoutPanelInter_KIK.TabIndex = 0;
            // 
            // panelCommands_KIK
            // 
            panelCommands_KIK.Controls.Add(buttonOpenFail_KIK);
            panelCommands_KIK.Controls.Add(buttonSaveFile_KIK);
            panelCommands_KIK.Controls.Add(buttonHelp_KIK);
            panelCommands_KIK.Dock = DockStyle.Fill;
            panelCommands_KIK.Location = new Point(0, 0);
            panelCommands_KIK.Margin = new Padding(0);
            panelCommands_KIK.Name = "panelCommands_KIK";
            panelCommands_KIK.Size = new Size(883, 108);
            panelCommands_KIK.TabIndex = 0;
            // 
            // splitContainerText_KIK
            // 
            splitContainerText_KIK.Dock = DockStyle.Fill;
            splitContainerText_KIK.Location = new Point(3, 265);
            splitContainerText_KIK.Name = "splitContainerText_KIK";
            // 
            // splitContainerText_KIK.Panel1
            // 
            splitContainerText_KIK.Panel1.Controls.Add(groupBoxInput_KIK);
            // 
            // splitContainerText_KIK.Panel2
            // 
            splitContainerText_KIK.Panel2.Controls.Add(groupBoxOutput_KIK);
            splitContainerText_KIK.Size = new Size(877, 317);
            splitContainerText_KIK.SplitterDistance = 436;
            splitContainerText_KIK.TabIndex = 4;
            // 
            // FormMain_KIK
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(883, 585);
            Controls.Add(tableLayoutPanelInter_KIK);
            MinimumSize = new Size(700, 460);
            Name = "FormMain_KIK";
            Text = "Спринт 6 | Таск 6 | Вариант 10 | Коровин И. К.";
            Load += FormMain_KIK_Load;
            groupBoxCondition_KIK.ResumeLayout(false);
            groupBoxInput_KIK.ResumeLayout(false);
            groupBoxInput_KIK.PerformLayout();
            groupBoxOutput_KIK.ResumeLayout(false);
            groupBoxOutput_KIK.PerformLayout();
            tableLayoutPanelInter_KIK.ResumeLayout(false);
            panelCommands_KIK.ResumeLayout(false);
            splitContainerText_KIK.Panel1.ResumeLayout(false);
            splitContainerText_KIK.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainerText_KIK).EndInit();
            splitContainerText_KIK.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Button buttonOpenFail_KIK;
        private Button buttonSaveFile_KIK;
        private Button buttonHelp_KIK;
        private GroupBox groupBoxCondition_KIK;
        private Label labelCondition_KIK;
        
       
        
        
        
        
        
        
        
        private OpenFileDialog openFileDialogTask_KIK;
        private ToolTip toolTip_KIK;
        
        private TextBox textBoxResulte_KIK;
        
        private GroupBox groupBoxInput_KIK;
        private TextBox textBoxLoadFile_KIK;
        private GroupBox groupBoxOutput_KIK;
        private TextBox textBoxRes_KIK;
        private TableLayoutPanel tableLayoutPanelInter_KIK;
        private Panel panelCommands_KIK;
        private SplitContainer splitContainerText_KIK;
    }
}
