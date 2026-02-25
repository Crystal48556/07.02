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
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            dataGridView1.RowCount = 15;           
            dataGridView1.ColumnCount = 15;       
            int[,] a = new int[15, 15];           
            int i, j;
            Random rand = new Random();
            for (i = 0; i < 15; i++)
                for (j = 0; j < 15; j++)
                    a[i, j] = rand.Next(-100, 100);
            for (i = 0; i < 15; i++)
                for (j = 0; j < 15; j++)
                    dataGridView1.Rows[i].Cells[j].Value = Convert.ToString(a[i, j]);
            int m = int.MinValue;
            for (i = 0; i < 15; i++)
                if (a[i, 14 - i] > m) m = a[i, 14 - i];
            textBox1.Text = Convert.ToString(m);

        }


        private void button2_Click(object sender, EventArgs e)
        {
            int[,] q11 = new int[15, 15];
            dataGridView1.RowCount = 15;
            dataGridView1.ColumnCount = 15;
            Random rand = new Random();
            for (int i = 0; i < 15; i++)
                for (int j = 0; j < 15; j++)
                    q11[i, j] = rand.Next(-100, 100);
            for (int i = 0; i < 15; i++)
                for (int j = 0; j < 15; j++)
                    dataGridView1.Rows[i].Cells[j].Value = Convert.ToString(q11[i, j]);
            bool found = false;
            textBox1.Clear();

            for (int i = 0; i < 15; i++)
            {
                if (q11[i, 0] == 1)
                {
                    found = true;
                    double sum = 0;
                    for (int j = 0; j < 15; j++) sum += q11[i, j];
                    double avg = sum / 15;
                    textBox1.Text += $"Строка {i}: Ср. арифм. = {avg:F2}" + Environment.NewLine;
                }
            }
            if (!found) textBox1.Text = "строки нет";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int rows = 7, cols = 7;
            int[,] q12 = new int[rows, cols];
            dataGridView1.RowCount = rows;
            dataGridView1.ColumnCount = cols;
            Random rand = new Random();
            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                    q12[i, j] = rand.Next(-100, 100);
            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                    dataGridView1.Rows[i].Cells[j].Value = Convert.ToString(q12[i, j]);

            textBox1.Clear();
            textBox1.Text = "Мин. по столбцам: ";
            for (int j = 0; j < cols; j++)
            {
                int min = q12[0, j];
                for (int i = 0;i < rows; i++)
                    if (q12[i, j] < min) min = q12[i, j];
                textBox1.Text += min + " ";
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            int rows = 15, cols = 15;
            int[,] q13 = new int[rows, cols];
            dataGridView1.RowCount = rows;
            dataGridView1.ColumnCount = cols;
            Random rand = new Random();
            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                    q13[i, j] = rand.Next(-100, 100);
            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                    dataGridView1.Rows[i].Cells[j].Value = Convert.ToString(q13[i, j]);
            textBox1.Clear();
            int maxDiag = q13[0, 0];
            int rowIndex = 0;

            for (int i = 0; i < 15; i++)
            {
                if (q13[i,i] > maxDiag)
                {
                    maxDiag = q13[i, i];
                    rowIndex = i;
                }
            }
            textBox1.Text = $"Строка {rowIndex} (MAX на диагонали {maxDiag}): ";
            for (int j = 0; j < 15; j++)
                textBox1.Text += q13[rowIndex, j] + " ";
        }

        private void button5_Click(object sender, EventArgs e)
        {
            int size = 16;
            int[,] q14 = new int[size, size];
            dataGridView1.RowCount = size;
            dataGridView1.ColumnCount = size;
            Random rand = new Random();
            for (int i = 0; i < size; i++)
                for (int j = 0; j < size; j++)
                    q14[i, j] = rand.Next(-100, 100);
            textBox1.Clear();

            for (int i = 0; i < size; i++)
            {
                int maxRow = q14[i, 0];
                for (int j = 1; j < size; j++)
                    if (q14[i, j] > maxRow) maxRow = q14[i, j];
                q14[i, i] = maxRow;
            }
            for (int i = 0; i < size; i++)
                for (int j = 0; j < size; j++)
                    dataGridView1.Rows[i].Cells[j].Value = Convert.ToString(q14[i, j]);
        }

        private void button6_Click(object sender, EventArgs e)
        {
            int size = 12;
            int[,] q15 = new int[size, size];
            dataGridView1.RowCount = size;
            dataGridView1.ColumnCount = size;
            Random rand = new Random();
            for (int i = 0; i < size; i++)
                for (int j = 0; j < size; j++)
                    q15[i, j] = rand.Next(-100, 100);
            for (int i = 0; i < size; i++)
                for (int j = 0; j < size; j++)
                    dataGridView1.Rows[i].Cells[j].Value = Convert.ToString(q15[i, j]);
            textBox1.Clear();

            for (int j = 0; j < size; j++)
            {
                int columnSum = 0;
                for (int i = 0; i < size; i++)
                    columnSum += q15[i, j];
                textBox1.Text = $"Столбец {j}: Сумма = {columnSum}" + Environment.NewLine;
            }
        }
    }
}
