using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lab5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string s = textBox1.Text;

            int number;

            if (int.TryParse(s, out number))
            {
                label2.Text = "Це правильний запис цілого числа";
            }
            else
            {
                label2.Text = "Це неправильний запис";
            }
        }
    }
}
