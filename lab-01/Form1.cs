using System.Diagnostics.Eventing.Reader;

namespace laba1_oop
{

    public partial class ООП : Form

    {

        int hour = 0;
        int seconds = 0;
        int cnt = 0;
        public ООП()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            progressBar1.Value += 5;
            if (progressBar1.Value == 100)
            {
                progressBar1.Value = 0;
            }
            cnt += 1;
            label1.Text = cnt.ToString();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            seconds++;
            if (seconds == 60)
            {
                hour++;
                seconds = 0;
            }

            label2.Text = hour.ToString() + ":" + seconds.ToString();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox2.Text = "";
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked == false)
            {
                button1.Enabled = false;
                button1.BackColor = Color.Red;
            }
            else
            {
                button1.Enabled = true;
                button1.BackColor = Color.Green;
            }
        }

        private void выходToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void оПрограммеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Лабораторная работа 1. GUI", "Информация", MessageBoxButtons.OK);
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("@mcant0ha", "Мой Telegramm", MessageBoxButtons.OK);
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem.ToString() == "Голубой")
            {
                this.BackColor = Color.LightSkyBlue;
            }
            if (comboBox1.SelectedItem.ToString() == "Розовый")
            {
                this.BackColor = Color.Pink;
            }
            if (comboBox1.SelectedItem.ToString() == "Мятный")
            {
                this.BackColor = Color.LightSeaGreen;
            }
            if (comboBox1.SelectedItem.ToString() == "Фиолетовый")
            {
                this.BackColor = Color.Violet;
            }
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem.ToString() == "Антон")
            {
                textBox2.Text = "Антон";
            }
            if (listBox1.SelectedItem.ToString() == "Вася")
            {
                textBox2.Text = "Вася";
            }
            if (listBox1.SelectedItem.ToString() == "Иван")
            {
                textBox2.Text = "Иван";
            }
            if (listBox1.SelectedItem.ToString() == "Катя")
            {
                textBox2.Text = "Катя";
            }
            if (listBox1.SelectedItem.ToString() == "Ксюша")
            {
                textBox2.Text = "Ксюша";
            }
        }

        private void progressBar1_Click(object sender, EventArgs e)
        {

        }

        private void timer2_Tick(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void ООП_Click(object sender, EventArgs e)
        {



        }

        private void ООП_MouseClick(object sender, MouseEventArgs e)
        {
            Button b1 = new Button();
            b1.Text = "Кликни на меня";
            b1.Location = e.Location;
            b1.AutoSize = true;


            this.Controls.Add(b1);

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void trackBar1_Scroll(object sender, EventArgs e)
        {
            pictureBox2.Location = new Point(234, trackBar1.Value);
        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            if (numericUpDown1.Value == cnt)
            {
                MessageBox.Show("УРА, ТЫ НАШЕЛ ПАСХАЛКУ", "Пасхалка");
            }

        }

        private void ООП_MouseDown(object sender, MouseEventArgs e)
        {

        }

        private void ы(object sender, EventArgs e)
        {

        }

        private void menuStrip2_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_MouseClick(object sender, MouseEventArgs e)
        {

        }

        private void button3_MouseDown(object sender, MouseEventArgs e)
        {

        }

        private void button3_MouseEnter(object sender, EventArgs e)
        {
            checkBox3.Checked = true;
            

        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {

        }
    }
}

