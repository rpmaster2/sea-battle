using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Text;

namespace SeaBattle
{
    /// <summary>
    /// Small drawing toolkit shared by the custom-painted controls.
    /// Keeps the visual language consistent and avoids per-frame resource leaks.
    /// </summary>
    public static class Ux
    {
        public static readonly Color BgTop = Color.FromArgb(7, 18, 30);
        public static readonly Color BgBottom = Color.FromArgb(10, 32, 48);
        public static readonly Color PanelTop = Color.FromArgb(14, 35, 53);
        public static readonly Color PanelBottom = Color.FromArgb(9, 25, 41);
        public static readonly Color PanelSolid = Color.FromArgb(11, 30, 46);
        public static readonly Color PanelBorder = Color.FromArgb(25, 58, 84);
        public static readonly Color PanelBorderSoft = Color.FromArgb(18, 43, 64);
        public static readonly Color WaterDeep = Color.FromArgb(6, 23, 36);
        public static readonly Color Water = Color.FromArgb(12, 39, 58);
        public static readonly Color WaterLight = Color.FromArgb(16, 48, 71);
        public static readonly Color Ink = Color.FromArgb(231, 245, 252);
        public static readonly Color TextSoft = Color.FromArgb(171, 199, 216);
        public static readonly Color TextDim = Color.FromArgb(111, 143, 165);
        public static readonly Color TextFaint = Color.FromArgb(73, 102, 124);
        public static readonly Color Accent = Color.FromArgb(62, 224, 207);
        public static readonly Color AccentSoft = Color.FromArgb(130, 246, 235);
        public static readonly Color AccentDeep = Color.FromArgb(34, 166, 181);
        public static readonly Color Coral = Color.FromArgb(255, 113, 113);
        public static readonly Color CoralSoft = Color.FromArgb(255, 170, 170);
        public static readonly Color CoralDeep = Color.FromArgb(197, 74, 86);
        public static readonly Color Amber = Color.FromArgb(243, 195, 107);
        public static readonly Color ShipTop = Color.FromArgb(116, 230, 219);
        public static readonly Color ShipBottom = Color.FromArgb(47, 166, 181);
        public static readonly Color SunkTop = Color.FromArgb(105, 57, 68);
        public static readonly Color SunkBottom = Color.FromArgb(48, 27, 35);

        private static readonly Dictionary<string, Font> FontCache = new Dictionary<string, Font>();
        private static bool initialized;
        private static string bodyFamily = "Tahoma";
        private static string displayFamily = "Tahoma";

        public static StringFormat FmtTypographic;
        public static StringFormat FmtCenter;
        public static StringFormat FmtWrap;

        public static void Init()
        {
            if (initialized)
                return;
            initialized = true;

            bodyFamily = PickFamily(new string[] { "Segoe UI", "Tahoma", "Microsoft Sans Serif" });
            displayFamily = PickFamily(new string[] { "Segoe UI", "Trebuchet MS", "Tahoma", "Microsoft Sans Serif" });

            FmtTypographic = new StringFormat(StringFormat.GenericTypographic);
            FmtTypographic.FormatFlags |= StringFormatFlags.NoWrap;
            FmtTypographic.FormatFlags |= StringFormatFlags.MeasureTrailingSpaces;

            FmtCenter = new StringFormat();
            FmtCenter.Alignment = StringAlignment.Center;
            FmtCenter.LineAlignment = StringAlignment.Center;
            FmtCenter.FormatFlags |= StringFormatFlags.NoWrap;

            FmtWrap = new StringFormat();
            FmtWrap.Alignment = StringAlignment.Near;
            FmtWrap.LineAlignment = StringAlignment.Near;
            FmtWrap.FormatFlags = StringFormatFlags.LineLimit;
            FmtWrap.Trimming = StringTrimming.Word;
        }

