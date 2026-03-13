using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lab3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string[] parts = textBox1.Text.Split(new char[] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries);
            double[] numbers = Array.ConvertAll(parts, s => double.Parse(s));

            Bubble b = new Bubble(numbers);
            b.Sort();
            b.ForEach();

            textBox2.Text = b.GetResult();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string[] parts = textBox1.Text.Split(new char[] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries);
            double[] numbers = Array.ConvertAll(parts, s => double.Parse(s));

            Choice c = new Choice(numbers);
            c.Sort();
            c.ForEach();

            textBox3.Text = c.GetResult();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
