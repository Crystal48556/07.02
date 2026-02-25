using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        int[] Mas = new int[15];
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Random rand = new Random();
            for (int i = 0; i < 15; i++)
            {
                Mas[i] = rand.Next(-50, 50);
                textBox1.Text += "Mas[" + Convert.ToString(i) + "]=" + Convert.ToString(Mas[i]) + Environment.NewLine;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox2.Text = "";
            for (int i = 0; i < 15; i++)
            {
                if (Mas[i]<0) Mas[i] = 0;
                textBox2.Text += "Mas[" + Convert.ToString(i) + "]=" + Convert.ToString(Mas[i]) + Environment.NewLine;
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            int[] a12 = new int[30];
            Random rand = new Random();
            for (int i = 0; i < 30; i++)
            {
                a12[i] = rand.Next(-50, 50);
                textBox1.Text += "a12[" + Convert.ToString(i) + "]=" + Convert.ToString(a12[i]) + Environment.NewLine;
            }

            int sum = 0;
            for (int i = 0; i <30;  i++)
                if (a12[i] % 5 == 0) sum += a12[i];
            textBox2.Text = "Сумма кратных 5: " + sum.ToString();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            int[] a13 = new int[30];
            Random rand = new Random();
            for (int i = 0; i < 30; i++)
            {
                a13[i] = rand.Next(-50, 50);
                textBox1.Text += "a13[" + Convert.ToString(i) + "]=" + Convert.ToString(a13[i]) + Environment.NewLine;
            }

            int sum = 0;
            for (int i = 0; i < 30; i++)
                if (a13[i] % 2 !=0 && a13[i] < 0) sum += a13[i];
            textBox2.Text = "Сумма нечетных и отрицательных: " + sum.ToString();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            int[] a14 = new int[30];
            Random rand = new Random();
            for (int i = 0; i < 30; i++)
            {
                a14[i] = rand.Next(-50, 50);
                textBox1.Text += "a14[" + Convert.ToString(i) + "]=" + Convert.ToString(a14[i]) + Environment.NewLine;
            }

            int sum = 0;
            for (int i = 0; i < 30; i++)
                if (Math.Abs(a14[i]) < Math.Pow(i, 2)) sum += a14[i];
            textBox2.Text = "Сумма удовлетворяющих условию: " + sum.ToString();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            int[] a15 = new int[30];
            Random rand = new Random();
            for (int i = 0; i < 30; i++)
            {
                a15[i] = rand.Next(-50, 50);
                textBox1.Text += "a15[" + Convert.ToString(i) + "]=" + Convert.ToString(a15[i]) + Environment.NewLine;
            }

            int sum = 0;
            int count = 0;
            for (int i = 0; i < 30; i++)
                if (a15[i] % 5 == 0 && a15[i] % 7 != 0)
                {
                    sum += a15[i];
                    count++;
                }
            textBox2.Text = "Сумма: " + sum.ToString() + "\nКоличество:" + count.ToString();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            double[] a16 = new double[25];
            Random rand = new Random();
            for (int i = 0; i < 25; i++)
            {
                a16[i] = rand.Next(-50, 50);
                textBox1.Text += "a16[" + Convert.ToString(i) + "]=" + Convert.ToString(a16[i]) + Environment.NewLine;
            }

            int negCount = 0;
            int rangeCount = 0;
            for (int i = 0; i < 25; i++)
            {
                if (a16[i] < 0) negCount++;
                if (a16[i] >= 1 && a16[i] <= 2) rangeCount++;
            }
            textBox2.Text = "Отрицательных элементов: " + negCount.ToString() + "Отрезок [1,2]:" + rangeCount.ToString();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            int[] a17 = new int[23];
            Random rand = new Random();
            for (int i = 0; i < 23; i++)
            {
                a17[i] = rand.Next(-50, 50);
                textBox1.Text += "a17[" + Convert.ToString(i) + "]=" + Convert.ToString(a17[i]) + Environment.NewLine;
            }
            double sum = 0;
            int count = 0;
            for (int i = 0; i < 23; i++)
            {
                if (a17[i] > 3.5)
                {
                    sum += a17[i];
                    count++;
                } 
            }
            double avg = count >0 ? sum / count : 0;
            textBox2.Text = "Среднее арифметическое всех значений ci>3.5" + avg.ToString();
        }
    }
}