        private static string PickFamily(string[] candidates)
        {
            try
            {
                using (InstalledFontCollection fonts = new InstalledFontCollection())
                {
                    FontFamily[] families = fonts.Families;
                    for (int c = 0; c < candidates.Length; c++)
                    {
                        for (int i = 0; i < families.Length; i++)
                        {
                            if (string.Equals(families[i].Name, candidates[c], StringComparison.OrdinalIgnoreCase))
                                return families[i].Name;
                        }
                    }
                }
            }
            catch
            {
            }
            return FontFamily.GenericSansSerif.Name;
        }

        public static Font Body(float size, FontStyle style)
        {
            return GetFont(size, style, false);
        }

        public static Font Display(float size, FontStyle style)
        {
            return GetFont(size, style, true);
        }

        private static Font GetFont(float size, FontStyle style, bool display)
        {
            string key = (display ? "d" : "b") + "|" + (int)style + "|" + ((int)(size * 100.0f)).ToString();
            Font font;
            if (FontCache.TryGetValue(key, out font))
                return font;
            string family = display ? displayFamily : bodyFamily;
            try
            {
                font = new Font(family, size, style, GraphicsUnit.Point);
            }
            catch
            {
                font = new Font(FontFamily.GenericSansSerif, size, style, GraphicsUnit.Point);
            }
            FontCache[key] = font;
            return font;
        }

        public static void Prepare(Graphics g)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
        }

