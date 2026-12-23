using System;
using System.Windows.Forms;

namespace laba_oop_3_2
{
    public partial class Form1 : Form
    {
        private Model1 model;
        

        public Form1()

        {
            InitializeComponent();
            numericUpDown1.ReadOnly = true;
            numericUpDown2.ReadOnly = true;
            numericUpDown3.ReadOnly = true;
            model = new Model1();
            model.observers += new System.EventHandler(this.UpdateFromModel);
            textBox1.Leave += (sender, e) => ApplyTextBoxValue(textBox1, model.SetValueA, model.GetA);
            textBox2.Leave += (sender, e) => ApplyTextBoxValue(textBox2, model.SetValueC, model.GetC);
            textBox3.Leave += (sender, e) => ApplyTextBoxValue(textBox3, model.SetValueB, model.GetB);
            UpdateFromModel(this, null);
            
        }
        private void UpdateFromModel(object sender, EventArgs e)
        {
            textBox1.Text = model.GetA().ToString();
            textBox2.Text = model.GetC().ToString();
            textBox3.Text = model.GetB().ToString();
            trackBar1.Value = model.GetB();
            trackBar2.Value = model.GetC();
            trackBar3.Value = model.GetA();
            numericUpDown1.Value = model.GetC();
            numericUpDown2.Value = model.GetB();
            numericUpDown3.Value = model.GetA();

        }
        private void ApplyTextBoxValue(TextBox textBox, Action<int> setValue, Func<int> getValue)
        {
            if (int.TryParse(textBox.Text, out int value))
            {
                setValue(value);
            }

            textBox.Text = getValue().ToString();
        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            model.SetValueC(Decimal.ToInt32(numericUpDown1.Value));

        }

       

        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show(model.GetA().ToString() + " " + model.GetB().ToString() + " " + model.GetC().ToString());
        }

        private void trackBar1_Scroll(object sender, EventArgs e)
        {
            model.SetValueB(trackBar1.Value);



        }

        private void progressBar1_Click(object sender, EventArgs e)
        {

        }

        private void numericUpDown3_ValueChanged(object sender, EventArgs e)
        {
            model.SetValueA(Decimal.ToInt32(numericUpDown3.Value));

        }

        private void numericUpDown2_ValueChanged(object sender, EventArgs e)
        {
            model.SetValueB(Decimal.ToInt32(numericUpDown2.Value));
        }

        private void trackBar3_Scroll(object sender, EventArgs e)
        {
            model.SetValueA(trackBar3.Value);
        }

        private void trackBar2_Scroll(object sender, EventArgs e)
        {
            model.SetValueC(trackBar2.Value);
        }

        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                ApplyTextBoxValue(textBox1, model.SetValueA, model.GetA);
                e.SuppressKeyPress = true;
            }
        }

        private void textBox2_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                ApplyTextBoxValue(textBox2, model.SetValueC, model.GetC);
                e.SuppressKeyPress = true;
            }
        }

        private void textBox3_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                ApplyTextBoxValue(textBox3, model.SetValueB, model.GetB);
                e.SuppressKeyPress = true;
            }
        }



    }
     
}