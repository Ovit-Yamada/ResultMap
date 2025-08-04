using System;
using System.Drawing;
using System.Windows.Forms;

namespace ProjectionMappingApp
{
    public partial class FormSizeAdjustMapping : Form
    {
        private const int ProjectorWidthPx = 1024;
        private const int ProjectorHeightPx = 768;
        private const double ProjectorWidthMm = 693.0;
        private const double ProjectorHeightMm = 520.0;

        private double pixelsPerMmX = ProjectorWidthPx / ProjectorWidthMm;
        private double pixelsPerMmY = ProjectorHeightPx / ProjectorHeightMm;

        public FormSizeAdjustMapping()
        {
            InitializeComponent();

        }

        private void btnDraw_Click(object sender, EventArgs e)
        {
            pictureBox.Invalidate();
        }

        private void pictureBox_Paint(object sender, PaintEventArgs e)
        {
            if (!double.TryParse(txtWidth.Text, out double widthCm)) return;
            if (!double.TryParse(txtHeight.Text, out double heightCm)) return;
            if (!double.TryParse(txtOffsetX.Text, out double offsetX)) offsetX = 0;
            if (!double.TryParse(txtOffsetY.Text, out double offsetY)) offsetY = 0;

            int widthPx = (int)(widthCm * 10 * pixelsPerMmX);
            int heightPx = (int)(heightCm * 10 * pixelsPerMmY);

            int offsetXPx;
            int offsetYPx;

            if (chkCentering.Checked)
            {
                int centerX = pictureBox.Width / 2;
                int centerY = pictureBox.Height / 2;
                offsetXPx = centerX - widthPx / 2;
                offsetYPx = centerY - heightPx / 2;

                offsetXPx += (int)(offsetX * pixelsPerMmX);
                offsetYPx += (int)(offsetY * pixelsPerMmY);
            }
            else
            {
                offsetXPx = (int)(offsetX * pixelsPerMmX);
                offsetYPx = (int)(offsetY * pixelsPerMmY);
            }

            Graphics g = e.Graphics;
            g.Clear(Color.Black);

            Rectangle rect = new Rectangle(offsetXPx, offsetYPx, widthPx, heightPx);
            g.FillRectangle(Brushes.Red, rect);

            if (chkMarkers.Checked)
                DrawMarkers(g, rect);
        }



        private void DrawMarkers(Graphics g, Rectangle rect)
        {
            Brush markerBrush = Brushes.White;
            int markerSize = 5;

            // 四隅のポイント
            Point[] corners = new Point[] {
                new Point(rect.Left, rect.Top),
                new Point(rect.Right, rect.Top),
                new Point(rect.Right, rect.Bottom),
                new Point(rect.Left, rect.Bottom)
             };

            foreach (Point pt in corners)
            {
                g.FillEllipse(markerBrush, pt.X - markerSize / 2, pt.Y - markerSize / 2, markerSize, markerSize);
            }

            // 必要に応じて枠線を描きたい場合は以下を追加（任意）
            // Pen borderPen = Pens.White;
            // g.DrawRectangle(borderPen, rect);
        }

        private void SizeAdjustMapping_Load(object sender, EventArgs e)
        {

        }
    }
}