        public static GraphicsPath RoundRect(RectangleF rect, float radius)
        {
            GraphicsPath path = new GraphicsPath();
            float d = radius * 2.0f;
            if (d > rect.Width)
                d = rect.Width;
            if (d > rect.Height)
                d = rect.Height;
            if (d <= 0.0f)
            {
                path.AddRectangle(rect);
                return path;
            }
            float r = d / 2.0f;
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        public static void FillRound(Graphics g, RectangleF rect, float radius, Color color)
        {
            using (GraphicsPath path = RoundRect(rect, radius))
            using (SolidBrush brush = new SolidBrush(color))
                g.FillPath(brush, path);
        }

        public static void FillRoundGradient(Graphics g, RectangleF rect, float radius, Color top, Color bottom)
        {
            if (rect.Width <= 0.0f || rect.Height <= 0.0f)
                return;
            using (GraphicsPath path = RoundRect(rect, radius))
            using (LinearGradientBrush brush = new LinearGradientBrush(rect, top, bottom, 90.0f))
                g.FillPath(brush, path);
        }

        public static void StrokeRound(Graphics g, RectangleF rect, float radius, Color color, float width)
        {
            using (GraphicsPath path = RoundRect(rect, radius))
            using (Pen pen = new Pen(color, width))
                g.DrawPath(pen, path);
        }

        public static void Shadow(Graphics g, RectangleF rect, float radius, int spread, int alpha)
        {
            for (int i = spread; i >= 1; i--)
            {
                RectangleF r = rect;
                r.Inflate(i, i);
                r.Y += i * 0.35f;
                int a = alpha / (i + 1);
                if (a < 2)
                    a = 2;
                FillRound(g, r, radius + i, Color.FromArgb(a, 0, 0, 0));
            }
        }

        public static void Glow(Graphics g, RectangleF rect, float radius, Color color, int spread, int alpha)
        {
            for (int i = spread; i >= 1; i--)
            {
                RectangleF r = rect;
                r.Inflate(i, i);
                int a = alpha / (i + 1);
                if (a < 1)
                    a = 1;
                StrokeRound(g, r, radius + i, Color.FromArgb(a, color), 1.2f);
            }
        }

        public static Color Alpha(Color color, int alpha)
        {
            if (alpha < 0) alpha = 0;
            if (alpha > 255) alpha = 255;
            return Color.FromArgb(alpha, color.R, color.G, color.B);
        }

        public static Color Blend(Color a, Color b, float amount)
        {
            if (amount < 0.0f) amount = 0.0f;
            if (amount > 1.0f) amount = 1.0f;
            return Color.FromArgb(
                (int)(a.R + (b.R - a.R) * amount),
                (int)(a.G + (b.G - a.G) * amount),
                (int)(a.B + (b.B - a.B) * amount));
        }

        public static Color Shade(Color color, int delta)
        {
            return Color.FromArgb(
                Math.Max(0, Math.Min(255, color.R + delta)),
                Math.Max(0, Math.Min(255, color.G + delta)),
                Math.Max(0, Math.Min(255, color.B + delta)));
        }

        public static float EaseOut(float t)
        {
            if (t <= 0.0f) return 0.0f;
            if (t >= 1.0f) return 1.0f;
            float inv = 1.0f - t;
            return 1.0f - inv * inv * inv;
        }

        public static float MeasureSpaced(Graphics g, string text, Font font, float spacing)
        {
            float width = 0.0f;
            for (int i = 0; i < text.Length; i++)
            {
                string ch = text.Substring(i, 1);
                SizeF s = g.MeasureString(ch, font, PointF.Empty, FmtTypographic);
                width += s.Width;
                if (ch == " ")
                    width += 1.35f;
                if (i < text.Length - 1)
                    width += spacing;
            }
            return width;
        }

        public static void DrawSpaced(Graphics g, string text, Font font, Color color, float x, float y, float spacing)
        {
            using (SolidBrush brush = new SolidBrush(color))
            {
                float cx = x;
                for (int i = 0; i < text.Length; i++)
                {
                    string ch = text.Substring(i, 1);
                    g.DrawString(ch, font, brush, cx, y, FmtTypographic);
                    SizeF s = g.MeasureString(ch, font, PointF.Empty, FmtTypographic);
                    cx += s.Width + spacing;
                    if (ch == " ")
                        cx += 1.35f;
                }
            }
        }

        public static void DrawSpacedCentered(Graphics g, string text, Font font, Color color, RectangleF rect, float spacing)
        {
            float w = MeasureSpaced(g, text, font, spacing);
            float x = rect.X + (rect.Width - w) / 2.0f;
            DrawSpaced(g, text, font, color, x, rect.Y, spacing);
        }

        /// <summary>
        /// Word-wrapped paragraph with a wider-than-usual word gap. GDI+ does
        /// not expose word spacing, so the line layout is done manually. This
        /// keeps small help text airy and readable.
        /// </summary>
        public static float DrawWrappedWithWordGap(Graphics g, string text, Font font, Color color,
            RectangleF rect, float extraWordGap)
        {
            if (text == null || text.Length == 0)
                return 0.0f;

            string[] words = text.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (words.Length == 0)
                return 0.0f;

            float spaceWidth = g.MeasureString(" ", font, PointF.Empty, FmtTypographic).Width + extraWordGap;
            float lineHeight = font.GetHeight(g) + 1.5f;
            List<string> lines = new List<string>();
            StringBuilder line = new StringBuilder();
            float lineWidth = 0.0f;

            for (int i = 0; i < words.Length; i++)
            {
                float wordWidth = g.MeasureString(words[i], font, PointF.Empty, FmtTypographic).Width;
                float needed = line.Length == 0 ? wordWidth : lineWidth + spaceWidth + wordWidth;
                if (line.Length > 0 && needed > rect.Width)
                {
                    lines.Add(line.ToString());
                    line.Length = 0;
                    line.Append(words[i]);
                    lineWidth = wordWidth;
                }
                else
                {
                    if (line.Length > 0)
                    {
                        line.Append(' ');
                        lineWidth += spaceWidth;
                    }
                    line.Append(words[i]);
                    lineWidth += wordWidth;
                }
            }
            if (line.Length > 0)
                lines.Add(line.ToString());

            using (SolidBrush brush = new SolidBrush(color))
            {
                float y = rect.Y;
                for (int i = 0; i < lines.Count; i++)
                {
                    string[] lineWords = lines[i].Split(' ');
                    float x = rect.X;
                    for (int w = 0; w < lineWords.Length; w++)
                    {
                        g.DrawString(lineWords[w], font, brush, x, y, FmtTypographic);
                        x += g.MeasureString(lineWords[w], font, PointF.Empty, FmtTypographic).Width;
                        if (w < lineWords.Length - 1)
                            x += spaceWidth;
                    }
                    y += lineHeight;
                }
            }
            return lines.Count * lineHeight;
        }

        public static void DrawSpacedRight(Graphics g, string text, Font font, Color color, RectangleF rect, float spacing)
        {
            float w = MeasureSpaced(g, text, font, spacing);
            float x = rect.Right - w;
            DrawSpaced(g, text, font, color, x, rect.Y, spacing);
        }

        public static void DrawBackdrop(Graphics g, Size size)
        {
            if (size.Width <= 0 || size.Height <= 0)
                return;

            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (LinearGradientBrush bg = new LinearGradientBrush(
                new Rectangle(0, 0, Math.Max(2, size.Width), Math.Max(2, size.Height)),
                BgTop, BgBottom, 90.0f))
            {
                g.FillRectangle(bg, 0, 0, size.Width, size.Height);
            }

            // Soft sonar glow behind the board area.
            using (GraphicsPath path = new GraphicsPath())
            {
                float w = size.Width * 1.15f;
                float h = size.Height * 0.95f;
                path.AddEllipse(size.Width * 0.5f - w / 2.0f, size.Height * 0.40f - h / 2.0f, w, h);
                using (PathGradientBrush glow = new PathGradientBrush(path))
                {
                    glow.CenterColor = Color.FromArgb(26, 30, 150, 166);
                    Color[] surround = new Color[] { Color.FromArgb(0, 30, 150, 166) };
                    glow.SurroundColors = surround;
                    g.FillPath(glow, path);
                }
            }

            // Faint technical dot grid.
            using (SolidBrush dot = new SolidBrush(Color.FromArgb(12, 113, 169, 192)))
            {
                int step = 34;
                for (int y = 18; y < size.Height; y += step)
                {
                    for (int x = 18; x < size.Width; x += step)
                        g.FillRectangle(dot, x, y, 1, 1);
                }
            }

            // Large, very quiet radar circles in the corners.
            using (Pen pen = new Pen(Color.FromArgb(13, 104, 190, 190), 1.0f))
            {
                g.DrawEllipse(pen, -size.Width * 0.28f, size.Height * 0.42f, size.Width * 0.72f, size.Width * 0.72f);
                g.DrawEllipse(pen, size.Width * 0.70f, -size.Height * 0.30f, size.Height * 0.85f, size.Height * 0.85f);
                g.DrawEllipse(pen, size.Width * 0.76f, -size.Height * 0.20f, size.Height * 0.62f, size.Height * 0.62f);
            }

            // Vignette.
            using (GraphicsPath path = new GraphicsPath())
            {
                RectangleF all = new RectangleF(0, 0, size.Width, size.Height);
                path.AddRectangle(all);
                using (PathGradientBrush vig = new PathGradientBrush(path))
                {
                    vig.CenterColor = Color.FromArgb(0, 0, 0, 0);
                    Color[] surround = new Color[] { Color.FromArgb(88, 0, 0, 0) };
                    vig.SurroundColors = surround;
                    vig.SetSigmaBellShape(0.72f);
                    g.FillRectangle(vig, 0, 0, size.Width, size.Height);
                }
            }
        }

        public static void DrawShipGlyph(Graphics g, RectangleF rect, int size, Color color)
        {
            if (size < 1) size = 1;
            float gap = 1.5f;
            float totalWidth = rect.Width;
            float seg = (totalWidth - gap * (size - 1)) / size;
            float h = rect.Height;
            using (SolidBrush brush = new SolidBrush(color))
            {
                for (int i = 0; i < size; i++)
                {
                    RectangleF r = new RectangleF(rect.X + i * (seg + gap), rect.Y, seg, h);
                    using (GraphicsPath p = RoundRect(r, Math.Min(2.0f, h / 2.0f)))
                        g.FillPath(brush, p);
                }
            }
        }

        public static string Percent(double value)
        {
            return ((int)Math.Round(value)).ToString() + "%";
        }

        public static string Duration(int seconds)
        {
            if (seconds < 0) seconds = 0;
            int m = seconds / 60;
            int s = seconds % 60;
            if (m > 0)
                return m.ToString() + ":" + (s < 10 ? "0" + s.ToString() : s.ToString());
            return s.ToString() + " сек";
        }
    }
}
