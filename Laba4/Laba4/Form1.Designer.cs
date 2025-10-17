namespace Laba4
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
            this.loadButton = new System.Windows.Forms.Button();
            this.saveButton = new System.Windows.Forms.Button();
            this.setStartButton = new System.Windows.Forms.Button();
            this.setFinishButton = new System.Windows.Forms.Button();
            this.startX = new System.Windows.Forms.TextBox();
            this.startY = new System.Windows.Forms.TextBox();
            this.finishX = new System.Windows.Forms.TextBox();
            this.finishY = new System.Windows.Forms.TextBox();
            this.startSimulationButton = new System.Windows.Forms.Button();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.checkBox = new System.Windows.Forms.CheckBox();
            this.csvButton = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox
            // 
            this.pictureBox.Location = new System.Drawing.Point(194, 12);
            this.pictureBox.Name = "pictureBox";
            this.pictureBox.Size = new System.Drawing.Size(640, 400);
            this.pictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.pictureBox.TabIndex = 0;
            this.pictureBox.TabStop = false;
            this.pictureBox.MouseClick += new System.Windows.Forms.MouseEventHandler(this.pictureBox_MouseClick);
            // 
            // loadButton
            // 
            this.loadButton.Location = new System.Drawing.Point(12, 12);
            this.loadButton.Name = "loadButton";
            this.loadButton.Size = new System.Drawing.Size(126, 51);
            this.loadButton.TabIndex = 1;
            this.loadButton.Text = "Загрузка карты";
            this.loadButton.UseVisualStyleBackColor = true;
            this.loadButton.Click += new System.EventHandler(this.loadButton_Click);
            // 
            // saveButton
            // 
            this.saveButton.Location = new System.Drawing.Point(12, 77);
            this.saveButton.Name = "saveButton";
            this.saveButton.Size = new System.Drawing.Size(125, 51);
            this.saveButton.TabIndex = 2;
            this.saveButton.Text = "Сохранение карты";
            this.saveButton.UseVisualStyleBackColor = true;
            this.saveButton.Click += new System.EventHandler(this.saveButton_Click);
            // 
            // setStartButton
            // 
            this.setStartButton.Location = new System.Drawing.Point(12, 187);
            this.setStartButton.Name = "setStartButton";
            this.setStartButton.Size = new System.Drawing.Size(125, 52);
            this.setStartButton.TabIndex = 3;
            this.setStartButton.Text = "Точка старта ";
            this.setStartButton.UseVisualStyleBackColor = true;
            this.setStartButton.Click += new System.EventHandler(this.setStartButton_Click);
            // 
            // setFinishButton
            // 
            this.setFinishButton.Location = new System.Drawing.Point(12, 287);
            this.setFinishButton.Name = "setFinishButton";
            this.setFinishButton.Size = new System.Drawing.Size(125, 55);
            this.setFinishButton.TabIndex = 4;
            this.setFinishButton.Text = "Точка финиша";
            this.setFinishButton.UseVisualStyleBackColor = true;
            this.setFinishButton.Click += new System.EventHandler(this.setFinishButton_Click);
            // 
            // startX
            // 
            this.startX.Location = new System.Drawing.Point(12, 149);
            this.startX.Name = "startX";
            this.startX.Size = new System.Drawing.Size(58, 22);
            this.startX.TabIndex = 5;
            // 
            // startY
            // 
            this.startY.Location = new System.Drawing.Point(79, 149);
            this.startY.Name = "startY";
            this.startY.Size = new System.Drawing.Size(58, 22);
            this.startY.TabIndex = 6;
            // 
            // finishX
            // 
            this.finishX.Location = new System.Drawing.Point(13, 259);
            this.finishX.Name = "finishX";
            this.finishX.Size = new System.Drawing.Size(57, 22);
            this.finishX.TabIndex = 7;
            // 
            // finishY
            // 
            this.finishY.Location = new System.Drawing.Point(79, 259);
            this.finishY.Name = "finishY";
            this.finishY.Size = new System.Drawing.Size(59, 22);
            this.finishY.TabIndex = 8;
            // 
            // startSimulationButton
            // 
            this.startSimulationButton.Location = new System.Drawing.Point(13, 362);
            this.startSimulationButton.Name = "startSimulationButton";
            this.startSimulationButton.Size = new System.Drawing.Size(125, 40);
            this.startSimulationButton.TabIndex = 9;
            this.startSimulationButton.Text = "Поиск пути";
            this.startSimulationButton.UseVisualStyleBackColor = true;
            this.startSimulationButton.Click += new System.EventHandler(this.startSimulationButton_Click);
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(13, 490);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(100, 22);
            this.textBox1.TabIndex = 10;
            this.textBox1.Visible = false;
            // 
            // checkBox
            // 
            this.checkBox.AutoSize = true;
            this.checkBox.Location = new System.Drawing.Point(13, 428);
            this.checkBox.Name = "checkBox";
            this.checkBox.Size = new System.Drawing.Size(152, 20);
            this.checkBox.TabIndex = 11;
            this.checkBox.Text = "Показать все пути";
            this.checkBox.UseVisualStyleBackColor = true;
            this.checkBox.CheckedChanged += new System.EventHandler(this.checkBox_CheckedChanged);
            // 
            // csvButton
            // 
            this.csvButton.Location = new System.Drawing.Point(13, 454);
            this.csvButton.Name = "csvButton";
            this.csvButton.Size = new System.Drawing.Size(75, 23);
            this.csvButton.TabIndex = 12;
            this.csvButton.Text = "CSV";
            this.csvButton.UseVisualStyleBackColor = true;
            this.csvButton.Click += new System.EventHandler(this.csvButton_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1120, 603);
            this.Controls.Add(this.csvButton);
            this.Controls.Add(this.checkBox);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.startSimulationButton);
            this.Controls.Add(this.finishY);
            this.Controls.Add(this.finishX);
            this.Controls.Add(this.startY);
            this.Controls.Add(this.startX);
            this.Controls.Add(this.setFinishButton);
            this.Controls.Add(this.setStartButton);
            this.Controls.Add(this.saveButton);
            this.Controls.Add(this.loadButton);
            this.Controls.Add(this.pictureBox);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox;
        private System.Windows.Forms.Button loadButton;
        private System.Windows.Forms.Button saveButton;
        private System.Windows.Forms.Button setStartButton;
        private System.Windows.Forms.Button setFinishButton;
        private System.Windows.Forms.TextBox startX;
        private System.Windows.Forms.TextBox startY;
        private System.Windows.Forms.TextBox finishX;
        private System.Windows.Forms.TextBox finishY;
        private System.Windows.Forms.Button startSimulationButton;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.CheckBox checkBox;
        private System.Windows.Forms.Button csvButton;
    }
}

