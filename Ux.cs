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
        public static Color BgTop = Color.FromArgb(7, 18, 30);
        public static Color BgBottom = Color.FromArgb(10, 32, 48);
        public static Color PanelTop = Color.FromArgb(14, 35, 53);
        public static Color PanelBottom = Color.FromArgb(9, 25, 41);
        public static Color PanelSolid = Color.FromArgb(11, 30, 46);
        public static Color PanelBorder = Color.FromArgb(25, 58, 84);
        public static Color PanelBorderSoft = Color.FromArgb(18, 43, 64);
        public static Color WaterDeep = Color.FromArgb(6, 23, 36);
        public static Color Water = Color.FromArgb(12, 39, 58);
        public static Color WaterLight = Color.FromArgb(16, 48, 71);
        public static Color Ink = Color.FromArgb(231, 245, 252);
        public static Color TextSoft = Color.FromArgb(171, 199, 216);
        public static Color TextDim = Color.FromArgb(111, 143, 165);
        public static Color TextFaint = Color.FromArgb(73, 102, 124);
        public static Color Accent = Color.FromArgb(62, 224, 207);
        public static Color AccentSoft = Color.FromArgb(130, 246, 235);
        public static Color AccentDeep = Color.FromArgb(34, 166, 181);
        public static Color Coral = Color.FromArgb(255, 113, 113);
        public static Color CoralSoft = Color.FromArgb(255, 170, 170);
        public static Color CoralDeep = Color.FromArgb(197, 74, 86);
        public static Color Amber = Color.FromArgb(243, 195, 107);
        public static Color ShipTop = Color.FromArgb(116, 230, 219);
        public static Color ShipBottom = Color.FromArgb(47, 166, 181);
        public static Color SunkTop = Color.FromArgb(105, 57, 68);
        public static Color SunkBottom = Color.FromArgb(48, 27, 35);

        public static Color ChipFill = Color.FromArgb(22, 48, 69);
        public static Color ChipBorder = Color.FromArgb(36, 73, 99);
        public static Color LogoFill = Color.FromArgb(14, 42, 61);
        public static Color Divider = Color.FromArgb(30, 71, 128, 155);
        public static Color GridBorder = Color.FromArgb(80, 56, 103, 134);
        public static Color CardTop = Color.FromArgb(16, 38, 58);
        public static Color CardBottom = Color.FromArgb(9, 24, 38);
        public static Color CardBorder = Color.FromArgb(46, 82, 111);
        public static Color ModalVeil = Color.FromArgb(4, 13, 22);
        public static Color DefeatTitle = Color.FromArgb(255, 222, 222);
        public static Color TinySunk = Color.FromArgb(90, 102, 66, 78);
        public static Color ChipShip = Color.FromArgb(177, 205, 218);
        public static Color MissRing = Color.FromArgb(25, 102, 154, 177);
        public static Color MissDot = Color.FromArgb(170, 104, 151, 174);
        public static Color RadarLine = Color.FromArgb(30, 94, 220, 214);
        public static Color RadarCross = Color.FromArgb(18, 94, 220, 214);
        public static Color RadarSweep = Color.FromArgb(10, 62, 224, 207);
        public static Color RadarRay = Color.FromArgb(70, 62, 224, 207);
        public static Color BackdropGlow = Color.FromArgb(26, 30, 150, 166);
        public static Color BackdropDot = Color.FromArgb(12, 113, 169, 192);
        public static Color BackdropArc = Color.FromArgb(13, 104, 190, 190);
        public static Color BackdropVignette = Color.FromArgb(88, 0, 0, 0);
        public static Color PrimaryTop = Color.FromArgb(78, 235, 220);
        public static Color PrimaryBottom = Color.FromArgb(31, 178, 192);
        public static Color PrimaryBorder = Color.FromArgb(160, 137, 250, 241);
        public static Color PrimaryText = Color.FromArgb(5, 35, 43);
        public static Color DangerTop = Color.FromArgb(255, 126, 126);
        public static Color DangerBottom = Color.FromArgb(203, 74, 88);
        public static Color DangerBorder = Color.FromArgb(190, 255, 174, 174);
        public static Color DangerText = Color.FromArgb(40, 8, 13);
        public static Color GhostTop = Color.FromArgb(18, 45, 66);
        public static Color GhostBottom = Color.FromArgb(13, 35, 52);
        public static Color GhostBorder = Color.FromArgb(50, 91, 121);
        public static Color GhostText = Color.FromArgb(171, 199, 216);
        public static Color GhostHoverTop = Color.FromArgb(25, 58, 82);
        public static Color GhostHoverBottom = Color.FromArgb(17, 44, 64);
        public static Color GhostHoverBorder = Color.FromArgb(79, 131, 163);
        public static Color GhostHoverText = Color.FromArgb(231, 245, 252);
        public static Color DisabledTop = Color.FromArgb(21, 43, 59);
        public static Color DisabledBottom = Color.FromArgb(16, 34, 47);
        public static Color DisabledBorder = Color.FromArgb(35, 63, 83);
        public static Color DisabledText = Color.FromArgb(80, 108, 128);
        public static Color ShipDetail = Color.FromArgb(11, 30, 46);
        public static bool IsLight;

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

            ApplyTheme(false);
        }

        public static void ApplyTheme(bool light)
        {
            IsLight = light;
            if (light)
            {
                BgTop = Color.FromArgb(244, 249, 252);
                BgBottom = Color.FromArgb(216, 233, 243);
                PanelTop = Color.FromArgb(255, 255, 255);
                PanelBottom = Color.FromArgb(243, 249, 253);
                PanelSolid = Color.FromArgb(255, 255, 255);
                PanelBorder = Color.FromArgb(199, 218, 230);
                PanelBorderSoft = Color.FromArgb(222, 235, 243);
                WaterDeep = Color.FromArgb(184, 214, 229);
                Water = Color.FromArgb(214, 235, 245);
                WaterLight = Color.FromArgb(232, 247, 252);
                Ink = Color.FromArgb(22, 56, 76);
                TextSoft = Color.FromArgb(68, 104, 126);
                TextDim = Color.FromArgb(105, 134, 152);
                TextFaint = Color.FromArgb(138, 160, 175);
                Accent = Color.FromArgb(10, 145, 142);
                AccentSoft = Color.FromArgb(36, 192, 185);
                AccentDeep = Color.FromArgb(7, 112, 112);
                Coral = Color.FromArgb(211, 72, 84);
                CoralSoft = Color.FromArgb(235, 124, 134);
                CoralDeep = Color.FromArgb(154, 45, 58);
                Amber = Color.FromArgb(174, 116, 20);
                ShipTop = Color.FromArgb(62, 160, 170);
                ShipBottom = Color.FromArgb(18, 100, 115);
                SunkTop = Color.FromArgb(140, 84, 94);
                SunkBottom = Color.FromArgb(70, 38, 46);

                ChipFill = Color.FromArgb(240, 247, 251);
                ChipBorder = Color.FromArgb(198, 218, 230);
                LogoFill = Color.FromArgb(255, 255, 255);
                Divider = Color.FromArgb(55, 110, 150, 170);
                GridBorder = Color.FromArgb(110, 120, 160, 180);
                CardTop = Color.FromArgb(255, 255, 255);
                CardBottom = Color.FromArgb(239, 247, 252);
                CardBorder = Color.FromArgb(200, 220, 232);
                ModalVeil = Color.FromArgb(35, 50, 65);
                DefeatTitle = Color.FromArgb(168, 48, 60);
                TinySunk = Color.FromArgb(140, 150, 90, 100);
                ChipShip = Color.FromArgb(84, 122, 143);
                MissRing = Color.FromArgb(35, 60, 120, 150);
                MissDot = Color.FromArgb(190, 66, 120, 145);
                RadarLine = Color.FromArgb(55, 22, 125, 130);
                RadarCross = Color.FromArgb(38, 22, 125, 130);
                RadarSweep = Color.FromArgb(28, 36, 192, 185);
                RadarRay = Color.FromArgb(105, 10, 145, 142);
                BackdropGlow = Color.FromArgb(18, 20, 145, 165);
                BackdropDot = Color.FromArgb(16, 80, 120, 140);
                BackdropArc = Color.FromArgb(18, 70, 130, 150);
                BackdropVignette = Color.FromArgb(26, 60, 90, 110);
                PrimaryTop = Color.FromArgb(32, 190, 182);
                PrimaryBottom = Color.FromArgb(8, 135, 138);
                PrimaryBorder = Color.FromArgb(130, 215, 210);
                PrimaryText = Color.FromArgb(255, 255, 255);
                DangerTop = Color.FromArgb(230, 105, 115);
                DangerBottom = Color.FromArgb(184, 55, 68);
                DangerBorder = Color.FromArgb(245, 170, 175);
                DangerText = Color.FromArgb(255, 255, 255);
                GhostTop = Color.FromArgb(255, 255, 255);
                GhostBottom = Color.FromArgb(235, 244, 249);
                GhostBorder = Color.FromArgb(188, 209, 222);
                GhostText = Color.FromArgb(58, 92, 112);
                GhostHoverTop = Color.FromArgb(242, 251, 252);
                GhostHoverBottom = Color.FromArgb(225, 240, 246);
                GhostHoverBorder = Color.FromArgb(108, 170, 180);
                GhostHoverText = Color.FromArgb(22, 56, 76);
                DisabledTop = Color.FromArgb(235, 242, 247);
                DisabledBottom = Color.FromArgb(225, 235, 242);
                DisabledBorder = Color.FromArgb(205, 220, 230);
                DisabledText = Color.FromArgb(150, 168, 180);
                ShipDetail = Color.FromArgb(12, 45, 55);
            }
            else
            {
                BgTop = Color.FromArgb(7, 18, 30);
                BgBottom = Color.FromArgb(10, 32, 48);
                PanelTop = Color.FromArgb(14, 35, 53);
                PanelBottom = Color.FromArgb(9, 25, 41);
                PanelSolid = Color.FromArgb(11, 30, 46);
                PanelBorder = Color.FromArgb(25, 58, 84);
                PanelBorderSoft = Color.FromArgb(18, 43, 64);
                WaterDeep = Color.FromArgb(6, 23, 36);
                Water = Color.FromArgb(12, 39, 58);
                WaterLight = Color.FromArgb(16, 48, 71);
                Ink = Color.FromArgb(231, 245, 252);
                TextSoft = Color.FromArgb(171, 199, 216);
                TextDim = Color.FromArgb(111, 143, 165);
                TextFaint = Color.FromArgb(73, 102, 124);
                Accent = Color.FromArgb(62, 224, 207);
                AccentSoft = Color.FromArgb(130, 246, 235);
                AccentDeep = Color.FromArgb(34, 166, 181);
                Coral = Color.FromArgb(255, 113, 113);
                CoralSoft = Color.FromArgb(255, 170, 170);
                CoralDeep = Color.FromArgb(197, 74, 86);
                Amber = Color.FromArgb(243, 195, 107);
                ShipTop = Color.FromArgb(116, 230, 219);
                ShipBottom = Color.FromArgb(47, 166, 181);
                SunkTop = Color.FromArgb(105, 57, 68);
                SunkBottom = Color.FromArgb(48, 27, 35);

                ChipFill = Color.FromArgb(22, 48, 69);
                ChipBorder = Color.FromArgb(36, 73, 99);
                LogoFill = Color.FromArgb(14, 42, 61);
                Divider = Color.FromArgb(30, 71, 128, 155);
                GridBorder = Color.FromArgb(80, 56, 103, 134);
                CardTop = Color.FromArgb(16, 38, 58);
                CardBottom = Color.FromArgb(9, 24, 38);
                CardBorder = Color.FromArgb(46, 82, 111);
                ModalVeil = Color.FromArgb(4, 13, 22);
                DefeatTitle = Color.FromArgb(255, 222, 222);
                TinySunk = Color.FromArgb(90, 102, 66, 78);
                ChipShip = Color.FromArgb(177, 205, 218);
                MissRing = Color.FromArgb(25, 102, 154, 177);
                MissDot = Color.FromArgb(170, 104, 151, 174);
                RadarLine = Color.FromArgb(30, 94, 220, 214);
                RadarCross = Color.FromArgb(18, 94, 220, 214);
                RadarSweep = Color.FromArgb(10, 62, 224, 207);
                RadarRay = Color.FromArgb(70, 62, 224, 207);
                BackdropGlow = Color.FromArgb(26, 30, 150, 166);
                BackdropDot = Color.FromArgb(12, 113, 169, 192);
                BackdropArc = Color.FromArgb(13, 104, 190, 190);
                BackdropVignette = Color.FromArgb(88, 0, 0, 0);
                PrimaryTop = Color.FromArgb(78, 235, 220);
                PrimaryBottom = Color.FromArgb(31, 178, 192);
                PrimaryBorder = Color.FromArgb(160, 137, 250, 241);
                PrimaryText = Color.FromArgb(5, 35, 43);
                DangerTop = Color.FromArgb(255, 126, 126);
                DangerBottom = Color.FromArgb(203, 74, 88);
                DangerBorder = Color.FromArgb(190, 255, 174, 174);
                DangerText = Color.FromArgb(40, 8, 13);
                GhostTop = Color.FromArgb(18, 45, 66);
                GhostBottom = Color.FromArgb(13, 35, 52);
                GhostBorder = Color.FromArgb(50, 91, 121);
                GhostText = Color.FromArgb(171, 199, 216);
                GhostHoverTop = Color.FromArgb(25, 58, 82);
                GhostHoverBottom = Color.FromArgb(17, 44, 64);
                GhostHoverBorder = Color.FromArgb(79, 131, 163);
                GhostHoverText = Color.FromArgb(231, 245, 252);
                DisabledTop = Color.FromArgb(21, 43, 59);
                DisabledBottom = Color.FromArgb(16, 34, 47);
                DisabledBorder = Color.FromArgb(35, 63, 83);
                DisabledText = Color.FromArgb(80, 108, 128);
                ShipDetail = Color.FromArgb(11, 30, 46);
            }
            ShipArt.ResetCache();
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
            if (IsLight)
                alpha = (alpha * 2) / 3;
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
                    glow.CenterColor = BackdropGlow;
                    Color[] surround = new Color[] { Color.FromArgb(0, BackdropGlow) };
                    glow.SurroundColors = surround;
                    g.FillPath(glow, path);
                }
            }

            // Faint technical dot grid.
            using (SolidBrush dot = new SolidBrush(BackdropDot))
            {
                int step = 34;
                for (int y = 18; y < size.Height; y += step)
                {
                    for (int x = 18; x < size.Width; x += step)
                        g.FillRectangle(dot, x, y, 1, 1);
                }
            }

            // Large, very quiet radar circles in the corners.
            using (Pen pen = new Pen(BackdropArc, 1.0f))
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
                    Color[] surround = new Color[] { BackdropVignette };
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
            return Loc.FormatDuration(seconds);
        }
    }
}
