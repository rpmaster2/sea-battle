using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SeaBattle
{
    public enum UiButtonStyle
    {
        Primary,
        Ghost,
        Danger
    }

    /// <summary>
    /// Flat, rounded button with a subtle hover glow. Fully owner-drawn so it
    /// looks the same on Windows XP and modern Windows.
    /// </summary>
    public class UiButton : Control
    {
        private UiButtonStyle buttonStyle = UiButtonStyle.Ghost;
        private bool hover;
        private bool pressed;

        public UiButton()
        {
            SetStyle(ControlStyles.UserPaint, true);
            SetStyle(ControlStyles.AllPaintingInWmPaint, true);
            SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
            SetStyle(ControlStyles.Selectable, true);
            BackColor = Ux.PanelSolid;
            Cursor = Cursors.Hand;
            TabStop = true;
            Height = 40;
            Font = Ux.Body(8.2f, FontStyle.Bold);
        }

        public UiButtonStyle ButtonStyle
        {
            get { return buttonStyle; }
            set
            {
                if (buttonStyle != value)
                {
                    buttonStyle = value;
                    Invalidate();
                }
            }
        }

        public void SetCanvas(Color color)
        {
            BackColor = color;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Ux.Prepare(e.Graphics);
            Graphics g = e.Graphics;
            RectangleF r = new RectangleF(1.5f, 1.5f, Width - 3.0f, Height - 4.5f);

            Color fillTop;
            Color fillBottom;
            Color border;
            Color textColor;

            switch (buttonStyle)
            {
                case UiButtonStyle.Primary:
                    fillTop = Color.FromArgb(78, 235, 220);
                    fillBottom = Color.FromArgb(31, 178, 192);
                    border = Color.FromArgb(160, 137, 250, 241);
                    textColor = Color.FromArgb(5, 35, 43);
                    break;
                case UiButtonStyle.Danger:
                    fillTop = Color.FromArgb(255, 126, 126);
                    fillBottom = Color.FromArgb(203, 74, 88);
                    border = Color.FromArgb(190, 255, 174, 174);
                    textColor = Color.FromArgb(40, 8, 13);
                    break;
                default:
                    fillTop = Color.FromArgb(18, 45, 66);
                    fillBottom = Color.FromArgb(13, 35, 52);
                    border = Color.FromArgb(50, 91, 121);
                    textColor = Ux.TextSoft;
                    break;
            }

            if (!Enabled)
            {
                fillTop = Color.FromArgb(21, 43, 59);
                fillBottom = Color.FromArgb(16, 34, 47);
                border = Color.FromArgb(35, 63, 83);
                textColor = Color.FromArgb(80, 108, 128);
            }
            else if (hover)
            {
                if (buttonStyle == UiButtonStyle.Primary)
                {
                    fillTop = Color.FromArgb(105, 247, 233);
                    fillBottom = Color.FromArgb(42, 199, 211);
                    border = Color.FromArgb(205, 170, 255, 247);
                }
                else if (buttonStyle == UiButtonStyle.Danger)
                {
                    fillTop = Color.FromArgb(255, 150, 150);
                    fillBottom = Color.FromArgb(219, 87, 100);
                    border = Color.FromArgb(220, 255, 190, 190);
                }
                else
                {
                    fillTop = Color.FromArgb(25, 58, 82);
                    fillBottom = Color.FromArgb(17, 44, 64);
                    border = Color.FromArgb(79, 131, 163);
                    textColor = Ux.Ink;
                }
                Ux.Glow(g, r, 9.0f, buttonStyle == UiButtonStyle.Primary ? Ux.Accent :
                    (buttonStyle == UiButtonStyle.Danger ? Ux.Coral : Color.FromArgb(76, 152, 178)), 4, 55);
            }

            if (pressed && Enabled)
            {
                r.Y += 1.0f;
                fillTop = Ux.Shade(fillTop, -16);
                fillBottom = Ux.Shade(fillBottom, -12);
            }

            using (GraphicsPath path = Ux.RoundRect(r, 9.0f))
            {
                using (LinearGradientBrush brush = new LinearGradientBrush(r, fillTop, fillBottom, 90.0f))
                    g.FillPath(brush, path);
                using (Pen pen = new Pen(border, 1.0f))
                    g.DrawPath(pen, path);
            }

            // Fine top highlight.
            if (Enabled)
            {
                Ux.StrokeRound(g, new RectangleF(r.X + 5, r.Y + 1, r.Width - 10, 1), 0.5f,
                    Color.FromArgb(buttonStyle == UiButtonStyle.Primary ? 80 : 32, 255, 255, 255), 1.0f);
            }

            if (Focused && Enabled)
                Ux.StrokeRound(g, new RectangleF(3, 3, Width - 6, Height - 8), 7.0f, Color.FromArgb(110, Ux.Accent), 1.0f);

            string caption = (Text == null ? string.Empty : Text.ToUpperInvariant());
            Font font = Ux.Body(8.2f, FontStyle.Bold);
            float spacing = 1.35f;
            float textWidth = Ux.MeasureSpaced(g, caption, font, spacing);
            float textHeight = font.GetHeight(g);
            float tx = r.X + (r.Width - textWidth) / 2.0f;
            float ty = r.Y + (r.Height - textHeight) / 2.0f - 0.5f;
            Ux.DrawSpaced(g, caption, font, textColor, tx, ty, spacing);
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            hover = true;
            Invalidate();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            hover = false;
            pressed = false;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (Enabled && e.Button == MouseButtons.Left)
            {
                pressed = true;
                Focus();
                Invalidate();
            }
            base.OnMouseDown(e);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            if (pressed && Enabled && e.Button == MouseButtons.Left)
            {
                pressed = false;
                Invalidate();
                if (ClientRectangle.Contains(e.Location))
                    OnClick(EventArgs.Empty);
            }
            else
            {
                pressed = false;
                Invalidate();
            }
            base.OnMouseUp(e);
        }

        protected override bool IsInputKey(Keys keyData)
        {
            if (keyData == Keys.Space || keyData == Keys.Enter)
                return true;
            return base.IsInputKey(keyData);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (Enabled && (e.KeyCode == Keys.Space || e.KeyCode == Keys.Enter))
            {
                pressed = true;
                Invalidate();
                e.Handled = true;
            }
            base.OnKeyDown(e);
        }

        protected override void OnKeyUp(KeyEventArgs e)
        {
            if (pressed && Enabled && (e.KeyCode == Keys.Space || e.KeyCode == Keys.Enter))
            {
                pressed = false;
                Invalidate();
                OnClick(EventArgs.Empty);
                e.Handled = true;
            }
            base.OnKeyUp(e);
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            pressed = false;
            Cursor = Enabled ? Cursors.Hand : Cursors.Default;
            Invalidate();
            base.OnEnabledChanged(e);
        }
    }

    public class ShipPickedEventArgs : EventArgs
    {
        public Ship Ship;
        public int Size;
        public Point ScreenPoint;

        public ShipPickedEventArgs(Ship ship, int size, Point screenPoint)
        {
            Ship = ship;
            Size = size;
            ScreenPoint = screenPoint;
        }
    }

    public class CellEventArgs : EventArgs
    {
        public Point Cell;

        public CellEventArgs(Point cell)
        {
            Cell = cell;
        }
    }

    /// <summary>
    /// One 10x10 naval chart. Owns all painting and basic mouse interaction;
    /// the form owns the game rules.
    /// </summary>
    public class BoardView : Control
    {
        private const int CellPitch = 32;
        private const int GridPixels = 320;

        private class ShotFx
        {
            public Point Cell;
            public int Start;
            public bool Hit;
            public bool Sunk;
        }

        private readonly Board board;
        private readonly bool isEnemy;
        private readonly List<ShotFx> effects = new List<ShotFx>();

        private string title = "";
        private string subtitle = "";
        private string countText = "";
        private string footerLeft = "";
        private string footerRight = "";
        private bool placementMode;
        private bool interactive;
        private bool showRadar;
        private bool showHover = true;
        private bool dragActive;
        private bool hasHover;
        private Point hoverCell;
        private bool hasPreview;
        private int previewSize = 1;
        private bool previewHorizontal = true;
        private Point previewCell;
        private bool previewValid = true;
        private bool hasTarget;
        private Point targetCell;
        private bool hasPressed;
        private Point pressedCell;

        private readonly Font titleFont;
        private readonly Font subtitleFont;
        private readonly Font coordFont;
        private readonly Font countFont;
        private readonly Font footerFont;

        public BoardView(Board board, bool isEnemy)
        {
            this.board = board;
            this.isEnemy = isEnemy;
            SetStyle(ControlStyles.UserPaint, true);
            SetStyle(ControlStyles.AllPaintingInWmPaint, true);
            SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
            SetStyle(ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Size = new Size(388, 448);
            TabStop = false;

            titleFont = Ux.Display(10.5f, FontStyle.Bold);
            subtitleFont = Ux.Body(6.3f, FontStyle.Bold);
            coordFont = Ux.Body(6.8f, FontStyle.Regular);
            countFont = Ux.Body(8.1f, FontStyle.Bold);
            footerFont = Ux.Body(7.1f, FontStyle.Regular);
        }

        public Board Board
        {
            get { return board; }
        }

        public bool IsEnemy
        {
            get { return isEnemy; }
        }

        public string Title
        {
            get { return title; }
            set { title = value; Invalidate(); }
        }

        public string Subtitle
        {
            get { return subtitle; }
            set { subtitle = value; Invalidate(); }
        }

        public string CountText
        {
            get { return countText; }
            set { countText = value; Invalidate(); }
        }

        public string FooterLeft
        {
            get { return footerLeft; }
            set { footerLeft = value; Invalidate(); }
        }

        public string FooterRight
        {
            get { return footerRight; }
            set { footerRight = value; Invalidate(); }
        }

        public bool PlacementMode
        {
            get { return placementMode; }
            set
            {
                placementMode = value;
                UpdateCursor();
                Invalidate();
            }
        }

        public bool Interactive
        {
            get { return interactive; }
            set
            {
                interactive = value;
                UpdateCursor();
                Invalidate();
            }
        }

        public bool ShowRadar
        {
            get { return showRadar; }
            set
            {
                showRadar = value;
                if (value)
                    hasHover = false;
                UpdateCursor();
                Invalidate();
            }
        }

        public bool ShowHover
        {
            get { return showHover; }
            set
            {
                showHover = value;
                if (!value)
                    hasHover = false;
                UpdateCursor();
                Invalidate();
            }
        }

        public bool DragActive
        {
            get { return dragActive; }
            set
            {
                dragActive = value;
                if (value)
                    hasHover = false;
                UpdateCursor();
                Invalidate();
            }
        }

        public void SetPreview(int size, bool horizontal, Point cell, bool valid)
        {
            hasPreview = true;
            previewSize = size;
            previewHorizontal = horizontal;
            previewCell = cell;
            previewValid = valid;
            Invalidate();
        }

        public void ClearPreview()
        {
            if (!hasPreview)
                return;
            hasPreview = false;
            Invalidate();
        }

        public void SetTarget(Point cell)
        {
            targetCell = cell;
            hasTarget = true;
            Invalidate();
        }

        public void ClearTarget()
        {
            if (!hasTarget)
                return;
            hasTarget = false;
            Invalidate();
        }

        public void AddShotEffect(Point cell, bool hit, bool sunk)
        {
            ShotFx fx = new ShotFx();
            fx.Cell = cell;
            fx.Start = Environment.TickCount;
            fx.Hit = hit;
            fx.Sunk = sunk;
            effects.Add(fx);
            if (effects.Count > 24)
                effects.RemoveAt(0);
            Invalidate();
        }

        public void ClearEffects()
        {
            effects.Clear();
            hasHover = false;
            hasPreview = false;
            hasTarget = false;
            Invalidate();
        }

        public bool CellAtScreen(Point screenPoint, out Point cell)
        {
            Point p = PointToClient(screenPoint);
            return CellAtClient(p, out cell);
        }

        private bool CellAtClient(Point p, out Point cell)
        {
            Rectangle grid = GridRect;
            cell = Point.Empty;
            if (!grid.Contains(p))
                return false;
            cell = new Point((p.X - grid.X) / CellPitch, (p.Y - grid.Y) / CellPitch);
            return cell.X >= 0 && cell.Y >= 0 && cell.X < Board.N && cell.Y < Board.N;
        }

        private void UpdateCursor()
        {
            if (dragActive)
            {
                Cursor = Cursors.Default;
                return;
            }
            if (placementMode && !isEnemy)
            {
                if (hasHover && board.ShipAt(hoverCell.X, hoverCell.Y) != null)
                    Cursor = Cursors.SizeAll;
                else
                    Cursor = Cursors.Default;
            }
            else if (interactive && !placementMode)
            {
                Cursor = Cursors.Cross;
            }
            else
            {
                Cursor = Cursors.Default;
            }
        }

        private Rectangle PanelRect
        {
            get { return new Rectangle(8, 4, 372, 440); }
        }

        private Rectangle GridRect
        {
            get
            {
                Rectangle p = PanelRect;
                return new Rectangle(p.X + 38, p.Y + 58, GridPixels, GridPixels);
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            if (!dragActive)
            {
                Point cell;
                bool inside = CellAtClient(e.Location, out cell);
                if (inside != hasHover || (inside && cell != hoverCell))
                {
                    hasHover = inside;
                    if (inside)
                        hoverCell = cell;
                    UpdateCursor();
                    Invalidate();
                }
            }
            base.OnMouseMove(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            if (hasHover)
            {
                hasHover = false;
                UpdateCursor();
                Invalidate();
            }
            base.OnMouseLeave(e);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Point cell;
                if (CellAtClient(e.Location, out cell))
                {
                    if (placementMode && !isEnemy)
                    {
                        Ship ship = board.ShipAt(cell.X, cell.Y);
                        if (ship != null)
                        {
                            ShipPickedEventArgs args = new ShipPickedEventArgs(ship, ship.Size, PointToScreen(e.Location));
                            OnShipPicked(args);
                        }
                    }
                    else if (interactive && !placementMode)
                    {
                        hasPressed = true;
                        pressedCell = cell;
                    }
                }
            }
            base.OnMouseDown(e);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && hasPressed)
            {
                hasPressed = false;
                Point cell;
                if (CellAtClient(e.Location, out cell) && cell == pressedCell && interactive && !placementMode)
                {
                    OnCellClicked(new CellEventArgs(cell));
                }
            }
            base.OnMouseUp(e);
        }

        public event EventHandler<ShipPickedEventArgs> ShipPicked;
        public event EventHandler<CellEventArgs> CellClicked;

        protected virtual void OnShipPicked(ShipPickedEventArgs e)
        {
            EventHandler<ShipPickedEventArgs> handler = ShipPicked;
            if (handler != null)
                handler(this, e);
        }

        protected virtual void OnCellClicked(CellEventArgs e)
        {
            EventHandler<CellEventArgs> handler = CellClicked;
            if (handler != null)
                handler(this, e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Ux.Prepare(e.Graphics);
            Graphics g = e.Graphics;
            Rectangle panel = PanelRect;
            Rectangle grid = GridRect;

            Ux.Shadow(g, new RectangleF(panel.X, panel.Y, panel.Width, panel.Height), 16.0f, 7, 110);
            Ux.FillRoundGradient(g, new RectangleF(panel.X, panel.Y, panel.Width, panel.Height), 16.0f,
                Ux.PanelTop, Ux.PanelBottom);
            Ux.StrokeRound(g, new RectangleF(panel.X, panel.Y, panel.Width, panel.Height), 16.0f,
                Ux.PanelBorder, 1.0f);

            // Fine top highlight on the card.
            using (LinearGradientBrush topLine = new LinearGradientBrush(
                new Rectangle(panel.X + 18, panel.Y + 1, panel.Width - 36, 2),
                Color.FromArgb(0, 150, 230, 235), Color.FromArgb(38, 150, 230, 235), 0.0f))
            {
                g.FillRectangle(topLine, panel.X + 18, panel.Y + 1, panel.Width - 36, 1);
            }

            DrawHeader(g, panel);
            DrawCoordinates(g, grid);

            GraphicsState state = g.Save();
            using (GraphicsPath clip = Ux.RoundRect(new RectangleF(grid.X, grid.Y, grid.Width, grid.Height), 10.0f))
                g.SetClip(clip);
            DrawWater(g, grid);
            if (showRadar)
                DrawRadar(g, grid);
            DrawHoverUnderlay(g, grid);
            DrawShips(g);
            DrawMarkers(g);
            if (hasPreview)
                DrawPreview(g);
            if (hasHover && showHover && !dragActive)
                DrawHoverOutline(g);
            if (hasTarget)
                DrawTarget(g);
            DrawEffects(g);
            g.Restore(state);

            Ux.StrokeRound(g, new RectangleF(grid.X, grid.Y, grid.Width, grid.Height), 10.0f,
                Color.FromArgb(80, 56, 103, 134), 1.0f);

            DrawFooter(g, panel);
        }

        private void DrawHeader(Graphics g, Rectangle panel)
        {
            Color accent = isEnemy ? Ux.Coral : Ux.Accent;
            using (SolidBrush glow = new SolidBrush(Color.FromArgb(35, accent)))
                g.FillEllipse(glow, panel.X + 15, panel.Y + 14, 9, 9);
            using (SolidBrush dot = new SolidBrush(accent))
                g.FillEllipse(dot, panel.X + 18, panel.Y + 17, 3, 3);

            using (SolidBrush brush = new SolidBrush(Ux.Ink))
                g.DrawString(title, titleFont, brush, panel.X + 30, panel.Y + 9, Ux.FmtTypographic);

            Ux.DrawSpaced(g, subtitle, subtitleFont, Ux.TextFaint, panel.X + 31, panel.Y + 29, 1.35f);

            RectangleF chip = new RectangleF(panel.Right - 86, panel.Y + 12, 72, 26);
            Ux.FillRound(g, chip, 8.0f, Color.FromArgb(22, 48, 69));
            Ux.StrokeRound(g, chip, 8.0f, Color.FromArgb(36, 73, 99), 1.0f);

            Ux.DrawShipGlyph(g, new RectangleF(chip.X + 9, chip.Y + 10, 16, 5), 3, Color.FromArgb(160, accent));
            SizeF textSize = g.MeasureString(countText, countFont, PointF.Empty, Ux.FmtTypographic);
            using (SolidBrush brush = new SolidBrush(Ux.TextSoft))
            {
                g.DrawString(countText, countFont, brush,
                    chip.Right - 8 - textSize.Width,
                    chip.Y + (chip.Height - countFont.GetHeight(g)) / 2.0f - 0.5f,
                    Ux.FmtTypographic);
            }
        }

        private void DrawCoordinates(Graphics g, Rectangle grid)
        {
            string letters = "АБВГДЕЖЗИК";
            Font font = coordFont;
            for (int x = 0; x < Board.N; x++)
            {
                bool active = hasHover && showHover && hoverCell.X == x;
                Color color = active ? Ux.Accent : Ux.TextFaint;
                RectangleF r = new RectangleF(grid.X + x * CellPitch, grid.Y - 17, CellPitch, 12);
                using (SolidBrush brush = new SolidBrush(color))
                    g.DrawString(letters.Substring(x, 1), font, brush, r, Ux.FmtCenter);
            }

            for (int y = 0; y < Board.N; y++)
            {
                bool active = hasHover && showHover && hoverCell.Y == y;
                Color color = active ? Ux.Accent : Ux.TextFaint;
                RectangleF r = new RectangleF(grid.X - 24, grid.Y + y * CellPitch + 6, 18, 20);
                using (SolidBrush brush = new SolidBrush(color))
                    g.DrawString((y + 1).ToString(), font, brush, r, Ux.FmtCenter);
            }
        }

        private void DrawWater(Graphics g, Rectangle grid)
        {
            using (SolidBrush brush = new SolidBrush(Ux.WaterDeep))
                g.FillRectangle(brush, grid);
            using (SolidBrush brush = new SolidBrush(Ux.Water))
            {
                float t = Environment.TickCount * 0.00115f;
                for (int y = 0; y < Board.N; y++)
                {
                    for (int x = 0; x < Board.N; x++)
                    {
                        float wave = (float)(Math.Sin(t * 1.55f + x * 0.58f + y * 0.83f) * 0.5 + 0.5);
                        float checker = ((x + y) & 1) == 0 ? 0.12f : 0.0f;
                        Color color = Ux.Blend(Ux.Water, Ux.WaterLight, wave * 0.45f + checker);
                        brush.Color = color;
                        g.FillRectangle(brush, grid.X + x * CellPitch + 1, grid.Y + y * CellPitch + 1,
                            CellPitch - 2, CellPitch - 2);
                    }
                }
            }
        }

        private void DrawRadar(Graphics g, Rectangle grid)
        {
            float cx = grid.X + grid.Width / 2.0f;
            float cy = grid.Y + grid.Height / 2.0f;
            float t = Environment.TickCount * 0.001f;
            Color accent = Color.FromArgb(30, 94, 220, 214);

            using (Pen ring = new Pen(accent, 1.0f))
            {
                g.DrawEllipse(ring, cx - 44, cy - 44, 88, 88);
                g.DrawEllipse(ring, cx - 88, cy - 88, 176, 176);
                g.DrawEllipse(ring, cx - 136, cy - 136, 272, 272);
            }
            using (Pen cross = new Pen(Color.FromArgb(18, 94, 220, 214), 1.0f))
            {
                g.DrawLine(cross, cx - 138, cy, cx + 138, cy);
                g.DrawLine(cross, cx, cy - 138, cx, cy + 138);
            }

            float angle = (t * 44.0f) % 360.0f;
            using (SolidBrush sweep = new SolidBrush(Color.FromArgb(10, Ux.Accent)))
                g.FillPie(sweep, cx - 140, cy - 140, 280, 280, angle, 28.0f);
            double rad = angle * Math.PI / 180.0;
            using (Pen ray = new Pen(Color.FromArgb(70, Ux.Accent), 1.0f))
                g.DrawLine(ray, cx, cy, cx + (float)Math.Cos(rad) * 140, cy + (float)Math.Sin(rad) * 140);

            PointF[] pings = new PointF[]
            {
                new PointF(cx + 48, cy - 62),
                new PointF(cx - 83, cy + 24),
                new PointF(cx + 21, cy + 101),
                new PointF(cx - 40, cy - 31)
            };
            for (int i = 0; i < pings.Length; i++)
            {
                float pulse = (float)((Math.Sin(t * 2.1f + i * 1.7f) + 1.0) * 0.5);
                int alpha = 45 + (int)(pulse * 100);
                using (SolidBrush b = new SolidBrush(Color.FromArgb(alpha, Ux.Accent)))
                    g.FillEllipse(b, pings[i].X - 2, pings[i].Y - 2, 4, 4);
                using (Pen p = new Pen(Color.FromArgb(alpha / 3, Ux.Accent), 1.0f))
                    g.DrawEllipse(p, pings[i].X - 6, pings[i].Y - 6, 12, 12);
            }

            using (SolidBrush b = new SolidBrush(Color.FromArgb(130, Ux.Accent)))
                g.FillEllipse(b, cx - 2.5f, cy - 2.5f, 5, 5);

            Font f = Ux.Body(6.2f, FontStyle.Bold);
            Ux.DrawSpacedCentered(g, "ФЛОТ СКРЫТ", f, Color.FromArgb(150, Ux.TextFaint),
                new RectangleF(grid.X, grid.Bottom - 28, grid.Width, 12), 1.6f);
        }

        private void DrawHoverUnderlay(Graphics g, Rectangle grid)
        {
            if (!hasHover || !showHover || dragActive)
                return;
            Color accent = isEnemy ? Ux.Coral : Ux.Accent;
            using (SolidBrush row = new SolidBrush(Color.FromArgb(9, accent)))
            {
                g.FillRectangle(row, grid.X, grid.Y + hoverCell.Y * CellPitch, grid.Width, CellPitch);
                g.FillRectangle(row, grid.X + hoverCell.X * CellPitch, grid.Y, CellPitch, grid.Height);
            }
            RectangleF cell = new RectangleF(grid.X + hoverCell.X * CellPitch + 2, grid.Y + hoverCell.Y * CellPitch + 2,
                CellPitch - 4, CellPitch - 4);
            Ux.FillRound(g, cell, 6.0f, Color.FromArgb(22, accent));
        }

        private void DrawHoverOutline(Graphics g)
        {
            Rectangle grid = GridRect;
            Color accent = isEnemy ? Ux.Coral : Ux.Accent;
            RectangleF cell = new RectangleF(grid.X + hoverCell.X * CellPitch + 2, grid.Y + hoverCell.Y * CellPitch + 2,
                CellPitch - 4, CellPitch - 4);
            Ux.StrokeRound(g, cell, 6.0f, Color.FromArgb(145, accent), 1.2f);
        }

        private void DrawShips(Graphics g)
        {
            for (int i = 0; i < board.Ships.Count; i++)
            {
                Ship ship = board.Ships[i];
                if (isEnemy && !ship.IsSunk)
                    continue;
                DrawShipSprite(g, ship);
            }
        }

        private RectangleF ShipRect(Ship ship)
        {
            Rectangle grid = GridRect;
            if (ship.Horizontal)
            {
                return new RectangleF(grid.X + ship.X * CellPitch + 3,
                    grid.Y + ship.Y * CellPitch + 4,
                    ship.Size * CellPitch - 6, CellPitch - 8);
            }
            return new RectangleF(grid.X + ship.X * CellPitch + 4,
                grid.Y + ship.Y * CellPitch + 3,
                CellPitch - 8, ship.Size * CellPitch - 6);
        }

        private void DrawShipSprite(Graphics g, Ship ship)
        {
            RectangleF r = ShipRect(ship);
            bool sunk = ship.IsSunk;
            Color top = sunk ? Ux.SunkTop : Ux.ShipTop;
            Color bottom = sunk ? Ux.SunkBottom : Ux.ShipBottom;
            Color edge = sunk ? Color.FromArgb(140, Ux.CoralDeep) : Color.FromArgb(175, 168, 255, 246);

            using (GraphicsPath path = Ux.RoundRect(r, 10.0f))
            {
                using (LinearGradientBrush brush = new LinearGradientBrush(r, top, bottom, 90.0f))
                    g.FillPath(brush, path);
                using (Pen pen = new Pen(edge, 1.2f))
                    g.DrawPath(pen, path);
            }

            RectangleF inner = r;
            inner.Inflate(-2.0f, -2.0f);
            Ux.StrokeRound(g, inner, 8.0f, Color.FromArgb(sunk ? 18 : 38, 255, 255, 255), 1.0f);

            using (Pen deck = new Pen(Color.FromArgb(sunk ? 55 : 75, 4, 31, 42), 1.0f))
            {
                if (ship.Horizontal)
                    g.DrawLine(deck, r.X + 9, r.Y + r.Height / 2, r.Right - 9, r.Y + r.Height / 2);
                else
                    g.DrawLine(deck, r.X + r.Width / 2, r.Y + 9, r.X + r.Width / 2, r.Bottom - 9);
            }

            int ports = ship.Size >= 4 ? 3 : (ship.Size >= 2 ? 2 : 0);
            using (SolidBrush port = new SolidBrush(Color.FromArgb(sunk ? 75 : 105, 3, 28, 38)))
            {
                for (int i = 0; i < ports; i++)
                {
                    float p = (i + 1.0f) / (ports + 1.0f);
                    float px;
                    float py;
                    if (ship.Horizontal)
                    {
                        px = r.X + r.Width * p;
                        py = r.Y + r.Height / 2.0f + 0.5f;
                    }
                    else
                    {
                        px = r.X + r.Width / 2.0f;
                        py = r.Y + r.Height * p;
                    }
                    g.FillEllipse(port, px - 1.2f, py - 1.2f, 2.4f, 2.4f);
                }
            }

            // A small brighter bow keeps the silhouette readable.
            using (SolidBrush bow = new SolidBrush(Color.FromArgb(sunk ? 60 : 130, 235, 255, 250)))
            {
                if (ship.Horizontal)
                    g.FillEllipse(bow, r.Right - 11, r.Y + r.Height / 2 - 1.5f, 5, 3);
                else
                    g.FillEllipse(bow, r.X + r.Width / 2 - 1.5f, r.Bottom - 11, 3, 5);
            }
        }

        private void DrawMarkers(Graphics g)
        {
            Rectangle grid = GridRect;
            for (int y = 0; y < Board.N; y++)
            {
                for (int x = 0; x < Board.N; x++)
                {
                    CellState state = board.Cells[x, y];
                    float cx = grid.X + x * CellPitch + CellPitch / 2.0f;
                    float cy = grid.Y + y * CellPitch + CellPitch / 2.0f;

                    if (state == CellState.Miss)
                    {
                        using (SolidBrush ring = new SolidBrush(Color.FromArgb(25, 102, 154, 177)))
                            g.FillEllipse(ring, cx - 4.5f, cy - 4.5f, 9, 9);
                        using (SolidBrush dot = new SolidBrush(Color.FromArgb(170, 104, 151, 174)))
                            g.FillEllipse(dot, cx - 2.0f, cy - 2.0f, 4, 4);
                    }
                    else if (state == CellState.Hit)
                    {
                        using (SolidBrush glow = new SolidBrush(Color.FromArgb(32, Ux.Coral)))
                            g.FillEllipse(glow, cx - 10, cy - 10, 20, 20);
                        using (SolidBrush dot = new SolidBrush(Ux.Coral))
                            g.FillEllipse(dot, cx - 5.2f, cy - 5.2f, 10.4f, 10.4f);
                        using (SolidBrush core = new SolidBrush(Color.FromArgb(235, 255, 226, 226)))
                            g.FillEllipse(core, cx - 1.7f, cy - 1.7f, 3.4f, 3.4f);
                    }
                    else if (state == CellState.Sunk)
                    {
                        using (SolidBrush glow = new SolidBrush(Color.FromArgb(28, Ux.Coral)))
                            g.FillEllipse(glow, cx - 9, cy - 9, 18, 18);
                        using (Pen pen = new Pen(Color.FromArgb(220, Ux.Coral), 1.8f))
                        {
                            g.DrawLine(pen, cx - 3.8f, cy - 3.8f, cx + 3.8f, cy + 3.8f);
                            g.DrawLine(pen, cx + 3.8f, cy - 3.8f, cx - 3.8f, cy + 3.8f);
                        }
                    }
                }
            }
        }

        private void DrawPreview(Graphics g)
        {
            Rectangle grid = GridRect;
            Color color = previewValid ? Ux.Accent : Ux.Coral;
            float x = grid.X + previewCell.X * CellPitch + 3;
            float y = grid.Y + previewCell.Y * CellPitch + 3;
            float w = previewHorizontal ? previewSize * CellPitch - 6 : CellPitch - 6;
            float h = previewHorizontal ? CellPitch - 6 : previewSize * CellPitch - 6;
            RectangleF r = new RectangleF(x, y, w, h);

            Ux.FillRound(g, r, 9.0f, Color.FromArgb(55, color));
            Ux.StrokeRound(g, r, 9.0f, Color.FromArgb(220, color), 1.6f);
            using (SolidBrush line = new SolidBrush(Color.FromArgb(70, color)))
            {
                for (int i = 1; i < previewSize; i++)
                {
                    if (previewHorizontal)
                        g.FillRectangle(line, x + i * CellPitch - 3, y + 5, 1, h - 10);
                    else
                        g.FillRectangle(line, x + 5, y + i * CellPitch - 3, w - 10, 1);
                }
            }
        }

        private void DrawTarget(Graphics g)
        {
            Rectangle grid = GridRect;
            float cx = grid.X + targetCell.X * CellPitch + CellPitch / 2.0f;
            float cy = grid.Y + targetCell.Y * CellPitch + CellPitch / 2.0f;
            float pulse = (float)((Math.Sin(Environment.TickCount * 0.011) + 1.0) * 0.5);
            float r = 12.0f + pulse * 3.0f;

            using (Pen dim = new Pen(Color.FromArgb(22, Ux.Coral), 1.0f))
            {
                g.DrawLine(dim, grid.X, cy, grid.Right, cy);
                g.DrawLine(dim, cx, grid.Y, cx, grid.Bottom);
            }
            using (Pen glow = new Pen(Color.FromArgb(25, Ux.Coral), 5.0f))
                g.DrawEllipse(glow, cx - r, cy - r, r * 2, r * 2);
            using (Pen pen = new Pen(Color.FromArgb(210, Ux.Coral), 1.6f))
            {
                float len = 5.0f;
                g.DrawLine(pen, cx - r, cy - r + 2, cx - r, cy - r + len);
                g.DrawLine(pen, cx - r + 2, cy - r, cx - r + len, cy - r);
                g.DrawLine(pen, cx + r, cy - r + 2, cx + r, cy - r + len);
                g.DrawLine(pen, cx + r - 2, cy - r, cx + r - len, cy - r);
                g.DrawLine(pen, cx - r, cy + r - 2, cx - r, cy + r - len);
                g.DrawLine(pen, cx - r + 2, cy + r, cx - r + len, cy + r);
                g.DrawLine(pen, cx + r, cy + r - 2, cx + r, cy + r - len);
                g.DrawLine(pen, cx + r - 2, cy + r, cx + r - len, cy + r);
            }
            using (SolidBrush dot = new SolidBrush(Color.FromArgb(180, Ux.Coral)))
                g.FillEllipse(dot, cx - 1.5f, cy - 1.5f, 3, 3);
        }

        private void DrawEffects(Graphics g)
        {
            Rectangle grid = GridRect;
            int now = Environment.TickCount;
            for (int i = effects.Count - 1; i >= 0; i--)
            {
                ShotFx fx = effects[i];
                int age = now - fx.Start;
                if (age < 0 || age > 720)
                {
                    effects.RemoveAt(i);
                    continue;
                }
                float p = age / 720.0f;
                float e = Ux.EaseOut(p);
                float cx = grid.X + fx.Cell.X * CellPitch + CellPitch / 2.0f;
                float cy = grid.Y + fx.Cell.Y * CellPitch + CellPitch / 2.0f;
                Color color = fx.Hit ? Ux.Coral : Ux.Accent;
                int alpha = (int)((1.0f - p) * 150);
                float radius = 5.0f + e * (fx.Sunk ? 24.0f : 16.0f);
                using (Pen pen = new Pen(Color.FromArgb(alpha, color), fx.Sunk ? 2.2f : 1.6f))
                    g.DrawEllipse(pen, cx - radius, cy - radius, radius * 2, radius * 2);
                if (p < 0.35f)
                {
                    int flash = (int)((1.0f - p / 0.35f) * 70);
                    using (SolidBrush b = new SolidBrush(Color.FromArgb(flash, color)))
                        g.FillEllipse(b, cx - 8, cy - 8, 16, 16);
                }
            }
        }

        private void DrawFooter(Graphics g, Rectangle panel)
        {
            using (Pen line = new Pen(Color.FromArgb(75, 30, 61, 82), 1.0f))
                g.DrawLine(line, panel.X + 16, panel.Y + 388, panel.Right - 16, panel.Y + 388);

            using (SolidBrush brush = new SolidBrush(Ux.TextDim))
            {
                if (footerLeft != null && footerLeft.Length > 0)
                    g.DrawString(footerLeft, footerFont, brush, panel.X + 16, panel.Y + 400, Ux.FmtTypographic);
                if (footerRight != null && footerRight.Length > 0)
                {
                    SizeF size = g.MeasureString(footerRight, footerFont, PointF.Empty, Ux.FmtTypographic);
                    g.DrawString(footerRight, footerFont, brush,
                        panel.Right - 16 - size.Width, panel.Y + 400, Ux.FmtTypographic);
                }
            }
        }
    }

    /// <summary>
    /// Bottom command bar: ship dock during setup, battle state during play.
    /// </summary>
    public class FooterView : Control
    {
        public enum FooterMode
        {
            Placement,
            Battle
        }

        private FooterMode mode = FooterMode.Placement;
        private readonly List<int> remainingSizes = new List<int>();
        private readonly List<RectangleF> chipRects = new List<RectangleF>();
        private readonly List<int> chipSizes = new List<int>();
        private int draggingSize;
        private bool startEnabled;
        private int hoverChip = -1;
        private string placementHint = "";
        private string battleMessage = "";
        private string battleHint = "";
        private StatusTone tone = StatusTone.Neutral;
        private bool newGameArmed;

        private readonly UiButton btnRandom;
        private readonly UiButton btnClear;
        private readonly UiButton btnStart;
        private readonly UiButton btnRules;
        private readonly UiButton btnNew;

        private readonly Font labelFont;
        private readonly Font hintFont;
        private readonly Font messageFont;

        public FooterView()
        {
            SetStyle(ControlStyles.UserPaint, true);
            SetStyle(ControlStyles.AllPaintingInWmPaint, true);
            SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
            SetStyle(ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Size = new Size(900, 100);
            TabStop = false;

            labelFont = Ux.Body(6.7f, FontStyle.Bold);
            hintFont = Ux.Body(7.5f, FontStyle.Regular);
            messageFont = Ux.Display(10.6f, FontStyle.Bold);

            btnRandom = MakeButton("СЛУЧАЙНО", 128);
            btnClear = MakeButton("ОЧИСТИТЬ", 118);
            btnStart = MakeButton("В БОЙ", 140);
            btnRules = MakeButton("ПРАВИЛА", 112);
            btnNew = MakeButton("НОВАЯ ИГРА", 160);

            btnStart.ButtonStyle = UiButtonStyle.Primary;
            btnRandom.ButtonStyle = UiButtonStyle.Ghost;
            btnClear.ButtonStyle = UiButtonStyle.Ghost;
            btnRules.ButtonStyle = UiButtonStyle.Ghost;
            btnNew.ButtonStyle = UiButtonStyle.Ghost;

            btnRandom.Click += new EventHandler(btnRandom_Click);
            btnClear.Click += new EventHandler(btnClear_Click);
            btnStart.Click += new EventHandler(btnStart_Click);
            btnRules.Click += new EventHandler(btnRules_Click);
            btnNew.Click += new EventHandler(btnNew_Click);

            Controls.Add(btnRandom);
            Controls.Add(btnClear);
            Controls.Add(btnStart);
            Controls.Add(btnRules);
            Controls.Add(btnNew);

            ApplyMode();
            LayoutButtons();
        }

        private UiButton MakeButton(string text, int width)
        {
            UiButton button = new UiButton();
            button.Text = text;
            button.Width = width;
            button.Height = 40;
            button.SetCanvas(Ux.PanelSolid);
            return button;
        }

        public FooterMode Mode
        {
            get { return mode; }
            set
            {
                if (mode != value)
                {
                    mode = value;
                    ApplyMode();
                    LayoutButtons();
                    Invalidate();
                }
            }
        }

        public bool StartEnabled
        {
            get { return startEnabled; }
            set
            {
                if (startEnabled != value)
                {
                    startEnabled = value;
                    btnStart.Enabled = value;
                    Invalidate();
                }
            }
        }

        public bool NewGameArmed
        {
            get { return newGameArmed; }
        }

        public event EventHandler RandomRequested;
        public event EventHandler ClearRequested;
        public event EventHandler StartRequested;
        public event EventHandler RulesRequested;
        public event EventHandler NewGameRequested;

        public void SetPlacement(List<int> sizes, int currentlyDraggingSize, bool canStart, string hint)
        {
            remainingSizes.Clear();
            if (sizes != null)
                remainingSizes.AddRange(sizes);
            if (currentlyDraggingSize > 0)
            {
                for (int i = 0; i < remainingSizes.Count; i++)
                {
                    if (remainingSizes[i] == currentlyDraggingSize)
                    {
                        remainingSizes.RemoveAt(i);
                        break;
                    }
                }
            }
            remainingSizes.Sort();
            remainingSizes.Reverse();
            draggingSize = currentlyDraggingSize;
            placementHint = hint == null ? "" : hint;
            StartEnabled = canStart;
            hoverChip = -1;
            Invalidate();
        }

        public void SetBattleStatus(string message, string hint, StatusTone statusTone)
        {
            battleMessage = message == null ? "" : message;
            battleHint = hint == null ? "" : hint;
            tone = statusTone;
            Invalidate();
        }

        public void SetPlacementHint(string hint)
        {
            placementHint = hint == null ? "" : hint;
            Invalidate();
        }

        public void ArmNewGame(bool armed)
        {
            newGameArmed = armed;
            btnNew.Text = armed ? "ПОДТВЕРДИТЬ" : "НОВАЯ ИГРА";
            btnNew.ButtonStyle = armed ? UiButtonStyle.Danger : UiButtonStyle.Ghost;
            btnNew.Invalidate();
            Invalidate();
        }

        private void ApplyMode()
        {
            bool placement = mode == FooterMode.Placement;
            btnRandom.Visible = placement;
            btnClear.Visible = placement;
            btnStart.Visible = placement;
            btnRules.Visible = !placement;
            btnNew.Visible = !placement;
            btnStart.Enabled = startEnabled;
        }

        private void LayoutButtons()
        {
            if (btnStart == null || btnClear == null || btnRandom == null || btnRules == null || btnNew == null)
                return;
            int y = 29;
            int right = Width - 22;
            if (mode == FooterMode.Placement)
            {
                btnStart.Width = 140;
                btnClear.Width = 118;
                btnRandom.Width = 128;
                btnStart.Location = new Point(right - btnStart.Width, y);
                btnClear.Location = new Point(btnStart.Left - 12 - btnClear.Width, y);
                btnRandom.Location = new Point(btnClear.Left - 12 - btnRandom.Width, y);
            }
            else
            {
                btnNew.Width = 160;
                btnRules.Width = 112;
                btnNew.Location = new Point(right - btnNew.Width, y);
                btnRules.Location = new Point(btnNew.Left - 12 - btnRules.Width, y);
            }
        }

        protected override void OnResize(EventArgs e)
        {
            LayoutButtons();
            Invalidate();
            base.OnResize(e);
        }

        private void btnRandom_Click(object sender, EventArgs e)
        {
            if (RandomRequested != null)
                RandomRequested(this, EventArgs.Empty);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            if (ClearRequested != null)
                ClearRequested(this, EventArgs.Empty);
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            if (StartRequested != null)
                StartRequested(this, EventArgs.Empty);
        }

        private void btnRules_Click(object sender, EventArgs e)
        {
            if (RulesRequested != null)
                RulesRequested(this, EventArgs.Empty);
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            if (NewGameRequested != null)
                NewGameRequested(this, EventArgs.Empty);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Ux.Prepare(e.Graphics);
            Graphics g = e.Graphics;
            RectangleF panel = new RectangleF(0, 0, Width, 98);
            Ux.FillRound(g, panel, 16.0f, Ux.PanelSolid);
            Ux.StrokeRound(g, panel, 16.0f, Ux.PanelBorder, 1.0f);
            using (LinearGradientBrush top = new LinearGradientBrush(
                new Rectangle(20, 1, Math.Max(4, Width - 40), 2),
                Color.FromArgb(0, 130, 220, 230), Color.FromArgb(42, 130, 220, 230), 0.0f))
            {
                g.FillRectangle(top, 20, 1, Width - 40, 1);
            }

            if (mode == FooterMode.Placement)
                DrawPlacement(g);
            else
                DrawBattle(g);
        }

        private void DrawPlacement(Graphics g)
        {
            Color accent = Ux.Accent;
            using (SolidBrush bar = new SolidBrush(accent))
                g.FillRectangle(bar, 16, 13, 2, 11);

            Ux.DrawSpaced(g, "РАССТАНОВКА ФЛОТА", labelFont, Ux.TextDim, 26, 11, 1.6f);

            chipRects.Clear();
            chipSizes.Clear();

            if (remainingSizes.Count == 0)
            {
                using (SolidBrush checkBg = new SolidBrush(Color.FromArgb(36, accent)))
                    g.FillEllipse(checkBg, 25, 34, 20, 20);
                using (Pen check = new Pen(Ux.Accent, 1.8f))
                {
                    g.DrawLine(check, 30, 43, 34, 47);
                    g.DrawLine(check, 34, 47, 41, 38);
                }
                using (SolidBrush brush = new SolidBrush(Ux.TextSoft))
                    g.DrawString("Все корабли расставлены", Ux.Body(9.0f, FontStyle.Bold), brush, 53, 34, Ux.FmtTypographic);
            }
            else
            {
                float x = 24;
                float y = 25;
                float maxX = (btnRandom.Left > 0 ? btnRandom.Left : 460) - 18;
                for (int i = 0; i < remainingSizes.Count; i++)
                {
                    int size = remainingSizes[i];
                    float shipW = size * 17 + (size - 1) * 2;
                    if (size == 1)
                        shipW = 20;
                    float chipW = shipW + 14;
                    float chipH = 24;
                    if (x + chipW > maxX && x > 24)
                    {
                        x = 24;
                        y += 26;
                    }
                    RectangleF chip = new RectangleF(x, y, chipW, chipH);
                    bool hover = hoverChip == i;
                    if (hover)
                        Ux.FillRound(g, chip, 7.0f, Color.FromArgb(30, accent));
                    Ux.StrokeRound(g, chip, 7.0f, Color.FromArgb(hover ? 80 : 28, Ux.PanelBorder), 1.0f);

                    RectangleF ship = new RectangleF(x + 7, y + 5, shipW, 14);
                    Color shipColor = hover ? Ux.AccentSoft : Color.FromArgb(177, 205, 218);
                    Ux.FillRound(g, ship, 7.0f, shipColor);
                    using (SolidBrush sep = new SolidBrush(Color.FromArgb(145, Ux.PanelSolid)))
                    {
                        for (int s = 1; s < size; s++)
                        {
                            float sx = ship.X + s * 17 + (s - 1) * 2 + 1;
                            g.FillRectangle(sep, sx, ship.Y + 2, 1, ship.Height - 4);
                        }
                    }
                    using (SolidBrush port = new SolidBrush(Color.FromArgb(130, 11, 30, 46)))
                    {
                        float py = ship.Y + ship.Height / 2.0f;
                        float px = ship.X + ship.Width * 0.66f;
                        g.FillEllipse(port, px - 1, py - 1, 2, 2);
                    }

                    chipRects.Add(chip);
                    chipSizes.Add(size);
                    x += chipW + 10;
                }
            }

            if (placementHint != null && placementHint.Length > 0)
            {
                using (SolidBrush hintBrush = new SolidBrush(Ux.TextDim))
                    g.DrawString(placementHint, hintFont, hintBrush, 24, 77, Ux.FmtTypographic);
            }
        }

        private void DrawBattle(Graphics g)
        {
            Color dotColor = tone == StatusTone.Player ? Ux.Accent :
                (tone == StatusTone.Enemy ? Ux.Coral :
                (tone == StatusTone.Success ? Ux.Accent : Ux.Amber));
            float pulse = (float)((Math.Sin(Environment.TickCount * 0.006) + 1.0) * 0.5);

            using (SolidBrush bar = new SolidBrush(dotColor))
                g.FillRectangle(bar, 16, 13, 2, 11);
            Ux.DrawSpaced(g, "ТЕКУЩИЙ ХОД", labelFont, Ux.TextDim, 26, 11, 1.6f);

            using (SolidBrush glow = new SolidBrush(Color.FromArgb(28 + (int)(pulse * 35), dotColor)))
                g.FillEllipse(glow, 22, 33, 18, 18);
            using (SolidBrush dot = new SolidBrush(dotColor))
                g.FillEllipse(dot, 28, 39, 6, 6);

            using (SolidBrush brush = new SolidBrush(Ux.Ink))
                g.DrawString(battleMessage, messageFont, brush, 42, 27, Ux.FmtTypographic);
            if (battleHint != null && battleHint.Length > 0)
            {
                using (SolidBrush brush = new SolidBrush(Ux.TextDim))
                    g.DrawString(battleHint, hintFont, brush, 43, 51, Ux.FmtTypographic);
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            if (mode == FooterMode.Placement)
            {
                int found = -1;
                for (int i = 0; i < chipRects.Count; i++)
                {
                    if (chipRects[i].Contains(e.Location))
                    {
                        found = i;
                        break;
                    }
                }
                if (found != hoverChip)
                {
                    hoverChip = found;
                    Cursor = found >= 0 ? Cursors.Hand : Cursors.Default;
                    Invalidate();
                }
            }
            base.OnMouseMove(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            if (hoverChip != -1)
            {
                hoverChip = -1;
                Cursor = Cursors.Default;
                Invalidate();
            }
            base.OnMouseLeave(e);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (mode == FooterMode.Placement && e.Button == MouseButtons.Left)
            {
                for (int i = 0; i < chipRects.Count; i++)
                {
                    if (chipRects[i].Contains(e.Location))
                    {
                        int size = chipSizes[i];
                        ShipPickedEventArgs args = new ShipPickedEventArgs(null, size, PointToScreen(e.Location));
                        OnShipPicked(args);
                        break;
                    }
                }
            }
            base.OnMouseDown(e);
        }

        public event EventHandler<ShipPickedEventArgs> ShipPicked;

        protected virtual void OnShipPicked(ShipPickedEventArgs e)
        {
            EventHandler<ShipPickedEventArgs> handler = ShipPicked;
            if (handler != null)
                handler(this, e);
        }
    }
}
