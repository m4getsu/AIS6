namespace AIS6
{
    partial class Form1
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
            groupBoxEmployeeData = new GroupBox();
            textBoxBaseSalary = new TextBox();
            labelBaseSalary = new Label();
            textBoxName = new TextBox();
            labelName = new Label();
            comboBoxEmployeeType = new ComboBox();
            labelEmployeeType = new Label();
            groupBoxDecorators = new GroupBox();
            textBoxCertYear = new TextBox();
            labelCertYear = new Label();
            textBoxExamTitle = new TextBox();
            labelExamTitle = new Label();
            checkBoxEnglishCert = new CheckBox();
            textBoxScienceArea = new TextBox();
            labelScienceArea = new Label();
            textBoxYear = new TextBox();
            labelYear = new Label();
            textBoxDissertationTitle = new TextBox();
            labelDissertationTitle = new Label();
            checkBoxAcademicDegree = new CheckBox();
            groupBoxBankService = new GroupBox();
            radioButtonGazprombank = new RadioButton();
            radioButtonSberbank = new RadioButton();
            buttonCreateEmployee = new Button();
            buttonChangeBank = new Button();
            groupBoxEmployeeList = new GroupBox();
            listBoxEmployees = new ListBox();
            groupBoxDetails = new GroupBox();
            richTextBoxDetails = new RichTextBox();
            labelTheme = new Label();
            comboBoxTheme = new ComboBox();
            groupBoxTestData = new GroupBox();
            labelGenerateCount = new Label();
            numericUpDownCount = new NumericUpDown();
            buttonGenerateBalanced = new Button();
            buttonGenerateRandom = new Button();
            progressBar = new ProgressBar();
            statusStrip = new StatusStrip();
            toolStripStatusLabel = new ToolStripStatusLabel();
            groupBoxEmployeeData.SuspendLayout();
            groupBoxDecorators.SuspendLayout();
            groupBoxBankService.SuspendLayout();
            groupBoxEmployeeList.SuspendLayout();
            groupBoxDetails.SuspendLayout();
            groupBoxTestData.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownCount).BeginInit();
            statusStrip.SuspendLayout();
            SuspendLayout();
            // 
            // groupBoxEmployeeData
            // 
            groupBoxEmployeeData.Controls.Add(textBoxBaseSalary);
            groupBoxEmployeeData.Controls.Add(labelBaseSalary);
            groupBoxEmployeeData.Controls.Add(textBoxName);
            groupBoxEmployeeData.Controls.Add(labelName);
            groupBoxEmployeeData.Controls.Add(comboBoxEmployeeType);
            groupBoxEmployeeData.Controls.Add(labelEmployeeType);
            groupBoxEmployeeData.Location = new Point(14, 16);
            groupBoxEmployeeData.Margin = new Padding(3, 4, 3, 4);
            groupBoxEmployeeData.Name = "groupBoxEmployeeData";
            groupBoxEmployeeData.Padding = new Padding(3, 4, 3, 4);
            groupBoxEmployeeData.Size = new Size(343, 200);
            groupBoxEmployeeData.TabIndex = 0;
            groupBoxEmployeeData.TabStop = false;
            groupBoxEmployeeData.Text = "Данные сотрудника";
            // 
            // textBoxBaseSalary
            // 
            textBoxBaseSalary.Location = new Point(149, 129);
            textBoxBaseSalary.Margin = new Padding(3, 4, 3, 4);
            textBoxBaseSalary.Name = "textBoxBaseSalary";
            textBoxBaseSalary.Size = new Size(171, 27);
            textBoxBaseSalary.TabIndex = 5;
            // 
            // labelBaseSalary
            // 
            labelBaseSalary.AutoSize = true;
            labelBaseSalary.Location = new Point(17, 133);
            labelBaseSalary.Name = "labelBaseSalary";
            labelBaseSalary.Size = new Size(136, 20);
            labelBaseSalary.TabIndex = 4;
            labelBaseSalary.Text = "Базовая зарплата:";
            // 
            // textBoxName
            // 
            textBoxName.Location = new Point(149, 83);
            textBoxName.Margin = new Padding(3, 4, 3, 4);
            textBoxName.Name = "textBoxName";
            textBoxName.Size = new Size(171, 27);
            textBoxName.TabIndex = 3;
            // 
            // labelName
            // 
            labelName.AutoSize = true;
            labelName.Location = new Point(17, 87);
            labelName.Name = "labelName";
            labelName.Size = new Size(42, 20);
            labelName.TabIndex = 2;
            labelName.Text = "Имя:";
            // 
            // comboBoxEmployeeType
            // 
            comboBoxEmployeeType.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxEmployeeType.FormattingEnabled = true;
            comboBoxEmployeeType.Items.AddRange(new object[] { "Engineer", "Manager", "Scientist" });
            comboBoxEmployeeType.Location = new Point(149, 36);
            comboBoxEmployeeType.Margin = new Padding(3, 4, 3, 4);
            comboBoxEmployeeType.Name = "comboBoxEmployeeType";
            comboBoxEmployeeType.Size = new Size(171, 28);
            comboBoxEmployeeType.TabIndex = 1;
            // 
            // labelEmployeeType
            // 
            labelEmployeeType.AutoSize = true;
            labelEmployeeType.Location = new Point(17, 40);
            labelEmployeeType.Name = "labelEmployeeType";
            labelEmployeeType.Size = new Size(121, 20);
            labelEmployeeType.TabIndex = 0;
            labelEmployeeType.Text = "Тип сотрудника:";
            // 
            // groupBoxDecorators
            // 
            groupBoxDecorators.Controls.Add(textBoxCertYear);
            groupBoxDecorators.Controls.Add(labelCertYear);
            groupBoxDecorators.Controls.Add(textBoxExamTitle);
            groupBoxDecorators.Controls.Add(labelExamTitle);
            groupBoxDecorators.Controls.Add(checkBoxEnglishCert);
            groupBoxDecorators.Controls.Add(textBoxScienceArea);
            groupBoxDecorators.Controls.Add(labelScienceArea);
            groupBoxDecorators.Controls.Add(textBoxYear);
            groupBoxDecorators.Controls.Add(labelYear);
            groupBoxDecorators.Controls.Add(textBoxDissertationTitle);
            groupBoxDecorators.Controls.Add(labelDissertationTitle);
            groupBoxDecorators.Controls.Add(checkBoxAcademicDegree);
            groupBoxDecorators.Location = new Point(14, 224);
            groupBoxDecorators.Margin = new Padding(3, 4, 3, 4);
            groupBoxDecorators.Name = "groupBoxDecorators";
            groupBoxDecorators.Padding = new Padding(3, 4, 3, 4);
            groupBoxDecorators.Size = new Size(343, 373);
            groupBoxDecorators.TabIndex = 1;
            groupBoxDecorators.TabStop = false;
            groupBoxDecorators.Text = "Дополнительные характеристики";
            // 
            // textBoxCertYear
            // 
            textBoxCertYear.Enabled = false;
            textBoxCertYear.Location = new Point(131, 289);
            textBoxCertYear.Margin = new Padding(3, 4, 3, 4);
            textBoxCertYear.Name = "textBoxCertYear";
            textBoxCertYear.Size = new Size(188, 27);
            textBoxCertYear.TabIndex = 11;
            // 
            // labelCertYear
            // 
            labelCertYear.AutoSize = true;
            labelCertYear.Enabled = false;
            labelCertYear.Location = new Point(40, 293);
            labelCertYear.Name = "labelCertYear";
            labelCertYear.Size = new Size(36, 20);
            labelCertYear.TabIndex = 10;
            labelCertYear.Text = "Год:";
            // 
            // textBoxExamTitle
            // 
            textBoxExamTitle.Enabled = false;
            textBoxExamTitle.Location = new Point(131, 249);
            textBoxExamTitle.Margin = new Padding(3, 4, 3, 4);
            textBoxExamTitle.Name = "textBoxExamTitle";
            textBoxExamTitle.Size = new Size(188, 27);
            textBoxExamTitle.TabIndex = 9;
            // 
            // labelExamTitle
            // 
            labelExamTitle.AutoSize = true;
            labelExamTitle.Enabled = false;
            labelExamTitle.Location = new Point(40, 253);
            labelExamTitle.Name = "labelExamTitle";
            labelExamTitle.Size = new Size(71, 20);
            labelExamTitle.TabIndex = 8;
            labelExamTitle.Text = "Экзамен:";
            // 
            // checkBoxEnglishCert
            // 
            checkBoxEnglishCert.AutoSize = true;
            checkBoxEnglishCert.Location = new Point(17, 213);
            checkBoxEnglishCert.Margin = new Padding(3, 4, 3, 4);
            checkBoxEnglishCert.Name = "checkBoxEnglishCert";
            checkBoxEnglishCert.Size = new Size(203, 24);
            checkBoxEnglishCert.TabIndex = 7;
            checkBoxEnglishCert.Text = "Сертификат английского";
            checkBoxEnglishCert.UseVisualStyleBackColor = true;
            checkBoxEnglishCert.CheckedChanged += checkBoxEnglishCert_CheckedChanged;
            // 
            // textBoxScienceArea
            // 
            textBoxScienceArea.Enabled = false;
            textBoxScienceArea.Location = new Point(131, 156);
            textBoxScienceArea.Margin = new Padding(3, 4, 3, 4);
            textBoxScienceArea.Name = "textBoxScienceArea";
            textBoxScienceArea.Size = new Size(188, 27);
            textBoxScienceArea.TabIndex = 6;
            // 
            // labelScienceArea
            // 
            labelScienceArea.AutoSize = true;
            labelScienceArea.Enabled = false;
            labelScienceArea.Location = new Point(40, 160);
            labelScienceArea.Name = "labelScienceArea";
            labelScienceArea.Size = new Size(69, 20);
            labelScienceArea.TabIndex = 5;
            labelScienceArea.Text = "Область:";
            // 
            // textBoxYear
            // 
            textBoxYear.Enabled = false;
            textBoxYear.Location = new Point(131, 116);
            textBoxYear.Margin = new Padding(3, 4, 3, 4);
            textBoxYear.Name = "textBoxYear";
            textBoxYear.Size = new Size(188, 27);
            textBoxYear.TabIndex = 4;
            // 
            // labelYear
            // 
            labelYear.AutoSize = true;
            labelYear.Enabled = false;
            labelYear.Location = new Point(40, 120);
            labelYear.Name = "labelYear";
            labelYear.Size = new Size(36, 20);
            labelYear.TabIndex = 3;
            labelYear.Text = "Год:";
            // 
            // textBoxDissertationTitle
            // 
            textBoxDissertationTitle.Enabled = false;
            textBoxDissertationTitle.Location = new Point(131, 76);
            textBoxDissertationTitle.Margin = new Padding(3, 4, 3, 4);
            textBoxDissertationTitle.Name = "textBoxDissertationTitle";
            textBoxDissertationTitle.Size = new Size(188, 27);
            textBoxDissertationTitle.TabIndex = 2;
            // 
            // labelDissertationTitle
            // 
            labelDissertationTitle.AutoSize = true;
            labelDissertationTitle.Enabled = false;
            labelDissertationTitle.Location = new Point(40, 80);
            labelDissertationTitle.Name = "labelDissertationTitle";
            labelDissertationTitle.Size = new Size(102, 20);
            labelDissertationTitle.TabIndex = 1;
            labelDissertationTitle.Text = "Диссертация:";
            // 
            // checkBoxAcademicDegree
            // 
            checkBoxAcademicDegree.AutoSize = true;
            checkBoxAcademicDegree.Location = new Point(17, 40);
            checkBoxAcademicDegree.Margin = new Padding(3, 4, 3, 4);
            checkBoxAcademicDegree.Name = "checkBoxAcademicDegree";
            checkBoxAcademicDegree.Size = new Size(140, 24);
            checkBoxAcademicDegree.TabIndex = 0;
            checkBoxAcademicDegree.Text = "Ученая степень";
            checkBoxAcademicDegree.UseVisualStyleBackColor = true;
            checkBoxAcademicDegree.CheckedChanged += checkBoxAcademicDegree_CheckedChanged;
            // 
            // groupBoxBankService
            // 
            groupBoxBankService.Controls.Add(radioButtonGazprombank);
            groupBoxBankService.Controls.Add(radioButtonSberbank);
            groupBoxBankService.Location = new Point(14, 605);
            groupBoxBankService.Margin = new Padding(3, 4, 3, 4);
            groupBoxBankService.Name = "groupBoxBankService";
            groupBoxBankService.Padding = new Padding(3, 4, 3, 4);
            groupBoxBankService.Size = new Size(343, 120);
            groupBoxBankService.TabIndex = 2;
            groupBoxBankService.TabStop = false;
            groupBoxBankService.Text = "Банковский сервис";
            // 
            // radioButtonGazprombank
            // 
            radioButtonGazprombank.AutoSize = true;
            radioButtonGazprombank.Location = new Point(17, 73);
            radioButtonGazprombank.Margin = new Padding(3, 4, 3, 4);
            radioButtonGazprombank.Name = "radioButtonGazprombank";
            radioButtonGazprombank.Size = new Size(239, 24);
            radioButtonGazprombank.TabIndex = 1;
            radioButtonGazprombank.Text = "Газпромбанк (комиссия 1.5%)";
            radioButtonGazprombank.UseVisualStyleBackColor = true;
            // 
            // radioButtonSberbank
            // 
            radioButtonSberbank.AutoSize = true;
            radioButtonSberbank.Checked = true;
            radioButtonSberbank.Location = new Point(17, 40);
            radioButtonSberbank.Margin = new Padding(3, 4, 3, 4);
            radioButtonSberbank.Name = "radioButtonSberbank";
            radioButtonSberbank.Size = new Size(203, 24);
            radioButtonSberbank.TabIndex = 0;
            radioButtonSberbank.TabStop = true;
            radioButtonSberbank.Text = "Сбербанк (комиссия 1%)";
            radioButtonSberbank.UseVisualStyleBackColor = true;
            // 
            // buttonCreateEmployee
            // 
            buttonCreateEmployee.Location = new Point(14, 747);
            buttonCreateEmployee.Margin = new Padding(3, 4, 3, 4);
            buttonCreateEmployee.Name = "buttonCreateEmployee";
            buttonCreateEmployee.Size = new Size(166, 53);
            buttonCreateEmployee.TabIndex = 3;
            buttonCreateEmployee.Text = "Создать сотрудника";
            buttonCreateEmployee.UseVisualStyleBackColor = true;
            buttonCreateEmployee.Click += buttonCreateEmployee_Click;
            // 
            // buttonChangeBank
            // 
            buttonChangeBank.Location = new Point(191, 747);
            buttonChangeBank.Margin = new Padding(3, 4, 3, 4);
            buttonChangeBank.Name = "buttonChangeBank";
            buttonChangeBank.Size = new Size(166, 53);
            buttonChangeBank.TabIndex = 4;
            buttonChangeBank.Text = "Сменить банк";
            buttonChangeBank.UseVisualStyleBackColor = true;
            buttonChangeBank.Click += buttonChangeBank_Click;
            // 
            // groupBoxEmployeeList
            // 
            groupBoxEmployeeList.Controls.Add(listBoxEmployees);
            groupBoxEmployeeList.Location = new Point(377, 16);
            groupBoxEmployeeList.Margin = new Padding(3, 4, 3, 4);
            groupBoxEmployeeList.Name = "groupBoxEmployeeList";
            groupBoxEmployeeList.Padding = new Padding(3, 4, 3, 4);
            groupBoxEmployeeList.Size = new Size(343, 784);
            groupBoxEmployeeList.TabIndex = 5;
            groupBoxEmployeeList.TabStop = false;
            groupBoxEmployeeList.Text = "Список сотрудников";
            // 
            // listBoxEmployees
            // 
            listBoxEmployees.FormattingEnabled = true;
            listBoxEmployees.Location = new Point(17, 40);
            listBoxEmployees.Margin = new Padding(3, 4, 3, 4);
            listBoxEmployees.Name = "listBoxEmployees";
            listBoxEmployees.Size = new Size(308, 724);
            listBoxEmployees.TabIndex = 0;
            listBoxEmployees.SelectedIndexChanged += listBoxEmployees_SelectedIndexChanged;
            // 
            // groupBoxDetails
            // 
            groupBoxDetails.Controls.Add(richTextBoxDetails);
            groupBoxDetails.Location = new Point(737, 16);
            groupBoxDetails.Margin = new Padding(3, 4, 3, 4);
            groupBoxDetails.Name = "groupBoxDetails";
            groupBoxDetails.Padding = new Padding(3, 4, 3, 4);
            groupBoxDetails.Size = new Size(491, 784);
            groupBoxDetails.TabIndex = 6;
            groupBoxDetails.TabStop = false;
            groupBoxDetails.Text = "Детальная информация";
            // 
            // richTextBoxDetails
            // 
            richTextBoxDetails.Font = new Font("Courier New", 9F);
            richTextBoxDetails.Location = new Point(17, 40);
            richTextBoxDetails.Margin = new Padding(3, 4, 3, 4);
            richTextBoxDetails.Name = "richTextBoxDetails";
            richTextBoxDetails.ReadOnly = true;
            richTextBoxDetails.Size = new Size(457, 724);
            richTextBoxDetails.TabIndex = 0;
            richTextBoxDetails.Text = "";
            // 
            // labelTheme
            // 
            labelTheme.AutoSize = true;
            labelTheme.Location = new Point(377, 827);
            labelTheme.Name = "labelTheme";
            labelTheme.Size = new Size(47, 20);
            labelTheme.TabIndex = 7;
            labelTheme.Text = "Тема:";
            // 
            // comboBoxTheme
            // 
            comboBoxTheme.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxTheme.FormattingEnabled = true;
            comboBoxTheme.Items.AddRange(new object[] { "Light", "Dark", "Corporate", "Vibrant" });
            comboBoxTheme.Location = new Point(427, 823);
            comboBoxTheme.Margin = new Padding(3, 4, 3, 4);
            comboBoxTheme.Name = "comboBoxTheme";
            comboBoxTheme.Size = new Size(137, 28);
            comboBoxTheme.TabIndex = 8;
            comboBoxTheme.SelectedIndexChanged += comboBoxTheme_SelectedIndexChanged;
            // 
            // groupBoxTestData
            // 
            groupBoxTestData.Controls.Add(labelGenerateCount);
            groupBoxTestData.Controls.Add(numericUpDownCount);
            groupBoxTestData.Controls.Add(buttonGenerateBalanced);
            groupBoxTestData.Controls.Add(buttonGenerateRandom);
            groupBoxTestData.Location = new Point(14, 807);
            groupBoxTestData.Margin = new Padding(3, 4, 3, 4);
            groupBoxTestData.Name = "groupBoxTestData";
            groupBoxTestData.Padding = new Padding(3, 4, 3, 4);
            groupBoxTestData.Size = new Size(343, 147);
            groupBoxTestData.TabIndex = 9;
            groupBoxTestData.TabStop = false;
            groupBoxTestData.Text = "Тестовые данные";
            // 
            // labelGenerateCount
            // 
            labelGenerateCount.AutoSize = true;
            labelGenerateCount.Location = new Point(17, 33);
            labelGenerateCount.Name = "labelGenerateCount";
            labelGenerateCount.Size = new Size(93, 20);
            labelGenerateCount.TabIndex = 0;
            labelGenerateCount.Text = "Количество:";
            // 
            // numericUpDownCount
            // 
            numericUpDownCount.Location = new Point(109, 31);
            numericUpDownCount.Margin = new Padding(3, 4, 3, 4);
            numericUpDownCount.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
            numericUpDownCount.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDownCount.Name = "numericUpDownCount";
            numericUpDownCount.Size = new Size(69, 27);
            numericUpDownCount.TabIndex = 1;
            numericUpDownCount.Value = new decimal(new int[] { 10, 0, 0, 0 });
            // 
            // buttonGenerateBalanced
            // 
            buttonGenerateBalanced.Location = new Point(17, 107);
            buttonGenerateBalanced.Margin = new Padding(3, 4, 3, 4);
            buttonGenerateBalanced.Name = "buttonGenerateBalanced";
            buttonGenerateBalanced.Size = new Size(309, 31);
            buttonGenerateBalanced.TabIndex = 3;
            buttonGenerateBalanced.Text = "Сгенерировать сбалансированных (по 3)";
            buttonGenerateBalanced.UseVisualStyleBackColor = true;
            buttonGenerateBalanced.Click += buttonGenerateBalanced_Click;
            // 
            // buttonGenerateRandom
            // 
            buttonGenerateRandom.Location = new Point(17, 73);
            buttonGenerateRandom.Margin = new Padding(3, 4, 3, 4);
            buttonGenerateRandom.Name = "buttonGenerateRandom";
            buttonGenerateRandom.Size = new Size(309, 31);
            buttonGenerateRandom.TabIndex = 2;
            buttonGenerateRandom.Text = "Сгенерировать случайных";
            buttonGenerateRandom.UseVisualStyleBackColor = true;
            buttonGenerateRandom.Click += buttonGenerateRandom_Click;
            // 
            // progressBar
            // 
            progressBar.Location = new Point(571, 827);
            progressBar.Margin = new Padding(3, 4, 3, 4);
            progressBar.Name = "progressBar";
            progressBar.Size = new Size(657, 24);
            progressBar.TabIndex = 10;
            progressBar.Visible = false;
            // 
            // statusStrip
            // 
            statusStrip.ImageScalingSize = new Size(20, 20);
            statusStrip.Items.AddRange(new ToolStripItem[] { toolStripStatusLabel });
            statusStrip.Location = new Point(0, 963);
            statusStrip.Name = "statusStrip";
            statusStrip.Padding = new Padding(1, 0, 16, 0);
            statusStrip.Size = new Size(1246, 26);
            statusStrip.TabIndex = 11;
            statusStrip.Text = "statusStrip";
            // 
            // toolStripStatusLabel
            // 
            toolStripStatusLabel.Name = "toolStripStatusLabel";
            toolStripStatusLabel.Size = new Size(48, 20);
            toolStripStatusLabel.Text = "Готов";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1246, 989);
            Controls.Add(statusStrip);
            Controls.Add(progressBar);
            Controls.Add(groupBoxTestData);
            Controls.Add(comboBoxTheme);
            Controls.Add(labelTheme);
            Controls.Add(groupBoxDetails);
            Controls.Add(groupBoxEmployeeList);
            Controls.Add(buttonChangeBank);
            Controls.Add(buttonCreateEmployee);
            Controls.Add(groupBoxBankService);
            Controls.Add(groupBoxDecorators);
            Controls.Add(groupBoxEmployeeData);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Система управления сотрудниками";
            Load += Form1_Load;
            groupBoxEmployeeData.ResumeLayout(false);
            groupBoxEmployeeData.PerformLayout();
            groupBoxDecorators.ResumeLayout(false);
            groupBoxDecorators.PerformLayout();
            groupBoxBankService.ResumeLayout(false);
            groupBoxBankService.PerformLayout();
            groupBoxEmployeeList.ResumeLayout(false);
            groupBoxDetails.ResumeLayout(false);
            groupBoxTestData.ResumeLayout(false);
            groupBoxTestData.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownCount).EndInit();
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.GroupBox groupBoxEmployeeData;
        private System.Windows.Forms.TextBox textBoxBaseSalary;
        private System.Windows.Forms.Label labelBaseSalary;
        private System.Windows.Forms.TextBox textBoxName;
        private System.Windows.Forms.Label labelName;
        private System.Windows.Forms.ComboBox comboBoxEmployeeType;
        private System.Windows.Forms.Label labelEmployeeType;
        private System.Windows.Forms.GroupBox groupBoxDecorators;
        private System.Windows.Forms.TextBox textBoxCertYear;
        private System.Windows.Forms.Label labelCertYear;
        private System.Windows.Forms.TextBox textBoxExamTitle;
        private System.Windows.Forms.Label labelExamTitle;
        private System.Windows.Forms.CheckBox checkBoxEnglishCert;
        private System.Windows.Forms.TextBox textBoxScienceArea;
        private System.Windows.Forms.Label labelScienceArea;
        private System.Windows.Forms.TextBox textBoxYear;
        private System.Windows.Forms.Label labelYear;
        private System.Windows.Forms.TextBox textBoxDissertationTitle;
        private System.Windows.Forms.Label labelDissertationTitle;
        private System.Windows.Forms.CheckBox checkBoxAcademicDegree;
        private System.Windows.Forms.GroupBox groupBoxBankService;
        private System.Windows.Forms.RadioButton radioButtonGazprombank;
        private System.Windows.Forms.RadioButton radioButtonSberbank;
        private System.Windows.Forms.Button buttonCreateEmployee;
        private System.Windows.Forms.Button buttonChangeBank;
        private System.Windows.Forms.GroupBox groupBoxEmployeeList;
        private System.Windows.Forms.ListBox listBoxEmployees;
        private System.Windows.Forms.GroupBox groupBoxDetails;
        private System.Windows.Forms.RichTextBox richTextBoxDetails;
        private System.Windows.Forms.Label labelTheme;
        private System.Windows.Forms.ComboBox comboBoxTheme;
        private System.Windows.Forms.GroupBox groupBoxTestData;
        private System.Windows.Forms.Button buttonGenerateRandom;
        private System.Windows.Forms.Button buttonGenerateBalanced;
        private System.Windows.Forms.NumericUpDown numericUpDownCount;
        private System.Windows.Forms.Label labelGenerateCount;
        private System.Windows.Forms.ProgressBar progressBar;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel;
    }
}
