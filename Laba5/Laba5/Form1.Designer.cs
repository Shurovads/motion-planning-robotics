namespace Laba5
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.pictureBox = new System.Windows.Forms.PictureBox();
            this.btnLoadFile = new System.Windows.Forms.Button();
            this.listBoxFileContent = new System.Windows.Forms.ListBox();
            this.startX = new System.Windows.Forms.TextBox();
            this.startY = new System.Windows.Forms.TextBox();
            this.setStart = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.finishY = new System.Windows.Forms.TextBox();
            this.finishX = new System.Windows.Forms.TextBox();
            this.setFinish = new System.Windows.Forms.Button();
            this.txtMaxDistance = new System.Windows.Forms.TextBox();
            this.checkBoxAllLines = new System.Windows.Forms.CheckBox();
            this.checkBoxLongLines = new System.Windows.Forms.CheckBox();
            this.checkBoxDeleteLines = new System.Windows.Forms.CheckBox();
            this.checkBoxFindLines = new System.Windows.Forms.CheckBox();
            this.checkBoxOrange = new System.Windows.Forms.CheckBox();
            this.buttonCSV = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // pictureBox
            // 
            this.pictureBox.Location = new System.Drawing.Point(529, 44);
            this.pictureBox.Name = "pictureBox";
            this.pictureBox.Size = new System.Drawing.Size(640, 400);
            this.pictureBox.TabIndex = 0;
            this.pictureBox.TabStop = false;
            this.pictureBox.MouseClick += new System.Windows.Forms.MouseEventHandler(this.pictureBox_MouseClick);
            // 
            // btnLoadFile
            // 
            this.btnLoadFile.Location = new System.Drawing.Point(12, 12);
            this.btnLoadFile.Name = "btnLoadFile";
            this.btnLoadFile.Size = new System.Drawing.Size(128, 38);
            this.btnLoadFile.TabIndex = 1;
            this.btnLoadFile.Text = "Загрузка";
            this.btnLoadFile.UseVisualStyleBackColor = true;
            this.btnLoadFile.Click += new System.EventHandler(this.btnLoadFile_Click);
            // 
            // listBoxFileContent
            // 
            this.listBoxFileContent.FormattingEnabled = true;
            this.listBoxFileContent.ItemHeight = 16;
            this.listBoxFileContent.Location = new System.Drawing.Point(166, 12);
            this.listBoxFileContent.Name = "listBoxFileContent";
            this.listBoxFileContent.Size = new System.Drawing.Size(328, 196);
            this.listBoxFileContent.TabIndex = 2;
            // 
            // startX
            // 
            this.startX.Location = new System.Drawing.Point(6, 21);
            this.startX.Name = "startX";
            this.startX.Size = new System.Drawing.Size(50, 22);
            this.startX.TabIndex = 3;
            // 
            // startY
            // 
            this.startY.Location = new System.Drawing.Point(62, 21);
            this.startY.Name = "startY";
            this.startY.Size = new System.Drawing.Size(51, 22);
            this.startY.TabIndex = 4;
            // 
            // setStart
            // 
            this.setStart.Location = new System.Drawing.Point(6, 49);
            this.setStart.Name = "setStart";
            this.setStart.Size = new System.Drawing.Size(108, 34);
            this.setStart.TabIndex = 5;
            this.setStart.Text = "Старт";
            this.setStart.UseVisualStyleBackColor = true;
            this.setStart.Click += new System.EventHandler(this.setStart_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.finishY);
            this.groupBox1.Controls.Add(this.finishX);
            this.groupBox1.Controls.Add(this.setFinish);
            this.groupBox1.Controls.Add(this.startX);
            this.groupBox1.Controls.Add(this.setStart);
            this.groupBox1.Controls.Add(this.startY);
            this.groupBox1.Location = new System.Drawing.Point(12, 56);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(129, 166);
            this.groupBox1.TabIndex = 6;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "groupBox1";
            // 
            // finishY
            // 
            this.finishY.Location = new System.Drawing.Point(62, 94);
            this.finishY.Name = "finishY";
            this.finishY.Size = new System.Drawing.Size(51, 22);
            this.finishY.TabIndex = 8;
            // 
            // finishX
            // 
            this.finishX.Location = new System.Drawing.Point(6, 94);
            this.finishX.Name = "finishX";
            this.finishX.Size = new System.Drawing.Size(50, 22);
            this.finishX.TabIndex = 7;
            // 
            // setFinish
            // 
            this.setFinish.Location = new System.Drawing.Point(6, 127);
            this.setFinish.Name = "setFinish";
            this.setFinish.Size = new System.Drawing.Size(107, 33);
            this.setFinish.TabIndex = 6;
            this.setFinish.Text = "Финиш";
            this.setFinish.UseVisualStyleBackColor = true;
            this.setFinish.Click += new System.EventHandler(this.setFinish_Click);
            // 
            // txtMaxDistance
            // 
            this.txtMaxDistance.Location = new System.Drawing.Point(18, 250);
            this.txtMaxDistance.Name = "txtMaxDistance";
            this.txtMaxDistance.Size = new System.Drawing.Size(100, 22);
            this.txtMaxDistance.TabIndex = 7;
            // 
            // checkBoxAllLines
            // 
            this.checkBoxAllLines.AutoSize = true;
            this.checkBoxAllLines.Location = new System.Drawing.Point(18, 289);
            this.checkBoxAllLines.Name = "checkBoxAllLines";
            this.checkBoxAllLines.Size = new System.Drawing.Size(96, 20);
            this.checkBoxAllLines.TabIndex = 8;
            this.checkBoxAllLines.Text = "Все линии";
            this.checkBoxAllLines.UseVisualStyleBackColor = true;
            this.checkBoxAllLines.CheckedChanged += new System.EventHandler(this.checkBoxAllLines_CheckedChanged);
            // 
            // checkBoxLongLines
            // 
            this.checkBoxLongLines.AutoSize = true;
            this.checkBoxLongLines.Location = new System.Drawing.Point(18, 316);
            this.checkBoxLongLines.Name = "checkBoxLongLines";
            this.checkBoxLongLines.Size = new System.Drawing.Size(186, 20);
            this.checkBoxLongLines.TabIndex = 9;
            this.checkBoxLongLines.Text = "Установка длины линий";
            this.checkBoxLongLines.UseVisualStyleBackColor = true;
            this.checkBoxLongLines.CheckedChanged += new System.EventHandler(this.checkBoxLongLines_CheckedChanged);
            // 
            // checkBoxDeleteLines
            // 
            this.checkBoxDeleteLines.AutoSize = true;
            this.checkBoxDeleteLines.Location = new System.Drawing.Point(18, 343);
            this.checkBoxDeleteLines.Name = "checkBoxDeleteLines";
            this.checkBoxDeleteLines.Size = new System.Drawing.Size(286, 20);
            this.checkBoxDeleteLines.TabIndex = 10;
            this.checkBoxDeleteLines.Text = "Исключение линий через препятствия ";
            this.checkBoxDeleteLines.UseVisualStyleBackColor = true;
            this.checkBoxDeleteLines.CheckedChanged += new System.EventHandler(this.checkBoxDeleteLines_CheckedChanged);
            // 
            // checkBoxFindLines
            // 
            this.checkBoxFindLines.AutoSize = true;
            this.checkBoxFindLines.Location = new System.Drawing.Point(18, 370);
            this.checkBoxFindLines.Name = "checkBoxFindLines";
            this.checkBoxFindLines.Size = new System.Drawing.Size(164, 20);
            this.checkBoxFindLines.TabIndex = 11;
            this.checkBoxFindLines.Text = "Найденный маршрут";
            this.checkBoxFindLines.UseVisualStyleBackColor = true;
            this.checkBoxFindLines.CheckedChanged += new System.EventHandler(this.checkBoxFindLines_CheckedChanged);
            // 
            // checkBoxOrange
            // 
            this.checkBoxOrange.AutoSize = true;
            this.checkBoxOrange.Location = new System.Drawing.Point(18, 396);
            this.checkBoxOrange.Name = "checkBoxOrange";
            this.checkBoxOrange.Size = new System.Drawing.Size(429, 20);
            this.checkBoxOrange.TabIndex = 12;
            this.checkBoxOrange.Text = "Полигоны пересекающиеся с маршрутом сделать оранжевым";
            this.checkBoxOrange.UseVisualStyleBackColor = true;
            this.checkBoxOrange.CheckedChanged += new System.EventHandler(this.checkBoxOrange_CheckedChanged);
            // 
            // buttonCSV
            // 
            this.buttonCSV.Location = new System.Drawing.Point(18, 420);
            this.buttonCSV.Name = "buttonCSV";
            this.buttonCSV.Size = new System.Drawing.Size(75, 23);
            this.buttonCSV.TabIndex = 13;
            this.buttonCSV.Text = "CSV";
            this.buttonCSV.UseVisualStyleBackColor = true;
            this.buttonCSV.Click += new System.EventHandler(this.buttonCSV_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1398, 544);
            this.Controls.Add(this.buttonCSV);
            this.Controls.Add(this.checkBoxOrange);
            this.Controls.Add(this.checkBoxFindLines);
            this.Controls.Add(this.checkBoxDeleteLines);
            this.Controls.Add(this.checkBoxLongLines);
            this.Controls.Add(this.checkBoxAllLines);
            this.Controls.Add(this.txtMaxDistance);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.listBoxFileContent);
            this.Controls.Add(this.btnLoadFile);
            this.Controls.Add(this.pictureBox);
            this.Name = "Form1";
            this.Text = "ShurovaDS221-327";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox;
        private System.Windows.Forms.Button btnLoadFile;
        private System.Windows.Forms.ListBox listBoxFileContent;
        private System.Windows.Forms.TextBox startX;
        private System.Windows.Forms.TextBox startY;
        private System.Windows.Forms.Button setStart;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox finishY;
        private System.Windows.Forms.TextBox finishX;
        private System.Windows.Forms.Button setFinish;
        private System.Windows.Forms.TextBox txtMaxDistance;
        private System.Windows.Forms.CheckBox checkBoxAllLines;
        private System.Windows.Forms.CheckBox checkBoxLongLines;
        private System.Windows.Forms.CheckBox checkBoxDeleteLines;
        private System.Windows.Forms.CheckBox checkBoxFindLines;
        private System.Windows.Forms.CheckBox checkBoxOrange;
        private System.Windows.Forms.Button buttonCSV;
    }
}

