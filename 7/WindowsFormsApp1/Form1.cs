using System;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {   
        private Point PreviousPoint, point; Bitmap bmp; Pen blackPen; Graphics g;
        public Form1()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            blackPen = new Pen(Color.Black, 4);
        }
        private void button1_Click(object sender, EventArgs e)
        {   
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "Image files (*.BMP, *.JPG, *.GIF, *.TIF, *.PNG, *.ICO, *.EMF, *.WMF)| *.bmp; *.jpg; *.gif; *.tif; *.png; *.ico; *.emf; *.wmf";
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                Image image = Image.FromFile(dialog.FileName);
                int width = image.Width;
                int height = image.Height;
                pictureBox1.Width = width;
                pictureBox1.Height = height;
                bmp = new Bitmap(image, width, height);

                pictureBox1.Image = bmp;
                g = Graphics.FromImage(pictureBox1.Image);

            }
        }
        private void pictureBox1_MouseDown(object sender, MouseEventArgs e)
        {   
            PreviousPoint.X = e.X;
            PreviousPoint.Y = e.Y;
        }
        private void pictureBox1_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                point.X = e.X; 
                point.Y = e.Y;
                g.DrawLine(blackPen, PreviousPoint, point);
                PreviousPoint.X = point.X; PreviousPoint.Y = point.Y;
                pictureBox1.Invalidate();
            }
        }
        private void button2_Click(object sender, EventArgs e)
        {   
            SaveFileDialog savedialog = new SaveFileDialog();
            savedialog.Title = "Сохранить картинку как ..."; savedialog.OverwritePrompt = true; savedialog.CheckPathExists = true; savedialog.Filter =
                "Bitmap File(*.bmp)|*.bmp|" +
                "GIF File(*.gif)|*.gif|" +
                "JPEG File(*.jpg)|*.jpg|" +
                "TIF File(*.tif)|*.tif|" +
                "PNG File(*.png)|*.png"; savedialog.ShowHelp = true;
            if (savedialog.ShowDialog() == DialogResult.OK)
            {
                string fileName = savedialog.FileName;
                string strFilExtn =
                fileName.Remove(0, fileName.Length - 3);
                switch (strFilExtn)
                {
                    case "bmp": bmp.Save(fileName, System.Drawing.Imaging.ImageFormat.Bmp); break;
                    case "jpg": bmp.Save(fileName, System.Drawing.Imaging.ImageFormat.Jpeg); break;
                    case "gif": bmp.Save(fileName, System.Drawing.Imaging.ImageFormat.Gif); break;
                    case "tif": bmp.Save(fileName, System.Drawing.Imaging.ImageFormat.Tiff); break;
                    case "png": bmp.Save(fileName, System.Drawing.Imaging.ImageFormat.Png); break;
                    default: break;
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < bmp.Width; i++)
            {
                for (int j = 0; j < bmp.Height; j++)
                {
                    int R = bmp.GetPixel(i, j).R;
                    int G = bmp.GetPixel(i, j).G;
                    int B = bmp.GetPixel(i, j).B;
                    int Gray = (R + G + B) / 3;
                    Color p = Color.FromArgb(255, Gray, Gray, Gray);
                    bmp.SetPixel(i, j, p);
                }
            }
            pictureBox1.Refresh();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < bmp.Width; i++)
            {
                for (int j = 0; j < bmp.Height; j++)
                {
                    Color c = bmp.GetPixel(i, j);
                    int R = (checkedListBox1.SelectedIndex == 0) ? c.R : 0;
                    int G = (checkedListBox1.SelectedIndex == 1) ? c.G : 0;
                    int B = (checkedListBox1.SelectedIndex == 2) ? c.B : 0;
                    bmp.SetPixel(i, j, Color.FromArgb(c.A, R, G, B));
                }
            }
            pictureBox1.Refresh();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            int centerX = bmp.Width / 2;
            int centerY = bmp.Height / 2;
            int radius = (int)numericUpDown1.Value;
            for (int i = 0; i < bmp.Width; i++)
            {
                for (int j = 0; j < bmp.Height; j++)
                {
                    if (Math.Pow(i - centerX, 2) + Math.Pow(j - centerY, 2) > Math.Pow(radius, 2))
                        bmp.SetPixel(i, j, Color.Black);
                }
            }
            pictureBox1.Refresh();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Point p1 = new Point(bmp.Width / 2, 50);
            Point p2 = new Point(50, bmp.Height - 50);
            Point p3 = new Point(bmp.Width - 50, bmp.Height - 50);
            for (int i = 0; i < bmp.Width; i++)
            {
                for (int j = 0; j < bmp.Height; j++)
                {
                    if (!IsPointInTrinagle(new Point(i, j), p1, p2, p3))
                        bmp.SetPixel(i, j, Color.Blue);
                }
            }
            pictureBox1.Refresh();
        }

        bool IsPointInTrinagle(Point p, Point a, Point b, Point c)
        {
            float d1 = Sign(p, a, b);
            float d2 = Sign(p, b, c);
            float d3 = Sign(p, c, a);

            bool hasNeg = (d1 < 0) || (d2 < 0) || (d3 < 0);
            bool hasPos = (d1 > 0) || (d2 > 0) || (d3 > 0);
            return !(hasNeg && hasPos);
        }

        float Sign(Point p1, Point p2, Point p3)
        {
            return (p1.X - p3.X) * (p2.Y - p3.Y) - (p2.X - p3.X) * (p1.Y - p3.Y);
        }

        private void button7_Click(object sender, EventArgs e)
        {
            int cx = bmp.Width / 2;
            int cy = bmp.Height / 2;
            float halfHeight = bmp.Height / 4;
            float halfWidth = bmp.Width / 4;
            for (int i = 0; i < bmp.Width; i++)
            {
                for (int j = 0; j < bmp.Height; j++)
                {
                    int dx = Math.Abs(i - cx);
                    int dy = Math.Abs(j - cy);

                    if (dx / (double)halfWidth + dy / (double)halfHeight <= 1)
                        bmp.SetPixel(i, j, Color.Green);
                    else
                    {
                        Color c = bmp.GetPixel(i, j);
                        int gray = (c.R + c.G + c.B) / 3;
                        bmp.SetPixel(i, j, Color.FromArgb(gray, gray, gray));
                    }
                }
            }
            pictureBox1.Refresh();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < bmp.Height; i++)
            {
                if (i % 2 == 0)
                {
                    for (int j = 0; j < bmp.Width; j++)
                        bmp.SetPixel(j, i, Color.Black);
                }
            }
            pictureBox1.Refresh();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < bmp.Width; i++)
            {
                if (i % 2 != 0)
                {
                    for (int j = 0; j < bmp.Height; j++)
                        bmp.SetPixel(i, j, Color.Black);
                }
            }
            pictureBox1.Refresh();
        }
    }
}