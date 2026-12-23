namespace laba1_oop
{
    partial class ООП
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ООП));
            button1 = new Button();
            contextMenuStrip1 = new ContextMenuStrip(components);
            timer1 = new System.Windows.Forms.Timer(components);
            textBox2 = new TextBox();
            imageList1 = new ImageList(components);
            label1 = new Label();
            label2 = new Label();
            button2 = new Button();
            checkBox1 = new CheckBox();
            menuStrip2 = new MenuStrip();
            файлToolStripMenuItem = new ToolStripMenuItem();
            выходToolStripMenuItem = new ToolStripMenuItem();
            toolStripComboBox1 = new ToolStripMenuItem();
            оПрограммеToolStripMenuItem = new ToolStripMenuItem();
            помощьToolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem1 = new ToolStripMenuItem();
            comboBox1 = new ComboBox();
            listBox1 = new ListBox();
            progressBar1 = new ProgressBar();
            label3 = new Label();
            radioButton1 = new RadioButton();
            trackBar1 = new TrackBar();
            numericUpDown1 = new NumericUpDown();
            pictureBox2 = new PictureBox();
            monthCalendar1 = new MonthCalendar();
            radioButton2 = new RadioButton();
            checkBox2 = new CheckBox();
            checkBox3 = new CheckBox();
            button3 = new Button();
            menuStrip2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)trackBar1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // button1
            // 
            button1.BackColor = Color.Red;
            button1.Enabled = false;
            button1.ForeColor = SystemColors.ActiveCaptionText;
            button1.Location = new Point(477, 284);
            button1.Margin = new Padding(4);
            button1.Name = "button1";
            button1.Size = new Size(129, 36);
            button1.TabIndex = 0;
            button1.Text = "OK\r\n";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.ImageScalingSize = new Size(20, 20);
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(61, 4);
            // 
            // timer1
            // 
            timer1.Enabled = true;
            timer1.Interval = 1000;
            timer1.Tick += timer1_Tick;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(481, 91);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(125, 31);
            textBox2.TabIndex = 7;
            textBox2.TextChanged += textBox2_TextChanged;
            // 
            // imageList1
            // 
            imageList1.ColorDepth = ColorDepth.Depth32Bit;
            imageList1.ImageSize = new Size(16, 16);
            imageList1.TransparentColor = Color.Transparent;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(963, 64);
            label1.Name = "label1";
            label1.Size = new Size(92, 25);
            label1.TabIndex = 9;
            label1.Text = "счетчик";
            label1.Click += label1_Click_1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 403);
            label2.Name = "label2";
            label2.Size = new Size(121, 25);
            label2.TabIndex = 10;
            label2.Text = "секундомер";
            label2.Click += label2_Click;
            // 
            // button2
            // 
            button2.BackColor = SystemColors.ActiveCaption;
            button2.Location = new Point(651, 91);
            button2.Name = "button2";
            button2.Size = new Size(122, 29);
            button2.TabIndex = 11;
            button2.Text = "Очистить";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Location = new Point(651, 295);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(18, 17);
            checkBox1.TabIndex = 12;
            checkBox1.UseVisualStyleBackColor = true;
            checkBox1.CheckedChanged += checkBox1_CheckedChanged;
            // 
            // menuStrip2
            // 
            menuStrip2.ImageScalingSize = new Size(20, 20);
            menuStrip2.Items.AddRange(new ToolStripItem[] { файлToolStripMenuItem, toolStripComboBox1, помощьToolStripMenuItem });
            menuStrip2.Location = new Point(0, 0);
            menuStrip2.Name = "menuStrip2";
            menuStrip2.Size = new Size(1100, 28);
            menuStrip2.TabIndex = 14;
            menuStrip2.Text = "menuStrip2";
            menuStrip2.ItemClicked += menuStrip2_ItemClicked;
            // 
            // файлToolStripMenuItem
            // 
            файлToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { выходToolStripMenuItem });
            файлToolStripMenuItem.Name = "файлToolStripMenuItem";
            файлToolStripMenuItem.Size = new Size(58, 24);
            файлToolStripMenuItem.Text = "файл";
            // 
            // выходToolStripMenuItem
            // 
            выходToolStripMenuItem.Name = "выходToolStripMenuItem";
            выходToolStripMenuItem.Size = new Size(136, 26);
            выходToolStripMenuItem.Text = "Выход";
            выходToolStripMenuItem.Click += выходToolStripMenuItem_Click;
            // 
            // toolStripComboBox1
            // 
            toolStripComboBox1.DropDownItems.AddRange(new ToolStripItem[] { оПрограммеToolStripMenuItem });
            toolStripComboBox1.Name = "toolStripComboBox1";
            toolStripComboBox1.Size = new Size(79, 24);
            toolStripComboBox1.Text = "справка";
            // 
            // оПрограммеToolStripMenuItem
            // 
            оПрограммеToolStripMenuItem.Name = "оПрограммеToolStripMenuItem";
            оПрограммеToolStripMenuItem.Size = new Size(187, 26);
            оПрограммеToolStripMenuItem.Text = "О программе";
            оПрограммеToolStripMenuItem.Click += оПрограммеToolStripMenuItem_Click;
            // 
            // помощьToolStripMenuItem
            // 
            помощьToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { toolStripMenuItem1 });
            помощьToolStripMenuItem.Name = "помощьToolStripMenuItem";
            помощьToolStripMenuItem.Size = new Size(81, 24);
            помощьToolStripMenuItem.Text = "помощь";
            // 
            // toolStripMenuItem1
            // 
            toolStripMenuItem1.Name = "toolStripMenuItem1";
            toolStripMenuItem1.Size = new Size(167, 26);
            toolStripMenuItem1.Text = "Telegramm";
            toolStripMenuItem1.Click += toolStripMenuItem1_Click;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "Голубой", "Розовый", "Фиолетовый", "Мятный" });
            comboBox1.Location = new Point(12, 248);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(273, 33);
            comboBox1.TabIndex = 15;
            comboBox1.Text = "Выберите фоновый цвет";
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            comboBox1.MouseClick += comboBox1_MouseClick;
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.Items.AddRange(new object[] { "Антон", "Вася", "Иван", "Катя", "Ксюша" });
            listBox1.Location = new Point(481, 142);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(125, 79);
            listBox1.TabIndex = 16;
            listBox1.SelectedIndexChanged += listBox1_SelectedIndexChanged;
            // 
            // progressBar1
            // 
            progressBar1.ForeColor = Color.YellowGreen;
            progressBar1.Location = new Point(418, 387);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(328, 29);
            progressBar1.TabIndex = 17;
            progressBar1.Click += progressBar1_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(429, 343);
            label3.Name = "label3";
            label3.Size = new Size(317, 25);
            label3.TabIndex = 18;
            label3.Text = "Прогресс нажатий на кнопку ОК";
            label3.Click += label3_Click;
            // 
            // radioButton1
            // 
            radioButton1.AutoSize = true;
            radioButton1.Location = new Point(791, 248);
            radioButton1.Name = "radioButton1";
            radioButton1.Size = new Size(149, 29);
            radioButton1.TabIndex = 20;
            radioButton1.TabStop = true;
            radioButton1.Text = "radioButton1";
            radioButton1.UseVisualStyleBackColor = true;
            // 
            // trackBar1
            // 
            trackBar1.Location = new Point(910, 284);
            trackBar1.Maximum = 100;
            trackBar1.Name = "trackBar1";
            trackBar1.Size = new Size(130, 56);
            trackBar1.TabIndex = 21;
            trackBar1.Scroll += trackBar1_Scroll;
            // 
            // numericUpDown1
            // 
            numericUpDown1.Location = new Point(794, 109);
            numericUpDown1.Name = "numericUpDown1";
            numericUpDown1.Size = new Size(150, 31);
            numericUpDown1.TabIndex = 22;
            numericUpDown1.ValueChanged += ы;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.InitialImage = (Image)resources.GetObject("pictureBox2.InitialImage");
            pictureBox2.Location = new Point(234, 50);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(186, 160);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 23;
            pictureBox2.TabStop = false;
            pictureBox2.Click += pictureBox2_Click;
            // 
            // monthCalendar1
            // 
            monthCalendar1.Location = new Point(12, 50);
            monthCalendar1.Name = "monthCalendar1";
            monthCalendar1.TabIndex = 24;
            // 
            // radioButton2
            // 
            radioButton2.AutoSize = true;
            radioButton2.Location = new Point(798, 221);
            radioButton2.Name = "radioButton2";
            radioButton2.Size = new Size(150, 29);
            radioButton2.TabIndex = 25;
            radioButton2.TabStop = true;
            radioButton2.Text = "radioButton2";
            radioButton2.UseVisualStyleBackColor = true;
            // 
            // checkBox2
            // 
            checkBox2.AutoSize = true;
            checkBox2.Location = new Point(801, 373);
            checkBox2.Name = "checkBox2";
            checkBox2.Size = new Size(129, 29);
            checkBox2.TabIndex = 26;
            checkBox2.Text = "checkBox2";
            checkBox2.UseVisualStyleBackColor = true;
            // 
            // checkBox3
            // 
            checkBox3.AutoSize = true;
            checkBox3.Location = new Point(722, 290);
            checkBox3.Name = "checkBox3";
            checkBox3.Size = new Size(128, 29);
            checkBox3.TabIndex = 27;
            checkBox3.Text = "checkBox3";
            checkBox3.UseVisualStyleBackColor = true;
            checkBox3.CheckedChanged += checkBox3_CheckedChanged;
            // 
            // button3
            // 
            button3.Location = new Point(656, 232);
            button3.Name = "button3";
            button3.Size = new Size(94, 29);
            button3.TabIndex = 28;
            button3.Text = "button3";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            button3.MouseDown += button3_MouseDown;
            button3.MouseEnter += button3_MouseEnter;
            // 
            // ООП
            // 
            AutoScaleDimensions = new SizeF(11F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1100, 562);
            Controls.Add(button3);
            Controls.Add(checkBox3);
            Controls.Add(checkBox2);
            Controls.Add(radioButton2);
            Controls.Add(monthCalendar1);
            Controls.Add(pictureBox2);
            Controls.Add(numericUpDown1);
            Controls.Add(trackBar1);
            Controls.Add(radioButton1);
            Controls.Add(label3);
            Controls.Add(progressBar1);
            Controls.Add(listBox1);
            Controls.Add(comboBox1);
            Controls.Add(menuStrip2);
            Controls.Add(checkBox1);
            Controls.Add(button2);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(textBox2);
            Controls.Add(button1);
            Font = new Font("Segoe UI Black", 10.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            Margin = new Padding(4);
            Name = "ООП";
            Text = "ООП";
            Load += Form1_Load;
            Click += ООП_Click;
            MouseClick += ООП_MouseClick;
            MouseDown += ООП_MouseDown;
            menuStrip2.ResumeLayout(false);
            menuStrip2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)trackBar1).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.Timer timer1;
        private TextBox textBox2;
        private ImageList imageList1;
        private Label label1;
        private Label label2;
        private Button button2;
        private CheckBox checkBox1;
        private MenuStrip menuStrip2;
        private ToolStripMenuItem файлToolStripMenuItem;
        private ToolStripMenuItem выходToolStripMenuItem;
        private ToolStripMenuItem toolStripComboBox1;
        private ToolStripMenuItem оПрограммеToolStripMenuItem;
        private ToolStripMenuItem помощьToolStripMenuItem;
        private ToolStripMenuItem toolStripMenuItem1;
        private ComboBox comboBox1;
        private ListBox listBox1;
        private ProgressBar progressBar1;
        private Label label3;
        private RadioButton radioButton1;
        private TrackBar trackBar1;
        private NumericUpDown numericUpDown1;
        private PictureBox pictureBox2;
        private MonthCalendar monthCalendar1;
        private RadioButton radioButton2;
        private CheckBox checkBox2;
        private CheckBox checkBox3;
        private Button button3;
    }
}
