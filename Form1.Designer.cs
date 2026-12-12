namespace Гороскоп
{
    partial class Grafic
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Grafic));
            this.richTextBox1 = new System.Windows.Forms.TabControl();
            this.ас = new System.Windows.Forms.TabPage();
            this.rtbInfo = new System.Windows.Forms.TextBox();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.rtbZodiac = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.datenow = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.btn_Calculate = new System.Windows.Forms.Button();
            this.ZodiacImage = new System.Windows.Forms.PictureBox();
            this.label4 = new System.Windows.Forms.Label();
            this.NumerologyImage = new System.Windows.Forms.PictureBox();
            this.label5 = new System.Windows.Forms.Label();
            this.ChineseZodiacImage = new System.Windows.Forms.PictureBox();
            this.label6 = new System.Windows.Forms.Label();
            this.ElementImage = new System.Windows.Forms.PictureBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.richTextBox1.SuspendLayout();
            this.ас.SuspendLayout();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ZodiacImage)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.NumerologyImage)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ChineseZodiacImage)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ElementImage)).BeginInit();
            this.SuspendLayout();
            // 
            // richTextBox1
            // 
            this.richTextBox1.Controls.Add(this.ас);
            this.richTextBox1.Controls.Add(this.tabPage2);
            this.richTextBox1.Location = new System.Drawing.Point(38, 227);
            this.richTextBox1.Margin = new System.Windows.Forms.Padding(6);
            this.richTextBox1.Multiline = true;
            this.richTextBox1.Name = "richTextBox1";
            this.richTextBox1.SelectedIndex = 0;
            this.richTextBox1.Size = new System.Drawing.Size(382, 285);
            this.richTextBox1.TabIndex = 0;
            // 
            // ас
            // 
            this.ас.BackColor = System.Drawing.Color.Moccasin;
            this.ас.Controls.Add(this.rtbInfo);
            this.ас.Font = new System.Drawing.Font("Comic Sans MS", 10F);
            this.ас.Location = new System.Drawing.Point(4, 35);
            this.ас.Margin = new System.Windows.Forms.Padding(6);
            this.ас.Name = "ас";
            this.ас.Padding = new System.Windows.Forms.Padding(6);
            this.ас.Size = new System.Drawing.Size(374, 246);
            this.ас.TabIndex = 0;
            this.ас.Text = "Общая информация";
            // 
            // rtbInfo
            // 
            this.rtbInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtbInfo.Font = new System.Drawing.Font("Comic Sans MS", 14F);
            this.rtbInfo.Location = new System.Drawing.Point(6, 6);
            this.rtbInfo.Multiline = true;
            this.rtbInfo.Name = "rtbInfo";
            this.rtbInfo.ReadOnly = true;
            this.rtbInfo.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.rtbInfo.Size = new System.Drawing.Size(362, 234);
            this.rtbInfo.TabIndex = 0;
            // 
            // tabPage2
            // 
            this.tabPage2.BackColor = System.Drawing.Color.Moccasin;
            this.tabPage2.Controls.Add(this.rtbZodiac);
            this.tabPage2.Location = new System.Drawing.Point(4, 35);
            this.tabPage2.Margin = new System.Windows.Forms.Padding(6);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(6);
            this.tabPage2.Size = new System.Drawing.Size(374, 246);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Знак зодиака";
            // 
            // rtbZodiac
            // 
            this.rtbZodiac.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtbZodiac.Font = new System.Drawing.Font("Comic Sans MS", 14F);
            this.rtbZodiac.Location = new System.Drawing.Point(6, 6);
            this.rtbZodiac.Multiline = true;
            this.rtbZodiac.Name = "rtbZodiac";
            this.rtbZodiac.ReadOnly = true;
            this.rtbZodiac.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.rtbZodiac.Size = new System.Drawing.Size(362, 234);
            this.rtbZodiac.TabIndex = 9;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Impact", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.ForeColor = System.Drawing.Color.Moccasin;
            this.label1.Location = new System.Drawing.Point(15, 12);
            this.label1.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(224, 26);
            this.label1.TabIndex = 1;
            this.label1.Text = "Текущая дата:";
            this.label1.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            // 
            // datenow
            // 
            this.datenow.Location = new System.Drawing.Point(19, 48);
            this.datenow.Margin = new System.Windows.Forms.Padding(6);
            this.datenow.Name = "datenow";
            this.datenow.ReadOnly = true;
            this.datenow.Size = new System.Drawing.Size(224, 34);
            this.datenow.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Impact", 14.25F);
            this.label2.ForeColor = System.Drawing.Color.Moccasin;
            this.label2.Location = new System.Drawing.Point(622, 12);
            this.label2.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(231, 23);
            this.label2.TabIndex = 3;
            this.label2.Text = "Выберите дату рождения:";
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Location = new System.Drawing.Point(610, 45);
            this.dateTimePicker1.Margin = new System.Windows.Forms.Padding(6);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(257, 34);
            this.dateTimePicker1.TabIndex = 4;
            // 
            // btn_Calculate
            // 
            this.btn_Calculate.BackColor = System.Drawing.Color.SkyBlue;
            this.btn_Calculate.Font = new System.Drawing.Font("Impact", 20F);
            this.btn_Calculate.Location = new System.Drawing.Point(346, 520);
            this.btn_Calculate.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_Calculate.Name = "btn_Calculate";
            this.btn_Calculate.Size = new System.Drawing.Size(151, 50);
            this.btn_Calculate.TabIndex = 6;
            this.btn_Calculate.Text = "Анализ";
            this.btn_Calculate.UseVisualStyleBackColor = false;
            this.btn_Calculate.Click += new System.EventHandler(this.btn_Calculate_Click);
            // 
            // ZodiacImage
            // 
            this.ZodiacImage.BackColor = System.Drawing.Color.White;
            this.ZodiacImage.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.ZodiacImage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.ZodiacImage.Location = new System.Drawing.Point(542, 209);
            this.ZodiacImage.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.ZodiacImage.Name = "ZodiacImage";
            this.ZodiacImage.Size = new System.Drawing.Size(120, 120);
            this.ZodiacImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.ZodiacImage.TabIndex = 7;
            this.ZodiacImage.TabStop = false;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Impact", 14.25F);
            this.label4.ForeColor = System.Drawing.Color.Moccasin;
            this.label4.Location = new System.Drawing.Point(538, 331);
            this.label4.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(126, 23);
            this.label4.TabIndex = 8;
            this.label4.Text = "Знак зодиака";
            // 
            // NumerologyImage
            // 
            this.NumerologyImage.BackColor = System.Drawing.Color.White;
            this.NumerologyImage.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.NumerologyImage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.NumerologyImage.Location = new System.Drawing.Point(733, 209);
            this.NumerologyImage.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.NumerologyImage.Name = "NumerologyImage";
            this.NumerologyImage.Size = new System.Drawing.Size(120, 120);
            this.NumerologyImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.NumerologyImage.TabIndex = 9;
            this.NumerologyImage.TabStop = false;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Font = new System.Drawing.Font("Impact", 14.25F);
            this.label5.ForeColor = System.Drawing.Color.Moccasin;
            this.label5.Location = new System.Drawing.Point(694, 331);
            this.label5.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(185, 23);
            this.label5.TabIndex = 10;
            this.label5.Text = "Персональное число";
            // 
            // ChineseZodiacImage
            // 
            this.ChineseZodiacImage.BackColor = System.Drawing.Color.White;
            this.ChineseZodiacImage.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.ChineseZodiacImage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.ChineseZodiacImage.Location = new System.Drawing.Point(544, 388);
            this.ChineseZodiacImage.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.ChineseZodiacImage.Name = "ChineseZodiacImage";
            this.ChineseZodiacImage.Size = new System.Drawing.Size(120, 120);
            this.ChineseZodiacImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.ChineseZodiacImage.TabIndex = 11;
            this.ChineseZodiacImage.TabStop = false;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.Font = new System.Drawing.Font("Impact", 14.25F);
            this.label6.ForeColor = System.Drawing.Color.Moccasin;
            this.label6.Location = new System.Drawing.Point(506, 504);
            this.label6.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(184, 23);
            this.label6.TabIndex = 12;
            this.label6.Text = "Восточное животное";
            // 
            // ElementImage
            // 
            this.ElementImage.BackColor = System.Drawing.Color.White;
            this.ElementImage.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.ElementImage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.ElementImage.Location = new System.Drawing.Point(733, 382);
            this.ElementImage.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.ElementImage.Name = "ElementImage";
            this.ElementImage.Size = new System.Drawing.Size(120, 120);
            this.ElementImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.ElementImage.TabIndex = 13;
            this.ElementImage.TabStop = false;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.Color.Transparent;
            this.label7.Font = new System.Drawing.Font("Impact", 14.25F);
            this.label7.ForeColor = System.Drawing.Color.Moccasin;
            this.label7.Location = new System.Drawing.Point(1146, 416);
            this.label7.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(68, 23);
            this.label7.TabIndex = 14;
            this.label7.Text = "Стихия";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Impact", 14.25F);
            this.label3.ForeColor = System.Drawing.Color.Moccasin;
            this.label3.Location = new System.Drawing.Point(761, 504);
            this.label3.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(68, 23);
            this.label3.TabIndex = 15;
            this.label3.Text = "Стихия";
            // 
            // Grafic
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 26F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.ClientSize = new System.Drawing.Size(894, 598);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.ElementImage);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.ChineseZodiacImage);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.NumerologyImage);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.ZodiacImage);
            this.Controls.Add(this.btn_Calculate);
            this.Controls.Add(this.dateTimePicker1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.datenow);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.richTextBox1);
            this.Font = new System.Drawing.Font("Comic Sans MS", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(6);
            this.MaximumSize = new System.Drawing.Size(910, 637);
            this.MinimumSize = new System.Drawing.Size(910, 637);
            this.Name = "Grafic";
            this.Text = "Гороскоп";
            this.Load += new System.EventHandler(this.Grafic_Load);
            this.richTextBox1.ResumeLayout(false);
            this.ас.ResumeLayout(false);
            this.ас.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ZodiacImage)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.NumerologyImage)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ChineseZodiacImage)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ElementImage)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TabControl richTextBox1;
        private System.Windows.Forms.TabPage ас;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox datenow;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.PictureBox ZodiacImage;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btn_Calculate;
        private System.Windows.Forms.TextBox rtbInfo;
        private System.Windows.Forms.TextBox rtbZodiac;
        private System.Windows.Forms.PictureBox NumerologyImage;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.PictureBox ChineseZodiacImage;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.PictureBox ElementImage;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label3;
    }
}

