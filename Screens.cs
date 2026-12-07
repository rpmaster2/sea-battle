using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SeaBattle
{
    internal static class OverlayChrome
    {
        public static void Card(Graphics g, RectangleF card, Color accent)
        {
            Ux.Shadow(g, card, 20.0f, 11, 150);
            Ux.FillRoundGradient(g, card, 20.0f, Ux.CardTop, Ux.CardBottom);
            Ux.StrokeRound(g, card, 20.0f, Ux.CardBorder, 1.0f);

            // A soft accent halo behind the headline.
            using (GraphicsPath glowPath = new GraphicsPath())
            {
                RectangleF glowRect = new RectangleF(card.X + card.Width / 2.0f - 190, card.Y + 6, 380, 120);
                glowPath.AddEllipse(glowRect);
                using (PathGradientBrush glow = new PathGradientBrush(glowPath))
                {
                    glow.CenterColor = Color.FromArgb(30, accent);
                    Color[] surround = new Color[] { Color.FromArgb(0, accent) };
                    glow.SurroundColors = surround;
                    g.FillPath(glow, glowPath);
                }
            }

            using (LinearGradientBrush top = new LinearGradientBrush(
                new Rectangle((int)card.X + 40, (int)card.Y + 2, Math.Max(4, (int)card.Width - 80), 2),
                Color.FromArgb(0, accent), Color.FromArgb(55, accent), 0.0f))
            {
                g.FillRectangle(top, card.X + 40, card.Y + 1, card.Width - 80, 1);
            }

            using (Pen line = new Pen(Ux.Divider, 1.0f))
                g.DrawLine(line, card.X + 40, card.Y + 128, card.Right - 40, card.Y + 128);
        }

        public static void Button(Graphics g, RectangleF r, string text, bool hover, bool pressed, Color accent)
        {
            if (hover)
                Ux.Glow(g, r, 10.0f, accent, 5, 70);
            if (pressed)
            {
                r.Y += 1.0f;
            }
            Color top = pressed ? Ux.Shade(accent, 18) : Ux.Shade(accent, 28);
            Color bottom = pressed ? Ux.Shade(accent, -22) : Ux.Shade(accent, -10);
            Ux.FillRoundGradient(g, r, 10.0f, top, bottom);
            Ux.StrokeRound(g, r, 10.0f, Ux.PrimaryBorder, 1.0f);
            Ux.StrokeRound(g, new RectangleF(r.X + 5, r.Y + 1.5f, r.Width - 10, 1), 0.5f,
                Color.FromArgb(75, 255, 255, 255), 1.0f);

            Font font = Ux.Body(8.6f, FontStyle.Bold);
            string caption = text.ToUpperInvariant();
            float spacing = 1.45f;
            float w = Ux.MeasureSpaced(g, caption, font, spacing);
            float h = font.GetHeight(g);
            Ux.DrawSpaced(g, caption, font, Ux.PrimaryText,
                r.X + (r.Width - w) / 2.0f, r.Y + (r.Height - h) / 2.0f - 0.5f, spacing);
        }
    }

    /// <summary>
    /// Full-content end-of-game screen. It replaces the board area with a single
    /// focused card; the header stays visible above it.
    /// </summary>
    public class ResultView : Control
    {
        private GameResult result;
        private int shownAt;
        private bool hoverAction;
        private bool pressedAction;
        private RectangleF actionRect;
        private bool actionReady;

        private readonly Font kickerFont;
        private readonly Font titleFont;
        private readonly Font subtitleFont;
        private readonly Font statLabelFont;
        private readonly Font statValueFont;
        private readonly Font fleetLabelFont;
        private readonly Font hintFont;

        public ResultView()
        {
            SetStyle(ControlStyles.UserPaint, true);
            SetStyle(ControlStyles.AllPaintingInWmPaint, true);
            SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
            SetStyle(ControlStyles.SupportsTransparentBackColor, true);
            SetStyle(ControlStyles.Selectable, true);
            BackColor = Color.Transparent;
            Visible = false;
            TabStop = true;

            kickerFont = Ux.Body(7.0f, FontStyle.Bold);
            titleFont = Ux.Display(29.0f, FontStyle.Bold);
            subtitleFont = Ux.Body(9.4f, FontStyle.Regular);
            statLabelFont = Ux.Body(6.4f, FontStyle.Bold);
            statValueFont = Ux.Display(12.4f, FontStyle.Bold);
            fleetLabelFont = Ux.Body(6.5f, FontStyle.Bold);
            hintFont = Ux.Body(6.8f, FontStyle.Regular);
        }

        public event EventHandler NewGameRequested;

        public bool HasResult
        {
            get { return result != null; }
        }

        public bool NeedsAnimation
        {
            get { return result != null && IntroProgress < 0.999f; }
        }

        public void ShowResult(GameResult gameResult)
        {
            result = gameResult;
            shownAt = Environment.TickCount;
            hoverAction = false;
            pressedAction = false;
            actionReady = false;
            Visible = true;
            BringToFront();
            Invalidate();
        }

        public void HideResult()
        {
            Visible = false;
            result = null;
        }

        private float IntroProgress
        {
            get
            {
                int age = Environment.TickCount - shownAt;
                if (age < 0) age = 0;
                float p = age / 380.0f;
                if (p > 1.0f) p = 1.0f;
                return Ux.EaseOut(p);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (result == null)
                return;

            Ux.Prepare(e.Graphics);
            Graphics g = e.Graphics;
            float p = IntroProgress;
            actionReady = p > 0.88f;

            using (SolidBrush veil = new SolidBrush(Color.FromArgb((int)(115 * p), Ux.ModalVeil)))
                g.FillRectangle(veil, ClientRectangle);

            float cardW = 560.0f;
            float cardH = 450.0f;
            RectangleF card = new RectangleF(
                (Width - cardW) / 2.0f,
                (Height - cardH) / 2.0f + (1.0f - p) * 18.0f,
                cardW, cardH);

            Color accent = result.Victory ? Ux.Accent : Ux.Coral;
            OverlayChrome.Card(g, card, accent);

            Ux.DrawSpacedCentered(g, Loc.T("result.kicker"), kickerFont,
                Color.FromArgb(180, accent), new RectangleF(card.X, card.Y + 22, card.Width, 12), 1.9f);

            RectangleF titleRect = new RectangleF(card.X, card.Y + 40, card.Width, 48);
            using (SolidBrush titleBrush = new SolidBrush(result.Victory ? Ux.Ink : Ux.DefeatTitle))
                g.DrawString(result.Victory ? Loc.T("result.victory") : Loc.T("result.defeat"), titleFont, titleBrush, titleRect, Ux.FmtCenter);

            string subtitle = result.Victory ? Loc.T("result.enemy_destroyed") : Loc.T("result.fleet_destroyed");
            using (SolidBrush subBrush = new SolidBrush(Ux.TextSoft))
                g.DrawString(subtitle, subtitleFont, subBrush,
                    new RectangleF(card.X, card.Y + 88, card.Width, 22), Ux.FmtCenter);

            float left = card.X + 46.0f;
            float right = card.X + 300.0f;
            float y = card.Y + 146.0f;
            DrawStat(g, left, y, Loc.T("result.your_shots"), result.PlayerStats.Shots.ToString(), Ux.Ink);
            DrawStat(g, right, y, Loc.T("result.enemy_shots"), result.EnemyStats.Shots.ToString(), Ux.Ink);

            y += 38.0f;
            DrawStat(g, left, y, Loc.T("result.your_accuracy"), Ux.Percent(result.PlayerStats.Accuracy), accent);
            DrawStat(g, right, y, Loc.T("result.enemy_accuracy"), Ux.Percent(result.EnemyStats.Accuracy), Ux.Coral);

            y += 38.0f;
            DrawStat(g, left, y, Loc.T("result.battle_time"), Ux.Duration(result.DurationSeconds), Ux.Ink);
            int enemySunk = result.EnemyFleet == null ? 0 : CountSunk(result.EnemyFleet);
            DrawStat(g, right, y, Loc.T("result.sunk_by_you"), enemySunk.ToString() + " / 10", Ux.Ink);

            DrawFleetRow(g, card, card.Y + 262, Loc.T("result.your_fleet"), result.PlayerFleet, false);
            DrawFleetRow(g, card, card.Y + 302, Loc.T("result.enemy_fleet"), result.EnemyFleet, true);

            actionRect = new RectangleF(card.X + (card.Width - 232) / 2.0f, card.Y + 362, 232, 44);
            OverlayChrome.Button(g, actionRect, Loc.T("result.new_game"), hoverAction, pressedAction, Ux.Accent);

            using (SolidBrush hint = new SolidBrush(Ux.IsLight ? Ux.TextDim : Ux.TextFaint))
                g.DrawString(Loc.T("result.enter_hint"), hintFont, hint, new RectangleF(card.X, card.Y + 412, card.Width, 16), Ux.FmtCenter);
        }

        private static int CountSunk(List<ShipMark> fleet)
        {
            if (fleet == null)
                return 0;
            int n = 0;
            for (int i = 0; i < fleet.Count; i++)
            {
                if (fleet[i].Sunk)
                    n++;
            }
            return n;
        }

        private void DrawStat(Graphics g, float x, float y, string label, string value, Color valueColor)
        {
            Color labelColor = Ux.IsLight ? Ux.TextDim : Ux.TextFaint;
            Ux.DrawSpaced(g, label, statLabelFont, labelColor, x, y, 1.2f);
            using (SolidBrush brush = new SolidBrush(valueColor))
                g.DrawString(value, statValueFont, brush, x - 1, y + 12, Ux.FmtTypographic);
        }

        private void DrawFleetRow(Graphics g, RectangleF card, float y, string label, List<ShipMark> fleet, bool enemy)
        {
            Ux.DrawSpaced(g, label, fleetLabelFont, Ux.TextDim, card.X + 46, y + 1, 1.3f);

            int alive = 0;
            int total = 0;
            if (fleet != null)
            {
                total = fleet.Count;
                for (int i = 0; i < fleet.Count; i++)
                {
                    if (!fleet[i].Sunk)
                        alive++;
                }
            }

            float x = card.X + 154.0f;
            if (fleet != null)
            {
                for (int i = 0; i < fleet.Count; i++)
                {
                    ShipMark mark = fleet[i];
                    float seg = 8.0f;
                    float gap = 1.5f;
                    float shipW = mark.Size == 1 ? 11.0f : mark.Size * seg + (mark.Size - 1) * gap;
                    RectangleF ship = new RectangleF(x, y + 1, shipW, 12.0f);
                    Color color = mark.Sunk ? Ux.TinySunk :
                        (enemy ? Ux.CoralSoft : Ux.AccentSoft);
                    ShipArt.DrawTinyShip(g, ship, color, mark.Sunk);
                    x += shipW + 8.0f;
                }
            }

            string aliveText = alive.ToString() + " / " + total.ToString();
            SizeF size = g.MeasureString(aliveText, fleetLabelFont, PointF.Empty, Ux.FmtTypographic);
            using (SolidBrush brush = new SolidBrush(Ux.TextDim))
                g.DrawString(aliveText, fleetLabelFont, brush, card.Right - 46 - size.Width, y + 1, Ux.FmtTypographic);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            bool hover = actionReady && actionRect.Contains(e.Location);
            if (hover != hoverAction)
            {
                hoverAction = hover;
                Cursor = hover ? Cursors.Hand : Cursors.Default;
                Invalidate();
            }
            base.OnMouseMove(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            hoverAction = false;
            pressedAction = false;
            Cursor = Cursors.Default;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && actionReady && actionRect.Contains(e.Location))
            {
                pressedAction = true;
                Invalidate();
            }
            base.OnMouseDown(e);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            if (pressedAction)
            {
                pressedAction = false;
                Invalidate();
                if (actionReady && actionRect.Contains(e.Location) && NewGameRequested != null)
                {
                    SoundFx.PlayClick();
                    NewGameRequested(this, EventArgs.Empty);
                }
            }
            base.OnMouseUp(e);
        }
    }

    /// <summary>
    /// Rules/help overlay. Deliberately uses the same visual language as the
    /// result card and pauses the battle while it is open.
    /// </summary>
    public class HelpView : Control
    {        private class RuleSection
        {
            public string HeadingKey;
            public string BodyKey;

            public RuleSection(string headingKey, string bodyKey)
            {
                HeadingKey = headingKey;
                BodyKey = bodyKey;
            }
        }

        private readonly RuleSection[] sections;
        private int shownAt;
        private RectangleF closeRect;
        private bool hoverClose;
        private bool hoverAction;
        private bool pressedAction;

        private readonly Font kickerFont;
        private readonly Font titleFont;
        private readonly Font subtitleFont;
        private readonly Font headingFont;
        private readonly Font bodyFont;
        private readonly Font closeFont;

        public HelpView()
        {
            SetStyle(ControlStyles.UserPaint, true);
            SetStyle(ControlStyles.AllPaintingInWmPaint, true);
            SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
            SetStyle(ControlStyles.SupportsTransparentBackColor, true);
            SetStyle(ControlStyles.Selectable, true);
            BackColor = Color.Transparent;
            Visible = false;
            TabStop = true;

            kickerFont = Ux.Body(7.0f, FontStyle.Bold);
            titleFont = Ux.Display(23.0f, FontStyle.Bold);
            subtitleFont = Ux.Body(8.2f, FontStyle.Regular);
            headingFont = Ux.Body(6.8f, FontStyle.Bold);
            bodyFont = Ux.Body(8.25f, FontStyle.Regular);
            closeFont = Ux.Display(12.0f, FontStyle.Bold);

            sections = new RuleSection[]
            {
                new RuleSection("help.goal.heading", "help.goal.body"),
                new RuleSection("help.fleet.heading", "help.fleet.body"),
                new RuleSection("help.turn.heading", "help.turn.body"),
                new RuleSection("help.sink.heading", "help.sink.body"),
                new RuleSection("help.place.heading", "help.place.body"),
                new RuleSection("help.tip.heading", "help.tip.body"),
                new RuleSection("help.keys.heading", "help.keys.body")
            };
        }

        public event EventHandler CloseRequested;

        public void Open()
        {
            shownAt = Environment.TickCount;
            hoverAction = false;
            hoverClose = false;
            pressedAction = false;
            Visible = true;
            BringToFront();
            Invalidate();
        }

        public void Close()
        {
            Visible = false;
        }

        public bool NeedsAnimation
        {
            get { return Visible && IntroProgress < 0.999f; }
        }

        private float IntroProgress
        {
            get
            {
                int age = Environment.TickCount - shownAt;
                if (age < 0) age = 0;
                float p = age / 260.0f;
                if (p > 1.0f) p = 1.0f;
                return Ux.EaseOut(p);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Ux.Prepare(e.Graphics);
            Graphics g = e.Graphics;
            float p = IntroProgress;

            using (SolidBrush veil = new SolidBrush(Color.FromArgb((int)(125 * p), Ux.ModalVeil)))
                g.FillRectangle(veil, ClientRectangle);

            float cardW = 680.0f;
            float cardH = 520.0f;
            RectangleF card = new RectangleF(
                (Width - cardW) / 2.0f,
                (Height - cardH) / 2.0f + (1.0f - p) * 14.0f,
                cardW, cardH);

            OverlayChrome.Card(g, card, Ux.Accent);
            Ux.DrawSpacedCentered(g, Loc.T("help.kicker"), kickerFont, Color.FromArgb(180, Ux.Accent),
                new RectangleF(card.X, card.Y + 22, card.Width, 12), 1.9f);

            using (SolidBrush title = new SolidBrush(Ux.Ink))
                g.DrawString(Loc.T("help.title"), titleFont, title,
                    new RectangleF(card.X, card.Y + 38, card.Width, 36), Ux.FmtCenter);
            using (SolidBrush sub = new SolidBrush(Ux.TextDim))
                g.DrawString(Loc.T("help.subtitle"), subtitleFont, sub,
                    new RectangleF(card.X, card.Y + 76, card.Width, 20), Ux.FmtCenter);

            float y = card.Y + 112.0f;
            float x = card.X + 42.0f;
            float width = card.Width - 84.0f;
            for (int i = 0; i < sections.Length; i++)
            {
                Ux.DrawSpaced(g, Loc.T(sections[i].HeadingKey), headingFont, Ux.Accent, x, y, 1.5f);
                y += 13.0f;
                float bodyHeight = Ux.DrawWrappedWithWordGap(g, Loc.T(sections[i].BodyKey), bodyFont, Ux.TextSoft,
                    new RectangleF(x, y, width, 300.0f), 1.5f);
                y += bodyHeight + 8.0f;
            }

            RectangleF action = new RectangleF(card.X + (card.Width - 190) / 2.0f, card.Y + card.Height - 64.0f, 190, 42);
            OverlayChrome.Button(g, action, Loc.T("footer.done"), hoverAction, pressedAction, Ux.Accent);
            actionRect = action;

            closeRect = new RectangleF(card.Right - 42, card.Y + 20, 26, 26);
            if (hoverClose)
                Ux.FillRound(g, closeRect, 13.0f, Color.FromArgb(35, Ux.Coral));
            using (Pen pen = new Pen(hoverClose ? Ux.Coral : Ux.TextDim, 1.4f))
            {
                g.DrawLine(pen, closeRect.X + 9, closeRect.Y + 9, closeRect.Right - 9, closeRect.Bottom - 9);
                g.DrawLine(pen, closeRect.Right - 9, closeRect.Y + 9, closeRect.X + 9, closeRect.Bottom - 9);
            }
        }

        private RectangleF actionRect;

        protected override void OnMouseMove(MouseEventArgs e)
        {
            bool close = closeRect.Contains(e.Location);
            bool action = actionRect.Contains(e.Location);
            if (close != hoverClose || action != hoverAction)
            {
                hoverClose = close;
                hoverAction = action;
                Cursor = (close || action) ? Cursors.Hand : Cursors.Default;
                Invalidate();
            }
            base.OnMouseMove(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            hoverClose = false;
            hoverAction = false;
            pressedAction = false;
            Cursor = Cursors.Default;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && actionRect.Contains(e.Location))
            {
                pressedAction = true;
                Invalidate();
            }
            base.OnMouseDown(e);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                if (closeRect.Contains(e.Location))
                {
                    SoundFx.PlayClick();
                    RequestClose();
                    return;
                }
                if (pressedAction)
                {
                    pressedAction = false;
                    Invalidate();
                    if (actionRect.Contains(e.Location))
                    {
                        SoundFx.PlayClick();
                        RequestClose();
                    }
                }
            }
            base.OnMouseUp(e);
        }

        private void RequestClose()
        {
            if (CloseRequested != null)
                CloseRequested(this, EventArgs.Empty);
        }
    }

    /// <summary>
    /// Language and theme selector. It is a modal-feeling overlay but all
    /// changes are saved as soon as an option is clicked.
    /// </summary>
    public class SettingsView : Control
    {
        public delegate void OptionRequestedHandler(object sender, string option);

        private readonly Font kickerFont;
        private readonly Font titleFont;
        private readonly Font subtitleFont;
        private readonly Font labelFont;
        private readonly Font optionFont;
        private readonly Font noteFont;

        private int shownAt;
        private int hoverIndex = -1;
        private int pressedIndex = -1;
        private RectangleF rectEn;
        private RectangleF rectRu;
        private RectangleF rectDark;
        private RectangleF rectLight;
        private RectangleF rectDone;
        private RectangleF rectClose;

        public SettingsView()
        {
            SetStyle(ControlStyles.UserPaint, true);
            SetStyle(ControlStyles.AllPaintingInWmPaint, true);
            SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
            SetStyle(ControlStyles.SupportsTransparentBackColor, true);
            SetStyle(ControlStyles.Selectable, true);
            BackColor = Color.Transparent;
            Visible = false;
            TabStop = true;

            kickerFont = Ux.Body(7.0f, FontStyle.Bold);
            titleFont = Ux.Display(23.0f, FontStyle.Bold);
            subtitleFont = Ux.Body(8.4f, FontStyle.Regular);
            labelFont = Ux.Body(6.8f, FontStyle.Bold);
            optionFont = Ux.Body(8.2f, FontStyle.Bold);
            noteFont = Ux.Body(7.1f, FontStyle.Regular);
        }

        public event EventHandler CloseRequested;
        public event OptionRequestedHandler OptionRequested;

        public void Open()
        {
            shownAt = Environment.TickCount;
            hoverIndex = -1;
            pressedIndex = -1;
            Visible = true;
            BringToFront();
            Invalidate();
        }

        public void Close()
        {
            Visible = false;
        }

        public bool NeedsAnimation
        {
            get { return Visible && IntroProgress < 0.999f; }
        }

        private float IntroProgress
        {
            get
            {
                int age = Environment.TickCount - shownAt;
                if (age < 0) age = 0;
                float p = age / 260.0f;
                if (p > 1.0f) p = 1.0f;
                return Ux.EaseOut(p);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Ux.Prepare(e.Graphics);
            Graphics g = e.Graphics;
            float p = IntroProgress;

            using (SolidBrush veil = new SolidBrush(Color.FromArgb((int)(125 * p), Ux.ModalVeil)))
                g.FillRectangle(veil, ClientRectangle);

            float cardW = 620.0f;
            float cardH = 380.0f;
            RectangleF card = new RectangleF(
                (Width - cardW) / 2.0f,
                (Height - cardH) / 2.0f + (1.0f - p) * 14.0f,
                cardW, cardH);

            OverlayChrome.Card(g, card, Ux.Accent);
            Ux.DrawSpacedCentered(g, Loc.T("settings.kicker"), kickerFont,
                Color.FromArgb(180, Ux.Accent),
                new RectangleF(card.X, card.Y + 22, card.Width, 12), 1.9f);

            using (SolidBrush title = new SolidBrush(Ux.Ink))
                g.DrawString(Loc.T("settings.title"), titleFont, title,
                    new RectangleF(card.X, card.Y + 38, card.Width, 36), Ux.FmtCenter);
            using (SolidBrush sub = new SolidBrush(Ux.TextDim))
                g.DrawString(Loc.T("settings.subtitle"), subtitleFont, sub,
                    new RectangleF(card.X, card.Y + 76, card.Width, 20), Ux.FmtCenter);

            float x = card.X + 42.0f;
            float optionsX = card.X + 188.0f;
            float row1 = card.Y + 142.0f;
            float row2 = card.Y + 200.0f;

            Ux.DrawSpaced(g, Loc.T("settings.language"), labelFont, Ux.TextDim, x, row1 + 13, 1.5f);
            Ux.DrawSpaced(g, Loc.T("settings.theme"), labelFont, Ux.TextDim, x, row2 + 13, 1.5f);

            rectEn = new RectangleF(optionsX, row1, 158, 40);
            rectRu = new RectangleF(optionsX + 170, row1, 158, 40);
            rectDark = new RectangleF(optionsX, row2, 158, 40);
            rectLight = new RectangleF(optionsX + 170, row2, 158, 40);

            DrawOption(g, rectEn, Loc.T("settings.english"), Loc.LanguageCode == "en", 0);
            DrawOption(g, rectRu, Loc.T("settings.russian"), Loc.LanguageCode == "ru", 1);
            DrawOption(g, rectDark, Loc.T("settings.dark"), !Ux.IsLight, 2);
            DrawOption(g, rectLight, Loc.T("settings.light"), Ux.IsLight, 3);

            using (SolidBrush note = new SolidBrush(Ux.TextDim))
                g.DrawString(Loc.T("settings.auto_saved"), noteFont, note,
                    new RectangleF(card.X, card.Y + 262, card.Width, 16), Ux.FmtCenter);

            rectDone = new RectangleF(card.X + (card.Width - 190) / 2.0f, card.Y + 292, 190, 44);
            OverlayChrome.Button(g, rectDone, Loc.T("settings.done"), hoverIndex == 4, pressedIndex == 4, Ux.Accent);

            rectClose = new RectangleF(card.Right - 42, card.Y + 20, 26, 26);
            if (hoverIndex == 5)
                Ux.FillRound(g, rectClose, 13.0f, Color.FromArgb(35, Ux.Coral));
            using (Pen pen = new Pen(hoverIndex == 5 ? Ux.Coral : Ux.TextDim, 1.4f))
            {
                g.DrawLine(pen, rectClose.X + 9, rectClose.Y + 9, rectClose.Right - 9, rectClose.Bottom - 9);
                g.DrawLine(pen, rectClose.Right - 9, rectClose.Y + 9, rectClose.X + 9, rectClose.Bottom - 9);
            }
        }

        private void DrawOption(Graphics g, RectangleF rect, string text, bool active, int index)
        {
            Color top;
            Color bottom;
            Color border;
            Color textColor;

            if (active)
            {
                top = Ux.PrimaryTop;
                bottom = Ux.PrimaryBottom;
                border = Ux.PrimaryBorder;
                textColor = Ux.PrimaryText;
            }
            else
            {
                top = Ux.GhostTop;
                bottom = Ux.GhostBottom;
                border = Ux.GhostBorder;
                textColor = Ux.GhostText;
                if (hoverIndex == index)
                {
                    top = Ux.GhostHoverTop;
                    bottom = Ux.GhostHoverBottom;
                    border = Ux.GhostHoverBorder;
                    textColor = Ux.GhostHoverText;
                }
            }

            if (hoverIndex == index)
                Ux.Glow(g, rect, 10.0f, Ux.Accent, 4, 55);

            Ux.FillRoundGradient(g, rect, 10.0f, top, bottom);
            Ux.StrokeRound(g, rect, 10.0f, border, 1.0f);

            string caption = text.ToUpperInvariant();
            float spacing = 1.2f;
            float w = Ux.MeasureSpaced(g, caption, optionFont, spacing);
            float h = optionFont.GetHeight(g);
            Ux.DrawSpaced(g, caption, optionFont, textColor,
                rect.X + (rect.Width - w) / 2.0f, rect.Y + (rect.Height - h) / 2.0f - 0.5f, spacing);
        }

        private int IndexAt(Point point)
        {
            if (rectEn.Contains(point)) return 0;
            if (rectRu.Contains(point)) return 1;
            if (rectDark.Contains(point)) return 2;
            if (rectLight.Contains(point)) return 3;
            if (rectDone.Contains(point)) return 4;
            if (rectClose.Contains(point)) return 5;
            return -1;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            int index = IndexAt(e.Location);
            if (index != hoverIndex)
            {
                hoverIndex = index;
                Cursor = index >= 0 ? Cursors.Hand : Cursors.Default;
                Invalidate();
            }
            base.OnMouseMove(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            hoverIndex = -1;
            pressedIndex = -1;
            Cursor = Cursors.Default;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                pressedIndex = IndexAt(e.Location);
                Invalidate();
            }
            base.OnMouseDown(e);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && pressedIndex >= 0)
            {
                int index = IndexAt(e.Location);
                int pressed = pressedIndex;
                pressedIndex = -1;
                Invalidate();
                if (index == pressed)
                {
                    SoundFx.PlayClick();
                    if (index == 0 && OptionRequested != null)
                        OptionRequested(this, "en");
                    else if (index == 1 && OptionRequested != null)
                        OptionRequested(this, "ru");
                    else if (index == 2 && OptionRequested != null)
                        OptionRequested(this, "dark");
                    else if (index == 3 && OptionRequested != null)
                        OptionRequested(this, "light");
                    else if ((index == 4 || index == 5) && CloseRequested != null)
                        CloseRequested(this, EventArgs.Empty);
                }
            }
            base.OnMouseUp(e);
        }
    }
}
