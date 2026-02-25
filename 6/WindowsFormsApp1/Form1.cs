using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            DoubleBuffered = true;
            BackColor = Color.FromArgb(70, 50, 40);
            Width = 600;
            Height = 800;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            DrawFire(g);
            DrawLog(g);
            DrawWaterReflection(g);
        }

        private GraphicsPath CreateFlamePath(int centerX, int topY)
        {
            GraphicsPath path = new GraphicsPath();

            path.AddBezier(centerX, topY,
                           centerX - 60, topY + 60,
                           centerX - 80, topY + 140,
                           centerX - 40, topY + 220);

            path.AddBezier(centerX - 40, topY + 220,
                           centerX - 20, topY + 260,
                           centerX + 20, topY + 260,
                           centerX + 40, topY + 220);

            path.AddBezier(centerX + 40, topY + 220,
                           centerX + 80, topY + 140,
                           centerX + 60, topY + 60,
                           centerX, topY);

            path.CloseFigure();
            return path;
        }

        private void DrawFire(Graphics g)
        {
            var flame = CreateFlamePath(300, 130);

            using (PathGradientBrush brush = new PathGradientBrush(flame))
            {
                brush.CenterColor = Color.Yellow;
                brush.SurroundColors = new Color[] { Color.OrangeRed };
                g.FillPath(brush, flame);
            }

            g.FillEllipse(Brushes.White, 255, 270, 40, 40);
            g.FillEllipse(Brushes.White, 305, 270, 40, 40);

            g.FillEllipse(Brushes.Black, 270, 285, 15, 15);
            g.FillEllipse(Brushes.Black, 320, 285, 15, 15);

            using (Pen pen = new Pen(Color.DarkOrange, 5))
                g.DrawArc(pen, 260, 310, 100, 60, 0, 180);

            using (SolidBrush hand = new SolidBrush(Color.Orange))
            {
                g.FillEllipse(hand, 230, 350, 45, 30);
                g.FillEllipse(hand, 325, 350, 45, 30);
            }
        }

        private void DrawLog(Graphics g)
        {
            using (SolidBrush brush = new SolidBrush(Color.SaddleBrown))
                g.FillRectangle(brush, 220, 380, 160, 45);

            using (Pen pen = new Pen(Color.Brown, 4))
            {
                g.DrawEllipse(pen, 200, 380, 40, 45);
                g.DrawEllipse(pen, 360, 380, 40, 45);
            }
        }

        private void DrawWaterReflection(Graphics g)
        {
            GraphicsState state = g.Save();

            g.TranslateTransform(0, Height);
            g.ScaleTransform(1, -1);

            var flame = CreateFlamePath(300, 130);

            using (PathGradientBrush brush = new PathGradientBrush(flame))
            {
                brush.CenterColor = Color.FromArgb(120, 120, 200, 255);
                brush.SurroundColors = new Color[] { Color.MediumPurple };
                g.FillPath(brush, flame);
            }

            g.FillEllipse(Brushes.White, 255, 270, 40, 40);
            g.FillEllipse(Brushes.White, 305, 270, 40, 40);

            g.FillEllipse(Brushes.Black, 265, 290, 15, 10);
            g.FillEllipse(Brushes.Black, 315, 290, 15, 10);

            using (Pen pen = new Pen(Color.MediumPurple, 5))
                g.DrawArc(pen, 260, 330, 100, 40, 180, 180);

            using (SolidBrush drop = new SolidBrush(Color.DeepPink))
            {
                g.FillEllipse(drop, 275, 420, 20, 30);
                g.FillEllipse(drop, 305, 420, 20, 30);
            }

            g.Restore(state);
        }
    }
}
