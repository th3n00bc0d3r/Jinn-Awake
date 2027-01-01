using System.Drawing;
using System.Drawing.Drawing2D;

namespace JinnAwake
{
    /// <summary>
    /// Draws the icon: an open amber eye when awake, a closed eye when not. Drawn in code so it is sharp
    /// at any scaling. tools/make-icon.ps1 also compiles this file, with an old compiler: keep to C# 5.
    /// </summary>
    public static class EyeArt
    {
        private static readonly Color Amber = Color.FromArgb(255, 176, 0), Dark = Color.FromArgb(32, 28, 40);

        /// <summary>The icon by the clock. The closed eye takes the colour of the other taskbar icons.</summary>
        public static Bitmap Tray(int size, bool awake, bool lightTaskbar)
        {
            var bitmap = new Bitmap(size, size);
            using (Graphics g = Begin(bitmap, size / 16f))
            {
                if (awake) Open(g, lightTaskbar);
                else Closed(g, lightTaskbar ? Color.FromArgb(40, 40, 40) : Color.White);
            }
            return bitmap;
        }

        /// <summary>The icon of the exe: the open eye on a dark tile.</summary>
        public static Bitmap App(int size)
        {
            var bitmap = new Bitmap(size, size);
            using (Graphics g = Begin(bitmap, size / 16f))
            using (var tile = new GraphicsPath())
            using (var fill = new SolidBrush(Dark))
            {
                const float d = 7;
                tile.AddArc(0, 0, d, d, 180, 90);
                tile.AddArc(16 - d, 0, d, d, 270, 90);
                tile.AddArc(16 - d, 16 - d, d, d, 0, 90);
                tile.AddArc(0, 16 - d, d, d, 90, 90);
                tile.CloseFigure();
                g.FillPath(fill, tile);
                g.TranslateTransform(8, 8);
                g.ScaleTransform(0.78f, 0.78f);
                g.TranslateTransform(-8, -8);
                Open(g, false);
            }
            return bitmap;
        }

        // Everything is drawn on a 16 x 16 grid.
        private static Graphics Begin(Bitmap bitmap, float scale)
        {
            Graphics g = Graphics.FromImage(bitmap);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.ScaleTransform(scale, scale);
            return g;
        }

        private static void Open(Graphics g, bool outline)
        {
            using (var eye = new GraphicsPath())
            using (var amber = new SolidBrush(Amber))
            using (var dark = new SolidBrush(Dark))
            using (var edge = new Pen(Color.FromArgb(150, 90, 0), 0.8f))
            {
                edge.LineJoin = LineJoin.Round;
                eye.AddBezier(0.5f, 8, 4, 1.2f, 12, 1.2f, 15.5f, 8);
                eye.AddBezier(15.5f, 8, 12, 14.8f, 4, 14.8f, 0.5f, 8);
                eye.CloseFigure();
                g.FillPath(amber, eye);
                if (outline) g.DrawPath(edge, eye); // amber alone is faint on a light taskbar
                g.FillEllipse(dark, 5, 5, 6, 6);
                g.FillEllipse(Brushes.White, 8.2f, 5.8f, 1.9f, 1.9f);
            }
        }

        private static void Closed(Graphics g, Color color)
        {
            using (var pen = new Pen(color, 1.4f))
            {
                pen.StartCap = pen.EndCap = LineCap.Round;
                g.DrawBezier(pen, 1, 6.5f, 4, 11.2f, 12, 11.2f, 15, 6.5f);
                g.DrawLine(pen, 8, 10.2f, 8, 12.8f);
                g.DrawLine(pen, 4.4f, 9.4f, 3.2f, 11.7f);
                g.DrawLine(pen, 11.6f, 9.4f, 12.8f, 11.7f);
            }
        }
    }
}
