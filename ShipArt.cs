using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace SeaBattle
{
    /// <summary>
    /// Top-down ship artwork. Sprites are rendered once and cached per size,
    /// orientation, damage state and facing direction.
    /// </summary>
    internal static class ShipArt
    {
        private const int Pitch = 32;
        private const int Beam = 26;
        private static readonly Dictionary<string, Bitmap> Cache = new Dictionary<string, Bitmap>();

        public static void ResetCache()
        {
            foreach (Bitmap bitmap in Cache.Values)
            {
                if (bitmap != null)
                    bitmap.Dispose();
            }
            Cache.Clear();
        }

        public static void DrawBoardShip(Graphics g, RectangleF rect, int size, bool horizontal, bool sunk, bool flip)
        {
            Bitmap sprite = GetSprite(size, horizontal, sunk, flip);
            g.DrawImage(sprite, rect.X, rect.Y, sprite.Width, sprite.Height);
        }

        public static bool FlipFor(int x, int y)
        {
            return ((x * 5 + y * 3) & 1) == 0;
        }

        public static void DrawGhost(Graphics g, RectangleF rect, int size, bool horizontal, bool flip, Color color)
        {
            GraphicsState state = g.Save();
            if (horizontal)
            {
                if (flip)
                {
                    g.TranslateTransform(rect.X + rect.Width / 2.0f, rect.Y + rect.Height / 2.0f);
                    g.ScaleTransform(-1.0f, 1.0f);
                    g.TranslateTransform(-rect.Width / 2.0f, -rect.Height / 2.0f);
                }
                DrawGhostLocal(g, rect, size, color);
            }
            else
            {
                g.TranslateTransform(rect.X + rect.Width / 2.0f, rect.Y + rect.Height / 2.0f);
                g.RotateTransform(flip ? 90.0f : -90.0f);
                DrawGhostLocal(g, new RectangleF(-rect.Height / 2.0f, -rect.Width / 2.0f,
                    rect.Height, rect.Width), size, color);
            }
            g.Restore(state);
        }

        private static void DrawGhostLocal(Graphics g, RectangleF rect, int size, Color color)
        {
            using (GraphicsPath hull = HullPath(rect, 0.8f))
            {
                using (SolidBrush fill = new SolidBrush(Color.FromArgb(54, color)))
                    g.FillPath(fill, hull);
                using (Pen edge = new Pen(Color.FromArgb(225, color), 1.5f))
                    g.DrawPath(edge, hull);
            }

            using (Pen line = new Pen(Color.FromArgb(100, color), 0.8f))
            {
                g.DrawLine(line, rect.X + rect.Width * 0.18f, rect.Y + rect.Height / 2.0f,
                    rect.X + rect.Width * 0.82f, rect.Y + rect.Height / 2.0f);
            }

            float bw = Math.Max(4.0f, rect.Width * 0.14f);
            float bh = rect.Height * 0.42f;
            RectangleF cabin = new RectangleF(rect.X + rect.Width * 0.43f,
                rect.Y + rect.Height / 2.0f - bh / 2.0f, bw, bh);
            Ux.FillRound(g, cabin, 1.6f, Color.FromArgb(80, color));
        }

        public static void DrawChipShip(Graphics g, RectangleF rect, int size, Color color, bool hover)
        {
            if (rect.Width < 5.0f || rect.Height < 5.0f)
                return;

            Color top = Ux.Blend(color, Color.White, hover ? 0.24f : 0.10f);
            Color bottom = Ux.Blend(color, Ux.ShipDetail, hover ? 0.20f : 0.34f);
            using (GraphicsPath hull = HullPath(rect, 0.5f))
            {
                using (LinearGradientBrush fill = new LinearGradientBrush(rect, top, bottom, 90.0f))
                    g.FillPath(fill, hull);
                using (Pen edge = new Pen(Color.FromArgb(185, Ux.ShipDetail), 0.8f))
                    g.DrawPath(edge, hull);
            }

            using (Pen center = new Pen(Color.FromArgb(75, Ux.ShipDetail), 0.7f))
            {
                g.DrawLine(center, rect.X + rect.Width * 0.17f, rect.Y + rect.Height / 2.0f,
                    rect.X + rect.Width * 0.82f, rect.Y + rect.Height / 2.0f);
            }

            float bw = Math.Max(3.5f, rect.Width * (size == 1 ? 0.28f : 0.15f));
            float bh = rect.Height * 0.46f;
            float bx = rect.X + rect.Width * (size == 1 ? 0.34f : 0.44f);
            RectangleF cabin = new RectangleF(bx, rect.Y + rect.Height / 2.0f - bh / 2.0f, bw, bh);
            Ux.FillRoundGradient(g, cabin, 1.4f, Color.FromArgb(215, Ux.ShipDetail),
                Color.FromArgb(160, 8, 24, 36));
            using (Pen pen = new Pen(Color.FromArgb(110, 210, 245, 243), 0.6f))
            {
                using (GraphicsPath path = Ux.RoundRect(cabin, 1.4f))
                    g.DrawPath(pen, path);
            }

            if (size >= 2)
            {
                float cx = rect.X + rect.Width * 0.72f;
                float cy = rect.Y + rect.Height / 2.0f;
                float r = Math.Max(1.5f, rect.Height * 0.13f);
                using (SolidBrush turret = new SolidBrush(Color.FromArgb(170, Ux.ShipDetail)))
                    g.FillEllipse(turret, cx - r, cy - r, r * 2, r * 2);
                using (Pen barrel = new Pen(Color.FromArgb(150, Ux.ShipDetail), 0.8f))
                    g.DrawLine(barrel, cx + r, cy, cx + r + rect.Height * 0.30f, cy);
            }

            using (SolidBrush bow = new SolidBrush(Color.FromArgb(hover ? 210 : 150, 235, 255, 250)))
                g.FillEllipse(bow, rect.Right - 4.0f, rect.Y + rect.Height / 2.0f - 1.0f, 2.2f, 2.0f);
        }

        public static void DrawTinyShip(Graphics g, RectangleF rect, Color color, bool sunk)
        {
            Color fillColor = sunk ? Color.FromArgb(120, color) : color;
            using (GraphicsPath hull = HullPath(rect, 0.4f))
            {
                using (SolidBrush fill = new SolidBrush(fillColor))
                    g.FillPath(fill, hull);
                using (Pen edge = new Pen(Color.FromArgb(sunk ? 80 : 150, Ux.ShipDetail), 0.7f))
                    g.DrawPath(edge, hull);
            }

            using (Pen center = new Pen(Color.FromArgb(sunk ? 50 : 80, Ux.ShipDetail), 0.55f))
                g.DrawLine(center, rect.X + rect.Width * 0.18f, rect.Y + rect.Height / 2.0f,
                    rect.X + rect.Width * 0.82f, rect.Y + rect.Height / 2.0f);

            if (rect.Width > 13.0f)
            {
                float cabinW = Math.Max(2.0f, rect.Width * 0.16f);
                float cabinH = rect.Height * 0.38f;
                using (SolidBrush cabin = new SolidBrush(Color.FromArgb(sunk ? 80 : 130, Ux.ShipDetail)))
                    g.FillRectangle(cabin, rect.X + rect.Width * 0.44f,
                        rect.Y + rect.Height / 2.0f - cabinH / 2.0f, cabinW, cabinH);
            }

            if (rect.Width > 24.0f)
            {
                using (SolidBrush bow = new SolidBrush(Color.FromArgb(sunk ? 70 : 170, 235, 255, 252)))
                    g.FillEllipse(bow, rect.Right - 3.0f, rect.Y + rect.Height / 2.0f - 0.8f, 1.8f, 1.6f);
            }

            if (sunk)
            {
                using (Pen crack = new Pen(Color.FromArgb(175, Ux.Coral), 0.9f))
                    g.DrawLine(crack, rect.X + 2.0f, rect.Bottom - 2.0f,
                        rect.Right - 2.0f, rect.Y + 2.0f);
            }
        }

        private static Bitmap GetSprite(int size, bool horizontal, bool sunk, bool flip)
        {
            if (size < 1) size = 1;
            if (size > 4) size = 4;

            string key = "s" + size.ToString() + (horizontal ? "h" : "v") +
                (sunk ? "d" : "n") + (flip ? "f" : "r");
            Bitmap cached;
            if (Cache.TryGetValue(key, out cached))
                return cached;

            int length = size * Pitch - 6;
            int width = horizontal ? length : Beam;
            int height = horizontal ? Beam : length;
            Bitmap bitmap = new Bitmap(width, height, PixelFormat.Format32bppPArgb);

            using (Graphics g = Graphics.FromImage(bitmap))
            {
                g.Clear(Color.Transparent);
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                g.CompositingQuality = CompositingQuality.HighQuality;

                if (horizontal)
                {
                    if (flip)
                    {
                        g.TranslateTransform(width / 2.0f, height / 2.0f);
                        g.ScaleTransform(-1.0f, 1.0f);
                        g.TranslateTransform(-length / 2.0f, -Beam / 2.0f);
                        DrawHullArt(g, new RectangleF(0, 0, length, Beam), size, sunk);
                    }
                    else
                    {
                        DrawHullArt(g, new RectangleF(0, 0, length, Beam), size, sunk);
                    }
                }
                else
                {
                    g.TranslateTransform(width / 2.0f, height / 2.0f);
                    g.RotateTransform(flip ? 90.0f : -90.0f);
                    DrawHullArt(g, new RectangleF(-length / 2.0f, -Beam / 2.0f, length, Beam), size, sunk);
                }
            }

            Cache[key] = bitmap;
            return bitmap;
        }

        private static void DrawHullArt(Graphics g, RectangleF r, int size, bool sunk)
        {
            float w = r.Width;
            float h = r.Height;
            float cy = r.Y + h / 2.0f;

            Color hullTop;
            Color hullBottom;
            Color hullEdge;
            Color deckTop;
            Color deckBottom;
            Color deckEdge;
            Color structureTop;
            Color structureBottom;
            Color structureEdge;
            Color metal;
            Color metalLight;
            Color dark;
            Color accent;

            if (sunk)
            {
                hullTop = Color.FromArgb(255, 112, 64, 74);
                hullBottom = Color.FromArgb(255, 45, 25, 33);
                hullEdge = Color.FromArgb(185, 220, 124, 128);
                deckTop = Color.FromArgb(255, 62, 37, 45);
                deckBottom = Color.FromArgb(255, 33, 18, 25);
                deckEdge = Color.FromArgb(140, 13, 6, 9);
                structureTop = Color.FromArgb(255, 96, 62, 70);
                structureBottom = Color.FromArgb(255, 53, 33, 40);
                structureEdge = Color.FromArgb(165, 19, 9, 12);
                metal = Color.FromArgb(255, 51, 29, 36);
                metalLight = Color.FromArgb(255, 106, 66, 74);
                dark = Color.FromArgb(255, 12, 6, 9);
                accent = Color.FromArgb(255, 255, 128, 128);
            }
            else if (Ux.IsLight)
            {
                hullTop = Color.FromArgb(255, 70, 150, 160);
                hullBottom = Color.FromArgb(255, 21, 92, 105);
                hullEdge = Color.FromArgb(195, 8, 52, 62);
                deckTop = Color.FromArgb(255, 22, 74, 86);
                deckBottom = Color.FromArgb(255, 10, 48, 58);
                deckEdge = Color.FromArgb(150, 4, 27, 34);
                structureTop = Color.FromArgb(255, 255, 255, 255);
                structureBottom = Color.FromArgb(255, 203, 227, 231);
                structureEdge = Color.FromArgb(175, 50, 80, 92);
                metal = Color.FromArgb(255, 24, 78, 90);
                metalLight = Color.FromArgb(255, 104, 166, 174);
                dark = Color.FromArgb(255, 6, 30, 38);
                accent = Color.FromArgb(255, 178, 116, 24);
            }
            else
            {
                hullTop = Color.FromArgb(255, 126, 234, 225);
                hullBottom = Color.FromArgb(255, 40, 137, 155);
                hullEdge = Color.FromArgb(205, 178, 255, 248);
                deckTop = Color.FromArgb(255, 35, 105, 119);
                deckBottom = Color.FromArgb(255, 21, 70, 84);
                deckEdge = Color.FromArgb(130, 7, 33, 43);
                structureTop = Color.FromArgb(255, 228, 251, 247);
                structureBottom = Color.FromArgb(255, 133, 205, 208);
                structureEdge = Color.FromArgb(175, 8, 47, 57);
                metal = Color.FromArgb(255, 32, 99, 113);
                metalLight = Color.FromArgb(255, 103, 195, 198);
                dark = Color.FromArgb(255, 6, 34, 44);
                accent = Color.FromArgb(255, 255, 196, 116);
            }

            // Hull.
            using (GraphicsPath hull = HullPath(r, 0.7f))
            {
                using (LinearGradientBrush fill = new LinearGradientBrush(r, hullTop, hullBottom, 90.0f))
                    g.FillPath(fill, hull);
                using (Pen edge = new Pen(hullEdge, 0.9f))
                    g.DrawPath(edge, hull);
            }

            // Recessed deck.
            RectangleF deckRect = r;
            deckRect.Inflate(-1.7f, -2.1f);
            using (GraphicsPath deck = HullPath(deckRect, 0.5f))
            {
                using (LinearGradientBrush fill = new LinearGradientBrush(deckRect, deckTop, deckBottom, 90.0f))
                    g.FillPath(fill, deck);
                using (Pen edge = new Pen(deckEdge, 0.7f))
                    g.DrawPath(edge, deck);
            }

            using (Pen centerline = new Pen(Color.FromArgb(38, 205, 252, 249), 0.7f))
                g.DrawLine(centerline, r.X + w * 0.15f, cy, r.X + w * 0.83f, cy);

            // Bow point highlight.
            using (SolidBrush bow = new SolidBrush(Color.FromArgb(sunk ? 80 : 170, 230, 255, 252)))
                g.FillEllipse(bow, r.Right - 5.0f, cy - 1.1f, 3.0f, 2.2f);

            float bridgeW;
            float bridgeH;
            float bridgeX;
            if (size <= 1)
            {
                bridgeW = w * 0.29f;
                bridgeH = h * 0.44f;
                bridgeX = r.X + w * 0.32f;
            }
            else if (size == 2)
            {
                bridgeW = w * 0.19f;
                bridgeH = h * 0.49f;
                bridgeX = r.X + w * 0.40f;
            }
            else if (size == 3)
            {
                bridgeW = w * 0.16f;
                bridgeH = h * 0.51f;
                bridgeX = r.X + w * 0.43f;
            }
            else
            {
                bridgeW = w * 0.15f;
                bridgeH = h * 0.53f;
                bridgeX = r.X + w * 0.43f;
            }

            float bridgeY = cy - bridgeH / 2.0f;
            RectangleF bridge = new RectangleF(bridgeX, bridgeY, bridgeW, bridgeH);
            Ux.FillRound(g, new RectangleF(bridge.X + 0.6f, bridge.Y + 1.0f, bridge.Width, bridge.Height),
                2.3f, Color.FromArgb(58, 0, 0, 0));
            Ux.FillRoundGradient(g, bridge, 2.3f, structureTop, structureBottom);
            Ux.StrokeRound(g, bridge, 2.3f, structureEdge, 0.7f);

            if (size >= 3)
            {
                RectangleF upper = new RectangleF(bridge.X + bridge.Width * 0.20f,
                    cy - bridge.Height * 0.22f, bridge.Width * 0.58f, bridge.Height * 0.44f);
                Ux.FillRoundGradient(g, upper, 1.4f, Color.FromArgb(246, 255, 253), structureTop);
                Ux.StrokeRound(g, upper, 1.4f, Color.FromArgb(120, structureEdge), 0.6f);
            }

            using (SolidBrush windows = new SolidBrush(Color.FromArgb(205, dark)))
            {
                g.FillRectangle(windows, bridge.Right - 2.1f, bridge.Y + bridge.Height * 0.20f,
                    1.2f, bridge.Height * 0.60f);
                if (bridge.Height > 9.0f)
                    g.FillRectangle(windows, bridge.Right - 4.0f, bridge.Y + bridge.Height * 0.34f,
                        1.1f, bridge.Height * 0.28f);
            }
            using (SolidBrush light = new SolidBrush(accent))
                g.FillEllipse(light, bridge.X + bridge.Width * 0.45f, bridge.Y + 1.0f, 1.6f, 1.6f);

            // Funnels.
            int funnelCount = size >= 3 ? 2 : (size == 2 ? 1 : 0);
            float[] funnelX;
            if (size >= 4)
            {
                funnelX = new float[] { r.X + w * 0.28f, r.X + w * 0.35f };
            }
            else if (size == 3)
            {
                funnelX = new float[] { r.X + w * 0.29f, r.X + w * 0.36f };
            }
            else
            {
                funnelX = new float[] { r.X + w * 0.29f };
            }
            for (int i = 0; i < funnelCount; i++)
            {
                RectangleF funnel = new RectangleF(funnelX[i] - 1.5f, cy - 4.1f, 3.0f, 8.2f);
                Ux.FillRoundGradient(g, funnel, 1.0f, metalLight, metal);
                Ux.StrokeRound(g, funnel, 1.0f, dark, 0.6f);
                using (SolidBrush slit = new SolidBrush(Color.FromArgb(185, dark)))
                    g.FillRectangle(slit, funnel.X + 0.8f, funnel.Y + 1.1f, funnel.Width - 1.6f, 1.2f);
            }

            // Turrets and barrels.
            if (size >= 2)
            {
                DrawTurret(g, r.X + w * 0.72f, cy, size >= 4 ? 1.12f : 0.95f,
                    size >= 4, metal, metalLight, dark, structureTop);
                if (size >= 3)
                {
                    DrawTurret(g, r.X + w * 0.14f, cy, 0.80f, false,
                        metal, metalLight, dark, structureTop);
                }
                if (size >= 4)
                {
                    DrawTurret(g, r.X + w * 0.63f, cy, 0.82f, false,
                        metal, metalLight, dark, structureTop);
                }
            }

            // Mast forward of the bridge.
            if (size >= 2)
            {
                float mastX = bridge.Right + 1.2f;
                using (Pen mast = new Pen(Color.FromArgb(145, 187, 245, 243), 0.7f))
                    g.DrawLine(mast, mastX, cy, mastX + 4.0f, cy);
                using (SolidBrush tip = new SolidBrush(Color.FromArgb(200, 220, 255, 252)))
                    g.FillEllipse(tip, mastX + 3.2f, cy - 0.9f, 1.8f, 1.8f);
            }

            // Lifeboats along the deck edge.
            if (size >= 3)
            {
                float boatW = Math.Max(5.0f, w * 0.065f);
                DrawLifeboat(g, new RectangleF(r.X + w * 0.18f, r.Y + 3.2f, boatW, 2.2f), structureTop, dark);
                DrawLifeboat(g, new RectangleF(r.X + w * 0.18f, r.Bottom - 5.4f, boatW, 2.2f), structureTop, dark);
            }

            if (sunk)
            {
                using (Pen crack = new Pen(Color.FromArgb(190, Ux.Coral), 0.9f))
                {
                    g.DrawLine(crack, r.X + w * 0.30f, r.Y + h * 0.29f,
                        r.X + w * 0.37f, r.Y + h * 0.68f);
                    g.DrawLine(crack, r.X + w * 0.34f, r.Y + h * 0.39f,
                        r.X + w * 0.42f, r.Y + h * 0.34f);
                }
                using (SolidBrush bubble = new SolidBrush(Color.FromArgb(65, Ux.Accent)))
                {
                    g.FillEllipse(bubble, r.X + w * 0.58f, r.Y + 3.0f, 1.6f, 1.6f);
                    g.FillEllipse(bubble, r.X + w * 0.64f, r.Y + 4.6f, 1.1f, 1.1f);
                }
            }
        }

        private static void DrawTurret(Graphics g, float cx, float cy, float scale, bool twin,
            Color body, Color light, Color dark, Color top)
        {
            float r = 3.2f * scale;
            RectangleF baseRect = new RectangleF(cx - r, cy - r * 0.82f, r * 2.0f, r * 1.64f);
            using (LinearGradientBrush fill = new LinearGradientBrush(baseRect, light, body, 90.0f))
                g.FillEllipse(fill, baseRect);
            using (Pen edge = new Pen(dark, 0.65f))
                g.DrawEllipse(edge, baseRect);
            using (Pen barrel = new Pen(Color.FromArgb(220, dark), 1.0f))
            {
                barrel.EndCap = LineCap.Round;
                if (twin)
                {
                    g.DrawLine(barrel, cx + r * 0.35f, cy - 1.25f * scale,
                        cx + r * 0.35f + 5.4f * scale, cy - 1.25f * scale);
                    g.DrawLine(barrel, cx + r * 0.35f, cy + 1.25f * scale,
                        cx + r * 0.35f + 5.4f * scale, cy + 1.25f * scale);
                }
                else
                {
                    g.DrawLine(barrel, cx + r * 0.35f, cy,
                        cx + r * 0.35f + 5.0f * scale, cy);
                }
            }
            using (SolidBrush cap = new SolidBrush(Color.FromArgb(150, top)))
                g.FillEllipse(cap, cx - r * 0.34f, cy - r * 0.34f, r * 0.68f, r * 0.68f);
        }

        private static void DrawLifeboat(Graphics g, RectangleF rect, Color top, Color dark)
        {
            Ux.FillRound(g, rect, rect.Height / 2.0f, Color.FromArgb(225, top));
            Ux.StrokeRound(g, rect, rect.Height / 2.0f, Color.FromArgb(150, dark), 0.55f);
            using (SolidBrush stripe = new SolidBrush(Color.FromArgb(100, dark)))
                g.FillRectangle(stripe, rect.X + rect.Width * 0.22f, rect.Y + rect.Height * 0.42f,
                    rect.Width * 0.56f, Math.Max(0.7f, rect.Height * 0.16f));
        }

        private static GraphicsPath HullPath(RectangleF r, float inset)
        {
            float x = r.X + inset;
            float y = r.Y + inset;
            float w = r.Width - inset * 2.0f;
            float h = r.Height - inset * 2.0f;
            if (w < 3.0f) w = 3.0f;
            if (h < 3.0f) h = 3.0f;

            GraphicsPath path = new GraphicsPath();
            path.StartFigure();
            path.AddBezier(
                x + 0.07f * w, y + 0.26f * h,
                x + 0.03f * w, y + 0.35f * h,
                x + 0.03f * w, y + 0.65f * h,
                x + 0.07f * w, y + 0.74f * h);
            path.AddLine(x + 0.07f * w, y + 0.74f * h, x + 0.72f * w, y + 0.81f * h);
            path.AddBezier(
                x + 0.72f * w, y + 0.81f * h,
                x + 0.85f * w, y + 0.81f * h,
                x + 0.94f * w, y + 0.66f * h,
                x + 0.995f * w, y + 0.50f * h);
            path.AddBezier(
                x + 0.995f * w, y + 0.50f * h,
                x + 0.94f * w, y + 0.34f * h,
                x + 0.85f * w, y + 0.19f * h,
                x + 0.72f * w, y + 0.19f * h);
            path.AddLine(x + 0.72f * w, y + 0.19f * h, x + 0.07f * w, y + 0.26f * h);
            path.CloseFigure();
            return path;
        }
    }
}
