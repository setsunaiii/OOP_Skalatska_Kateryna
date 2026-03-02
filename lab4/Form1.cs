using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lab4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            double[] arr = textBox1.Text
        .Split(' ')
        .Select(double.Parse)
        .ToArray();

            double[] interval = textBox2.Text
                .Split(' ')
                .Select(double.Parse)
                .ToArray();

            double a = interval[0];
            double b = interval[1];

            // Максимум
            double max = arr.Max();
            textBox3.Text = max.ToString();

            // Сума до останнього додатного
            int lastPositiveIndex = -1;

            for (int i = 0; i < arr.Length; i++)
                if (arr[i] > 0)
                    lastPositiveIndex = i;

            double sum = 0;

            if (lastPositiveIndex > 0)
                for (int i = 0; i < lastPositiveIndex; i++)
                    sum += arr[i];

            textBox4.Text = sum.ToString();

            // Стиснення
            double[] newArr = new double[arr.Length];
            int index = 0;

            for (int i = 0; i < arr.Length; i++)
            {
                if (!(Math.Abs(arr[i]) >= a && Math.Abs(arr[i]) <= b))
                {
                    newArr[index] = arr[i];
                    index++;
                }
            }

            textBox5.Text = string.Join(" ", newArr);
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            // Розбиваємо текст на рядки
            string[] rows = textBox6.Text
                .Split(new[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries);

            int m = rows.Length;
            int n = rows[0].Split(' ').Length;

            double[,] matrix = new double[m, n];

            // Заповнюємо матрицю
            for (int i = 0; i < m; i++)
            {
                string[] elements = rows[i].Split(' ');

                for (int j = 0; j < n; j++)
                {
                    matrix[i, j] = double.Parse(elements[j]);
                }
            }

            // Кутові елементи
            double topLeft = matrix[0, 0];
            double topRight = matrix[0, n - 1];
            double bottomRight = matrix[m - 1, n - 1];

            string result = "";

            // а)
            if (topLeft > topRight)
                result += "Верхній лівий більший за верхній правий\r\n";
            else if (topLeft < topRight)
                result += "Верхній правий більший за верхній лівий\r\n";
            else
                result += "Верхні кути рівні\n";

            // б)
            if (bottomRight < topLeft)
                result += "Нижній правий менший за верхній лівий\r\n";
            else if (bottomRight > topLeft)
                result += "Верхній лівий менший за нижній правий\r\n";
            else
                result += "Вони рівні\r\n";

            result += "\r\nМатриця:\r\n";

            // Вивід матриці
            for (int i = 0; i < m; i++)
            {
                for (int j = 0; j < n; j++)
                    result += matrix[i, j] + " ";

                result += "\r\n";
            }

            textBox7.Text = result;
        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }
    }

}

