using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lab3
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }
    }
}

// Абстрактний базовий клас Container 
// Містить масив та оголошує методи сортування і поелементної обробки
abstract class Container
{
    protected double[] arr;

    public Container(double[] a)
    {
        arr = a;
    }

    public abstract void Sort();
    public abstract void ForEach();
}

// Клас Bubble успадковує Container 
// Реалізує бульбашкове сортування та обчислення квадратного кореня
class Bubble : Container
{
    public Bubble(double[] a) : base(a) { }

    public override void Sort()
    {
        for (int i = 0; i < arr.Length; i++)
        {
            for (int j = 0; j < arr.Length - 1; j++)
            {
                if (arr[j] > arr[j + 1])
                {
                    double t = arr[j];
                    arr[j] = arr[j + 1];
                    arr[j + 1] = t;
                }
            }
        }
    }

    public override void ForEach()
    {
        for (int i = 0; i < arr.Length; i++)
        {
            arr[i] = Math.Sqrt(arr[i]);
        }
    }

    public string GetResult()
    {
        return string.Join(" ", arr);
    }
}

// Клас Choice успадковує Container 
// Реалізує сортування методом вибору та обчислення логарифма
class Choice : Container
{
    public Choice(double[] a) : base(a) { }

    public override void Sort()
    {
        for (int i = 0; i < arr.Length; i++)
        {
            int min = i;

            for (int j = i + 1; j < arr.Length; j++)
            {
                if (arr[j] < arr[min])
                {
                    min = j;
                }
            }

            double t = arr[i];
            arr[i] = arr[min];
            arr[min] = t;
        }
    }

    public override void ForEach()
    {
        for (int i = 0; i < arr.Length; i++)
        {
            arr[i] = Math.Log(arr[i]);
        }
    }

    public string GetResult()
    {
        return string.Join(" ", arr);
    }
}