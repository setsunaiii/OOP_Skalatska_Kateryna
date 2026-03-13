using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lab6
{
    public partial class Form1 : Form
    {
        struct Line
        {
            public int A;
            public int B;
            public int C;
        }

        public Form1()
        {
            InitializeComponent();
        }

        bool CheckLines(Line l1, Line l2)
        {
            int d = l1.A * l2.B - l2.A * l1.B;
            return d != 0;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Random rand = new Random();

            Line l1;
            Line l2;

            l1.A = rand.Next(-10, 11);
            l1.B = rand.Next(-10, 11);
            l1.C = rand.Next(-10, 11);

            l2.A = rand.Next(-10, 11);
            l2.B = rand.Next(-10, 11);
            l2.C = rand.Next(-10, 11);

            label1.Text = $"Пряма 1: {l1.A}x + {l1.B}y + {l1.C} = 0\n" +
                          $"Пряма 2: {l2.A}x + {l2.B}y + {l2.C} = 0\n";

            if (CheckLines(l1, l2))
                label1.Text += "Прямі перетинаються";
            else
                label1.Text += "Прямі паралельні або співпадають";
        }
    }
}
