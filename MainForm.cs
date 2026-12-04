using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace SeaBattle
{
    public class MainForm : Form, IMessageFilter
    {
        private enum Phase
        {
            Placement,
            PlayerTurn,
            AiThinking,
            AiAiming,
            AiAfterShot,
            GameOver
        }

        private static readonly int[] FleetSizes = new int[] { 4, 3, 3, 2, 2, 2, 1, 1, 1, 1 };

        private readonly Board playerBoard;
        private readonly Board enemyBoard;
        private readonly GameStats playerStats;
        private readonly GameStats enemyStats;
        private readonly Random rng;
        private readonly AiShooter ai;
        private readonly Timer gameTimer;

        private BoardView boardPlayer;
        private BoardView boardEnemy;
        private FooterView footer;
        private ResultView resultView;
        private HelpView helpView;

        private Phase phase;
        private bool paused;
        private bool helpOpen;
        private int pauseStart;
        private int battleStart;
        private int battleEnd;
        private int aiNextAt;
        private int aiTargetX;
        private int aiTargetY;
        private bool aiHitLast;
        private int lastAiX;
        private int lastAiY;
        private int gameOverAt;
        private bool resultQueued;
        private int confirmUntil;
        private int tickCounter;

        private bool dragging;
        private int dragSize;
        private bool dragHorizontal;
        private Ship dragOriginal;
        private Point lastDragScreen;

        private RectangleF helpRect;
        private RectangleF phaseRect;
        private bool helpHover;

        private Bitmap backgroundCache;

        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int size);

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            // Dark window chrome on Windows 10/11. On Windows XP dwmapi.dll
            // is absent, so the call is silently ignored.
            try
            {
                int enabled = 1;
                if (DwmSetWindowAttribute(Handle, 20, ref enabled, 4) != 0)
                    DwmSetWindowAttribute(Handle, 19, ref enabled, 4);
                int caption = unchecked((int)0x00301E0A); // #0A1E30, COLORREF
                DwmSetWindowAttribute(Handle, 35, ref caption, 4);
                int text = unchecked((int)0x00FCF5E7); // #E7F5FC
                DwmSetWindowAttribute(Handle, 36, ref text, 4);
                int border = unchecked((int)0x00573B17); // #173B57
                DwmSetWindowAttribute(Handle, 34, ref border, 4);
            }
            catch
            {
            }
        }

        public MainForm()
        {
            Ux.Init();

            playerBoard = new Board();
            enemyBoard = new Board();
            playerStats = new GameStats();
            enemyStats = new GameStats();
            rng = new Random();
            ai = new AiShooter(rng);
            gameTimer = new Timer();
            gameTimer.Interval = 40;
            gameTimer.Tick += new EventHandler(gameTimer_Tick);

            AutoScaleMode = AutoScaleMode.None;
            Text = "Морской бой — классическая дуэль";
            BackColor = Ux.BgTop;
            ClientSize = new Size(980, 680);
            MinimumSize = new Size(956, 690);
            StartPosition = FormStartPosition.CenterScreen;
            KeyPreview = true;
            DoubleBuffered = true;
            SetStyle(ControlStyles.UserPaint, true);
            SetStyle(ControlStyles.AllPaintingInWmPaint, true);
            SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
            SetStyle(ControlStyles.ResizeRedraw, true);
            SetStyle(ControlStyles.SupportsTransparentBackColor, true);

            try
            {
                Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            }
            catch
            {
            }

            CreateControls();
            LayoutUi();
            ResetGame();
            Application.AddMessageFilter(this);
            gameTimer.Start();
        }

        private void CreateControls()
        {
            boardPlayer = new BoardView(playerBoard, false);
            boardEnemy = new BoardView(enemyBoard, true);

            boardPlayer.Title = "ВАШ ФЛОТ";
            boardPlayer.Subtitle = "ЛИНИЯ ОБОРОНЫ";
            boardEnemy.Title = "ФЛОТ ПРОТИВНИКА";
            boardEnemy.Subtitle = "СЕКТОР ПОИСКА";

            boardPlayer.CellClicked += new EventHandler<CellEventArgs>(boardPlayer_CellClicked);
            boardPlayer.ShipPicked += new EventHandler<ShipPickedEventArgs>(boardPlayer_ShipPicked);
            boardEnemy.CellClicked += new EventHandler<CellEventArgs>(boardEnemy_CellClicked);

            footer = new FooterView();
            footer.RandomRequested += new EventHandler(footer_RandomRequested);
            footer.ClearRequested += new EventHandler(footer_ClearRequested);
            footer.StartRequested += new EventHandler(footer_StartRequested);
            footer.RulesRequested += new EventHandler(footer_RulesRequested);
            footer.NewGameRequested += new EventHandler(footer_NewGameRequested);
            footer.ShipPicked += new EventHandler<ShipPickedEventArgs>(footer_ShipPicked);

            resultView = new ResultView();
            resultView.NewGameRequested += new EventHandler(resultView_NewGameRequested);

            helpView = new HelpView();
            helpView.CloseRequested += new EventHandler(helpView_CloseRequested);

            Controls.Add(boardPlayer);
            Controls.Add(boardEnemy);
            Controls.Add(footer);
            Controls.Add(resultView);
            Controls.Add(helpView);
        }

        private Rectangle ContentRect
        {
            get
            {
                int w = 900;
                int h = 640;
                int x = (ClientSize.Width - w) / 2;
                int y = (ClientSize.Height - h) / 2;
                if (x < 0) x = 0;
                if (y < 0) y = 0;
                return new Rectangle(x, y, w, h);
            }
        }

        private void LayoutUi()
        {
            if (boardPlayer == null)
                return;
            Rectangle c = ContentRect;

            boardPlayer.Bounds = new Rectangle(c.X + 48, c.Y + 66, 388, 448);
            boardEnemy.Bounds = new Rectangle(c.X + 464, c.Y + 66, 388, 448);
            footer.Bounds = new Rectangle(c.X, c.Y + 526, 900, 100);

            int overlayY = c.Y + 62;
            int overlayH = c.Bottom - overlayY;
            if (overlayH < 100) overlayH = 100;
            resultView.Bounds = new Rectangle(c.X, overlayY, 900, overlayH);
            helpView.Bounds = new Rectangle(c.X, overlayY, 900, overlayH);

            helpRect = new RectangleF(c.Right - 38, c.Y + 17, 32, 32);
            phaseRect = new RectangleF(c.Right - 38 - 12 - 158, c.Y + 18, 158, 30);
        }

        private static int Now
        {
            get { return Environment.TickCount; }
        }

        private static bool Reached(int now, int target)
        {
            return unchecked(now - target) >= 0;
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (backgroundCache != null)
            {
                backgroundCache.Dispose();
                backgroundCache = null;
            }
            LayoutUi();
            Invalidate();
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            if (ClientSize.Width <= 0 || ClientSize.Height <= 0)
                return;
            if (backgroundCache == null || backgroundCache.Width != ClientSize.Width ||
                backgroundCache.Height != ClientSize.Height)
            {
                RenderBackground();
            }
            if (backgroundCache != null)
                e.Graphics.DrawImageUnscaled(backgroundCache, 0, 0);
        }

        private void RenderBackground()
        {
            if (ClientSize.Width <= 0 || ClientSize.Height <= 0)
                return;
            Bitmap bitmap = new Bitmap(ClientSize.Width, ClientSize.Height, PixelFormat.Format32bppPArgb);
            using (Graphics g = Graphics.FromImage(bitmap))
            {
                Ux.DrawBackdrop(g, ClientSize);
            }
            if (backgroundCache != null)
                backgroundCache.Dispose();
            backgroundCache = bitmap;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Ux.Prepare(e.Graphics);
            DrawHeader(e.Graphics);
        }

        private void DrawHeader(Graphics g)
        {
            Rectangle c = ContentRect;
            Color accent = Ux.Accent;
            float iconCx = c.X + 27.0f;
            float iconCy = c.Y + 30.0f;

            using (GraphicsPath glowPath = new GraphicsPath())
            {
                glowPath.AddEllipse(iconCx - 34, iconCy - 34, 68, 68);
                using (PathGradientBrush glow = new PathGradientBrush(glowPath))
                {
                    glow.CenterColor = Color.FromArgb(46, accent);
                    Color[] surround = new Color[] { Color.FromArgb(0, accent) };
                    glow.SurroundColors = surround;
                    g.FillPath(glow, glowPath);
                }
            }

            using (SolidBrush fill = new SolidBrush(Color.FromArgb(14, 42, 61)))
                g.FillEllipse(fill, iconCx - 21, iconCy - 21, 42, 42);
            using (Pen ring = new Pen(Color.FromArgb(130, accent), 1.0f))
            {
                g.DrawEllipse(ring, iconCx - 20, iconCy - 20, 40, 40);
                g.DrawEllipse(ring, iconCx - 13, iconCy - 13, 26, 26);
                g.DrawEllipse(ring, iconCx - 5, iconCy - 5, 10, 10);
            }
            using (Pen cross = new Pen(Color.FromArgb(52, accent), 1.0f))
            {
                g.DrawLine(cross, iconCx - 18, iconCy, iconCx + 18, iconCy);
                g.DrawLine(cross, iconCx, iconCy - 18, iconCx, iconCy + 18);
            }
            double angle = -38.0 * Math.PI / 180.0;
            using (Pen sweep = new Pen(Color.FromArgb(220, accent), 1.4f))
                g.DrawLine(sweep, iconCx, iconCy,
                    iconCx + (float)Math.Cos(angle) * 19.0f,
                    iconCy + (float)Math.Sin(angle) * 19.0f);
            using (SolidBrush dot = new SolidBrush(accent))
            {
                g.FillEllipse(dot, iconCx + 7, iconCy - 11, 4, 4);
                g.FillEllipse(dot, iconCx - 9, iconCy + 7, 3, 3);
            }

            using (SolidBrush brush = new SolidBrush(Ux.Ink))
                g.DrawString("МОРСКОЙ БОЙ", Ux.Display(20.0f, FontStyle.Bold), brush,
                    c.X + 58, c.Y + 5, Ux.FmtTypographic);
            Ux.DrawSpaced(g, "КЛАССИЧЕСКАЯ МОРСКАЯ ДУЭЛЬ", Ux.Body(6.6f, FontStyle.Bold),
                Ux.TextFaint, c.X + 60, c.Y + 40, 1.65f);

            using (Pen divider = new Pen(Color.FromArgb(30, 71, 128, 155), 1.0f))
                g.DrawLine(divider, c.X, c.Y + 61, c.Right, c.Y + 61);

            Color dotColor;
            string phaseLabel = PhaseLabel(out dotColor);
            Ux.FillRound(g, phaseRect, 15.0f, Color.FromArgb(15, 39, 57));
            Ux.StrokeRound(g, phaseRect, 15.0f, Color.FromArgb(38, 77, 104), 1.0f);
            using (SolidBrush dotGlow = new SolidBrush(Color.FromArgb(30, dotColor)))
                g.FillEllipse(dotGlow, phaseRect.X + 13, phaseRect.Y + 10, 10, 10);
            using (SolidBrush dot = new SolidBrush(dotColor))
                g.FillEllipse(dot, phaseRect.X + 16, phaseRect.Y + 13, 4, 4);
            Ux.DrawSpaced(g, phaseLabel, Ux.Body(6.7f, FontStyle.Bold), Ux.TextSoft,
                phaseRect.X + 28, phaseRect.Y + 9, 1.45f);

            if (helpHover)
                Ux.Glow(g, helpRect, 16.0f, Ux.Accent, 5, 75);
            Ux.FillRound(g, helpRect, 16.0f, Color.FromArgb(15, 39, 57));
            Ux.StrokeRound(g, helpRect, 16.0f, helpHover ? Color.FromArgb(160, Ux.Accent) : Color.FromArgb(42, 82, 110), 1.0f);
            using (SolidBrush question = new SolidBrush(helpHover ? Ux.AccentSoft : Ux.TextSoft))
                g.DrawString("?", Ux.Display(10.5f, FontStyle.Bold), question, helpRect, Ux.FmtCenter);
        }

        private string PhaseLabel(out Color dotColor)
        {
            if (helpOpen)
            {
                dotColor = Ux.Amber;
                return "ПАУЗА";
            }
            if (resultView != null && resultView.Visible)
            {
                dotColor = Ux.TextDim;
                return "ЗАВЕРШЕНО";
            }
            switch (phase)
            {
                case Phase.PlayerTurn:
                    dotColor = Ux.Accent;
                    return "ВАШ ХОД";
                case Phase.AiThinking:
                case Phase.AiAiming:
                case Phase.AiAfterShot:
                    dotColor = Ux.Coral;
                    return "ХОД ИИ";
                case Phase.GameOver:
                    dotColor = Ux.TextDim;
                    return "ЗАВЕРШЕНО";
                default:
                    dotColor = Ux.Amber;
                    return "РАССТАНОВКА";
            }
        }

        private void InvalidateHeader()
        {
            Rectangle c = ContentRect;
            Invalidate(new Rectangle(0, 0, ClientSize.Width, Math.Min(ClientSize.Height, c.Y + 64)));
        }

        private void ResetGame()
        {
            CancelDrag(true);
            paused = false;
            helpOpen = false;
            pauseStart = 0;
            battleStart = 0;
            battleEnd = 0;
            aiNextAt = 0;
            aiHitLast = false;
            gameOverAt = 0;
            resultQueued = false;
            confirmUntil = 0;
            tickCounter = 0;
            lastAiX = -1;
            lastAiY = -1;

            helpView.Close();
            resultView.HideResult();
            boardPlayer.Visible = true;
            boardEnemy.Visible = true;
            footer.Visible = true;

            phase = Phase.Placement;
            playerBoard.Clear();
            enemyBoard.Clear();
            enemyBoard.Randomize(FleetSizes, rng);
            playerStats.Reset();
            enemyStats.Reset();

            boardPlayer.ClearEffects();
            boardEnemy.ClearEffects();
            boardPlayer.PlacementMode = true;
            boardPlayer.Interactive = false;
            boardPlayer.ShowHover = true;
            boardEnemy.PlacementMode = false;
            boardEnemy.Interactive = false;
            boardEnemy.ShowHover = false;
            boardEnemy.ShowRadar = true;
            boardEnemy.ClearTarget();
            boardPlayer.ClearTarget();

            footer.Mode = FooterView.FooterMode.Placement;
            footer.ArmNewGame(false);
            RefreshPlacementUi();
            UpdateInteractivity();
            InvalidateHeader();
            Invalidate();
        }

        private void RefreshPlacementUi()
        {
            int[] left = new int[5];
            left[4] = 1;
            left[3] = 2;
            left[2] = 3;
            left[1] = 4;

            for (int i = 0; i < playerBoard.Ships.Count; i++)
            {
                int size = playerBoard.Ships[i].Size;
                if (size >= 1 && size <= 4)
                    left[size]--;
            }

            List<int> remaining = new List<int>();
            for (int size = 4; size >= 1; size--)
            {
                for (int i = 0; i < left[size]; i++)
                    remaining.Add(size);
            }

            int placed = playerBoard.Ships.Count;
            bool complete = placed >= 10;
            string hint;
            if (dragging)
                hint = "R / ПКМ — поворот · отпустите корабль на поле";
            else if (complete)
                hint = "Флот готов. Нажмите «В бой».";
            else
                hint = "Перетащите корабли из дока · R / ПКМ — поворот";

            footer.Mode = FooterView.FooterMode.Placement;
            footer.SetPlacement(remaining, dragging ? dragSize : 0, complete, hint);

            boardPlayer.CountText = placed.ToString() + " / 10";
            boardPlayer.FooterLeft = "РАЗМЕЩЕНО: " + placed.ToString() + " / 10";
            boardPlayer.FooterRight = "ОСТАЛОСЬ: " + (10 - placed).ToString();
            boardEnemy.CountText = "10 / 10";
            boardEnemy.FooterLeft = "СЕКТОР ЗАКРЫТ";
            boardEnemy.FooterRight = "ОЖИДАНИЕ БОЯ";
        }

        private void StartBattle()
        {
            CancelDrag(true);
            if (playerBoard.Ships.Count != 10)
            {
                if (phase == Phase.Placement)
                    footer.SetPlacementHint("Сначала расставьте все корабли.");
                return;
            }

            phase = Phase.PlayerTurn;
            battleStart = Now;
            battleEnd = 0;
            playerStats.Reset();
            enemyStats.Reset();

            boardPlayer.PlacementMode = false;
            boardPlayer.Interactive = false;
            boardPlayer.ShowHover = false;
            boardPlayer.CountText = "10 / 10";

            boardEnemy.PlacementMode = false;
            boardEnemy.ShowRadar = false;
            boardEnemy.Interactive = true;
            boardEnemy.ShowHover = true;

            footer.Mode = FooterView.FooterMode.Battle;
            footer.ArmNewGame(false);
            confirmUntil = 0;
            SetPlayerTurnStatus("Выберите цель в секторе противника.");
            UpdateBattleUi();
            UpdateInteractivity();
            InvalidateHeader();
        }

        private void SetPlayerTurnStatus(string hint)
        {
            footer.SetBattleStatus("Ваш ход", hint, StatusTone.Player);
        }

        private void UpdateBattleUi()
        {
            int playerAlive = playerBoard.ShipsRemaining;
            int enemyAlive = enemyBoard.ShipsRemaining;
            boardPlayer.CountText = playerAlive.ToString() + " / 10";
            boardEnemy.CountText = enemyAlive.ToString() + " / 10";
            boardPlayer.FooterLeft = "ПОТЕРИ: " + (10 - playerAlive).ToString() + " / 10";
            boardPlayer.FooterRight = "ТОЧНОСТЬ ИИ: " + Ux.Percent(enemyStats.Accuracy);
            boardEnemy.FooterLeft = "ВЫСТРЕЛОВ: " + playerStats.Shots.ToString();
            boardEnemy.FooterRight = "ТОЧНОСТЬ: " + Ux.Percent(playerStats.Accuracy);
        }

        private void UpdateInteractivity()
        {
            bool shoot = phase == Phase.PlayerTurn && !paused && !helpOpen && !resultView.Visible;
            boardEnemy.Interactive = shoot;
            boardEnemy.ShowHover = shoot;
            boardPlayer.Interactive = false;
            boardPlayer.ShowHover = phase == Phase.Placement && !paused && !resultView.Visible;
            boardPlayer.PlacementMode = phase == Phase.Placement && !resultView.Visible;
        }

        private void boardEnemy_CellClicked(object sender, CellEventArgs e)
        {
            if (phase != Phase.PlayerTurn || paused || helpOpen || resultView.Visible || dragging)
                return;

            Point p = e.Cell;
            if (!enemyBoard.IsUnknown(p.X, p.Y))
            {
                footer.SetBattleStatus("Клетка уже обстреляна", "Выберите другую клетку.", StatusTone.Neutral);
                return;
            }

            Ship ship;
            ShotResult result = enemyBoard.Shoot(p.X, p.Y, out ship);
            if (result == ShotResult.Invalid)
                return;

            playerStats.Shots++;
            if (result == ShotResult.Hit || result == ShotResult.Sunk)
                playerStats.Hits++;

            boardEnemy.AddShotEffect(p, result != ShotResult.Miss, result == ShotResult.Sunk);
            UpdateBattleUi();

            string coord = Board.Coord(p.X, p.Y);
            if (enemyBoard.AllSunk)
            {
                if (result == ShotResult.Sunk)
                    footer.SetBattleStatus("Корабль противника потоплен", "Последний корабль уничтожен.", StatusTone.Success);
                EndGame(true);
                return;
            }

            if (result == ShotResult.Miss)
            {
                footer.SetBattleStatus("Мимо (" + coord + ")", "Ход переходит к противнику.", StatusTone.Enemy);
                BeginAiThinking("Мимо (" + coord + "). Противник выбирает цель...", 780);
            }
            else if (result == ShotResult.Sunk)
            {
                footer.SetBattleStatus("Корабль противника потоплен", "Попадание в " + coord + ". Стреляйте ещё.", StatusTone.Success);
                InvalidateHeader();
            }
            else
            {
                footer.SetBattleStatus("Попадание в " + coord, "Стреляйте ещё — ход остаётся у вас.", StatusTone.Player);
            }
        }

        private void boardPlayer_CellClicked(object sender, CellEventArgs e)
        {
            // The player's own board is never a target.
        }

        private void boardPlayer_ShipPicked(object sender, ShipPickedEventArgs e)
        {
            if (phase != Phase.Placement || dragging || e.Ship == null)
                return;
            Ship ship = e.Ship;
            playerBoard.Remove(ship);
            BeginDrag(ship.Size, ship.Horizontal, e.ScreenPoint, ship);
            RefreshPlacementUi();
        }

        private void footer_ShipPicked(object sender, ShipPickedEventArgs e)
        {
            if (phase != Phase.Placement || dragging)
                return;
            if (!HasUnplacedSize(e.Size))
                return;
            BeginDrag(e.Size, true, e.ScreenPoint, null);
        }

        private bool HasUnplacedSize(int size)
        {
            if (size < 1 || size > 4)
                return false;
            int total = size == 4 ? 1 : (size == 3 ? 2 : (size == 2 ? 3 : 4));
            int placed = 0;
            for (int i = 0; i < playerBoard.Ships.Count; i++)
            {
                if (playerBoard.Ships[i].Size == size)
                    placed++;
            }
            return placed < total;
        }

        private void BeginDrag(int size, bool horizontal, Point screenPoint, Ship original)
        {
            if (phase != Phase.Placement || dragging || !HasUnplacedSize(size))
                return;
            dragging = true;
            dragSize = size;
            dragHorizontal = horizontal;
            dragOriginal = original;
            lastDragScreen = screenPoint;
            boardPlayer.DragActive = true;
            Cursor = Cursors.SizeAll;
            Capture = true;
            UpdateDrag(screenPoint);
            RefreshPlacementUi();
            footer.SetPlacementHint("R / ПКМ — поворот · отпустите корабль на поле");
            InvalidateHeader();
        }

        private void UpdateDrag(Point screenPoint)
        {
            lastDragScreen = screenPoint;
            Point cell;
            if (!boardPlayer.CellAtScreen(screenPoint, out cell))
            {
                boardPlayer.ClearPreview();
                footer.SetPlacementHint("Отпустите на поле, чтобы разместить корабль · R / ПКМ — поворот");
                return;
            }

            if (dragHorizontal)
            {
                if (cell.X < 0) cell.X = 0;
                int max = 10 - dragSize;
                if (cell.X > max) cell.X = max;
            }
            else
            {
                if (cell.Y < 0) cell.Y = 0;
                int max = 10 - dragSize;
                if (cell.Y > max) cell.Y = max;
            }

            bool valid = playerBoard.CanPlace(cell.X, cell.Y, dragSize, dragHorizontal);
            boardPlayer.SetPreview(dragSize, dragHorizontal, cell, valid);
            footer.SetPlacementHint((valid ? "Можно поставить" : "Здесь занято") + " · " +
                Board.Coord(cell.X, cell.Y) + " · R / ПКМ — поворот");
        }

        private void ToggleDragRotation()
        {
            if (!dragging)
                return;
            dragHorizontal = !dragHorizontal;
            UpdateDrag(lastDragScreen);
        }

        private void EndDrag(Point screenPoint, bool canceled)
        {
            if (!dragging)
                return;

            Point cell;
            bool inside = boardPlayer.CellAtScreen(screenPoint, out cell);
            bool placedNew = false;
            bool invalidInside = false;

            if (!canceled && inside)
            {
                if (dragHorizontal)
                {
                    if (cell.X < 0) cell.X = 0;
                    int max = 10 - dragSize;
                    if (cell.X > max) cell.X = max;
                }
                else
                {
                    if (cell.Y < 0) cell.Y = 0;
                    int max = 10 - dragSize;
                    if (cell.Y > max) cell.Y = max;
                }

                if (playerBoard.CanPlace(cell.X, cell.Y, dragSize, dragHorizontal))
                {
                    playerBoard.Place(cell.X, cell.Y, dragSize, dragHorizontal);
                    placedNew = true;
                }
                else
                {
                    invalidInside = true;
                }
            }

            Ship original = dragOriginal;
            bool restoreOriginal = (canceled || invalidInside) && original != null;

            dragOriginal = null;
            dragging = false;
            boardPlayer.DragActive = false;
            boardPlayer.ClearPreview();
            Cursor = Cursors.Default;
            if (Capture)
                Capture = false;

            if (restoreOriginal && playerBoard.CanPlace(original.X, original.Y, original.Size, original.Horizontal))
                playerBoard.Place(original.X, original.Y, original.Size, original.Horizontal);

            RefreshPlacementUi();
            if (invalidInside && !placedNew)
                footer.SetPlacementHint("Здесь корабль не помещается. Попробуйте другое место.");
            else if (!canceled && !inside && original != null)
                footer.SetPlacementHint("Корабль возвращён в док.");
            InvalidateHeader();
        }

        private void CancelDrag(bool restoreOriginal)
        {
            if (!dragging)
                return;
            Point screen = lastDragScreen;
            EndDrag(screen, true);
        }

        private void footer_RandomRequested(object sender, EventArgs e)
        {
            if (phase != Phase.Placement)
                return;
            CancelDrag(true);
            playerBoard.Randomize(FleetSizes, rng);
            boardPlayer.ClearEffects();
            RefreshPlacementUi();
            footer.SetPlacementHint("Случайная расстановка готова. Можно начинать бой.");
        }

        private void footer_ClearRequested(object sender, EventArgs e)
        {
            if (phase != Phase.Placement)
                return;
            CancelDrag(true);
            playerBoard.Clear();
            boardPlayer.ClearEffects();
            RefreshPlacementUi();
            footer.SetPlacementHint("Поле очищено. Перетащите корабли из дока.");
        }

        private void footer_StartRequested(object sender, EventArgs e)
        {
            if (phase == Phase.Placement)
                StartBattle();
        }

        private void footer_RulesRequested(object sender, EventArgs e)
        {
            ShowHelp();
        }

        private void footer_NewGameRequested(object sender, EventArgs e)
        {
            if (phase == Phase.GameOver)
            {
                ResetGame();
                return;
            }
            if (confirmUntil == 0)
            {
                confirmUntil = Now + 2600;
                footer.ArmNewGame(true);
            }
            else
            {
                confirmUntil = 0;
                ResetGame();
            }
        }

        private void BeginAiThinking(string hint, int delay)
        {
            if (phase == Phase.GameOver)
                return;
            phase = Phase.AiThinking;
            aiNextAt = Now + delay;
            boardEnemy.Interactive = false;
            boardEnemy.ShowHover = false;
            boardPlayer.ClearTarget();
            footer.SetBattleStatus("Противник анализирует сектор", hint, StatusTone.Enemy);
            InvalidateHeader();
        }

        private void AdvanceAiThink()
        {
            Point target = ai.Choose(playerBoard);
            if (!playerBoard.IsUnknown(target.X, target.Y))
                target = FirstUnknown(playerBoard);
            aiTargetX = target.X;
            aiTargetY = target.Y;
            boardPlayer.SetTarget(target);
            phase = Phase.AiAiming;
            aiNextAt = Now + 470;
            footer.SetBattleStatus("Противник целится в " + Board.Coord(target.X, target.Y),
                "Залп через мгновение...", StatusTone.Enemy);
            InvalidateHeader();
        }

        private void AdvanceAiShot()
        {
            boardPlayer.ClearTarget();
            Ship ship;
            ShotResult result = playerBoard.Shoot(aiTargetX, aiTargetY, out ship);
            if (result == ShotResult.Invalid)
            {
                Point fallback = FirstUnknown(playerBoard);
                aiTargetX = fallback.X;
                aiTargetY = fallback.Y;
                result = playerBoard.Shoot(aiTargetX, aiTargetY, out ship);
            }
            if (result == ShotResult.Invalid)
            {
                phase = Phase.PlayerTurn;
                UpdateInteractivity();
                SetPlayerTurnStatus("Выберите цель в секторе противника.");
                return;
            }

            enemyStats.Shots++;
            bool hit = result == ShotResult.Hit || result == ShotResult.Sunk;
            if (hit)
                enemyStats.Hits++;
            aiHitLast = hit;
            lastAiX = aiTargetX;
            lastAiY = aiTargetY;

            boardPlayer.AddShotEffect(new Point(aiTargetX, aiTargetY), hit, result == ShotResult.Sunk);
            UpdateBattleUi();

            string coord = Board.Coord(aiTargetX, aiTargetY);
            if (result == ShotResult.Sunk)
            {
                footer.SetBattleStatus("Ваш корабль потоплен (" + coord + ")",
                    "Противник стреляет ещё раз.", StatusTone.Enemy);
                aiNextAt = Now + 1100;
            }
            else if (result == ShotResult.Hit)
            {
                footer.SetBattleStatus("Попадание в ваш корабль (" + coord + ")",
                    "Противник стреляет ещё раз.", StatusTone.Enemy);
                aiNextAt = Now + 950;
            }
            else
            {
                footer.SetBattleStatus("Противник промахнулся (" + coord + ")",
                    "Ход возвращается к вам.", StatusTone.Enemy);
                aiNextAt = Now + 900;
            }
            phase = Phase.AiAfterShot;

            if (playerBoard.AllSunk)
                EndGame(false);
        }

        private void AdvanceAiAfterShot()
        {
            if (playerBoard.AllSunk)
            {
                EndGame(false);
                return;
            }
            if (aiHitLast)
            {
                BeginAiThinking("Противник стреляет ещё раз.", 620);
            }
            else
            {
                phase = Phase.PlayerTurn;
                string hint = lastAiX >= 0
                    ? "Противник промахнулся (" + Board.Coord(lastAiX, lastAiY) + "). Выберите цель."
                    : "Выберите цель в секторе противника.";
                SetPlayerTurnStatus(hint);
                UpdateInteractivity();
                InvalidateHeader();
            }
        }

        private Point FirstUnknown(Board board)
        {
            for (int y = 0; y < Board.N; y++)
            {
                for (int x = 0; x < Board.N; x++)
                {
                    if (board.IsUnknown(x, y))
                        return new Point(x, y);
                }
            }
            return new Point(0, 0);
        }

        private void EndGame(bool victory)
        {
            if (phase == Phase.GameOver)
                return;
            phase = Phase.GameOver;
            battleEnd = Now;
            resultQueued = true;
            gameOverAt = Now + 1050;
            boardEnemy.Interactive = false;
            boardEnemy.ShowHover = false;
            boardPlayer.ShowHover = false;
            boardPlayer.ClearTarget();
            if (victory)
            {
                footer.SetBattleStatus("Флот противника уничтожен", "Партия завершена. Победа!", StatusTone.Success);
            }
            else
            {
                footer.SetBattleStatus("Ваш флот уничтожен", "Партия завершена. Поражение.", StatusTone.Enemy);
            }
            UpdateBattleUi();
            UpdateInteractivity();
            InvalidateHeader();
        }

        private GameResult BuildResult()
        {
            GameResult result = new GameResult();
            result.Victory = enemyBoard.AllSunk;
            result.PlayerStats = new GameStats();
            result.PlayerStats.Shots = playerStats.Shots;
            result.PlayerStats.Hits = playerStats.Hits;
            result.EnemyStats = new GameStats();
            result.EnemyStats.Shots = enemyStats.Shots;
            result.EnemyStats.Hits = enemyStats.Hits;
            int end = battleEnd != 0 ? battleEnd : Now;
            int seconds = (end - battleStart) / 1000;
            if (seconds < 0) seconds = 0;
            result.DurationSeconds = seconds;
            result.PlayerFleet = FleetMarks(playerBoard);
            result.EnemyFleet = FleetMarks(enemyBoard);
            return result;
        }

        private List<ShipMark> FleetMarks(Board board)
        {
            List<Ship> ships = new List<Ship>(board.Ships);
            ships.Sort(ShipSizeComparer);
            List<ShipMark> marks = new List<ShipMark>(ships.Count);
            for (int i = 0; i < ships.Count; i++)
                marks.Add(new ShipMark(ships[i].Size, ships[i].IsSunk));
            return marks;
        }

        private static int ShipSizeComparer(Ship a, Ship b)
        {
            return b.Size.CompareTo(a.Size);
        }

        private void ShowResult()
        {
            if (!resultQueued)
                return;
            resultQueued = false;
            GameResult result = BuildResult();
            boardPlayer.Visible = false;
            boardEnemy.Visible = false;
            footer.Visible = false;
            resultView.ShowResult(result);
            InvalidateHeader();
        }

        private void resultView_NewGameRequested(object sender, EventArgs e)
        {
            ResetGame();
        }

        private void ShowHelp()
        {
            if (helpOpen || resultView.Visible)
                return;
            CancelDrag(true);
            helpOpen = true;
            paused = true;
            pauseStart = Now;
            boardPlayer.Visible = false;
            boardEnemy.Visible = false;
            footer.Visible = false;
            helpView.Open();
            InvalidateHeader();
        }

        private void CloseHelp()
        {
            if (!helpOpen)
                return;
            int now = Now;
            int shift = unchecked(now - pauseStart);
            if (shift < 0) shift = 0;
            if (battleStart != 0 && battleEnd == 0)
                battleStart += shift;
            if (battleEnd != 0)
                battleEnd += shift;
            if (aiNextAt != 0)
                aiNextAt += shift;
            if (gameOverAt != 0 && resultQueued)
                gameOverAt += shift;

            paused = false;
            helpOpen = false;
            helpView.Close();
            boardPlayer.Visible = true;
            boardEnemy.Visible = true;
            footer.Visible = true;
            UpdateInteractivity();
            InvalidateHeader();
            Invalidate();
        }

        private void helpView_CloseRequested(object sender, EventArgs e)
        {
            CloseHelp();
        }

        private void ToggleHelp()
        {
            if (helpOpen)
                CloseHelp();
            else
                ShowHelp();
        }

        private void gameTimer_Tick(object sender, EventArgs e)
        {
            if (!Visible || WindowState == FormWindowState.Minimized)
                return;

            int now = Now;
            if (helpOpen)
            {
                if (helpView.NeedsAnimation)
                    helpView.Invalidate();
                return;
            }
            if (paused)
                return;

            if (phase == Phase.AiThinking && Reached(now, aiNextAt))
                AdvanceAiThink();
            else if (phase == Phase.AiAiming && Reached(now, aiNextAt))
                AdvanceAiShot();
            else if (phase == Phase.AiAfterShot && Reached(now, aiNextAt))
                AdvanceAiAfterShot();

            if (phase == Phase.GameOver && resultQueued && Reached(now, gameOverAt))
                ShowResult();

            if (confirmUntil != 0 && Reached(now, confirmUntil))
            {
                confirmUntil = 0;
                footer.ArmNewGame(false);
            }

            if (!resultView.Visible)
            {
                boardPlayer.Invalidate();
                boardEnemy.Invalidate();
            }
            if (footer.Visible && (tickCounter % 3) == 0)
                footer.Invalidate();
            if (resultView.Visible && resultView.NeedsAnimation)
                resultView.Invalidate();

            tickCounter++;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            if (dragging)
            {
                UpdateDrag(PointToScreen(e.Location));
                base.OnMouseMove(e);
                return;
            }

            bool hover = helpRect.Contains(e.Location);
            if (hover != helpHover)
            {
                helpHover = hover;
                Cursor = hover ? Cursors.Hand : Cursors.Default;
                InvalidateHeader();
            }
            base.OnMouseMove(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            if (helpHover)
            {
                helpHover = false;
                Cursor = Cursors.Default;
                InvalidateHeader();
            }
            base.OnMouseLeave(e);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (dragging && e.Button == MouseButtons.Right)
            {
                ToggleDragRotation();
                return;
            }
            if (!dragging && e.Button == MouseButtons.Left && helpRect.Contains(e.Location))
            {
                ToggleHelp();
                return;
            }
            base.OnMouseDown(e);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            if (dragging && e.Button == MouseButtons.Left)
            {
                EndDrag(PointToScreen(e.Location), false);
                return;
            }
            base.OnMouseUp(e);
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            if (dragging)
            {
                ToggleDragRotation();
                return;
            }
            base.OnMouseWheel(e);
        }

        protected override void OnMouseCaptureChanged(EventArgs e)
        {
            if (dragging && !Capture)
                CancelDrag(true);
            base.OnMouseCaptureChanged(e);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (dragging)
            {
                if (e.KeyCode == Keys.R)
                {
                    ToggleDragRotation();
                    e.Handled = true;
                    return;
                }
                if (e.KeyCode == Keys.Escape)
                {
                    CancelDrag(true);
                    e.Handled = true;
                    return;
                }
            }

            if (helpOpen)
            {
                if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Enter)
                {
                    CloseHelp();
                    e.Handled = true;
                }
                return;
            }

            if (resultView.Visible)
            {
                if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Space)
                {
                    ResetGame();
                    e.Handled = true;
                }
                return;
            }

            if (e.KeyCode == Keys.F1 || e.KeyCode == Keys.H)
            {
                ShowHelp();
                e.Handled = true;
                return;
            }

            if (e.KeyCode == Keys.Escape && confirmUntil != 0)
            {
                confirmUntil = 0;
                footer.ArmNewGame(false);
                e.Handled = true;
                return;
            }

            base.OnKeyDown(e);
        }

        public bool PreFilterMessage(ref Message m)
        {
            if (!dragging)
                return false;

            const int WM_MOUSEMOVE = 0x0200;
            const int WM_LBUTTONUP = 0x0202;
            const int WM_RBUTTONDOWN = 0x0204;
            const int WM_MOUSEWHEEL = 0x020A;
            const int WM_MOUSEHWHEEL = 0x020E;

            if (m.Msg == WM_MOUSEMOVE)
            {
                UpdateDrag(Cursor.Position);
                return true;
            }
            if (m.Msg == WM_LBUTTONUP)
            {
                EndDrag(Cursor.Position, false);
                return true;
            }
            if (m.Msg == WM_RBUTTONDOWN)
            {
                ToggleDragRotation();
                return true;
            }
            if (m.Msg == WM_MOUSEWHEEL || m.Msg == WM_MOUSEHWHEEL)
            {
                ToggleDragRotation();
                return true;
            }
            return false;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                Application.RemoveMessageFilter(this);
                gameTimer.Stop();
                gameTimer.Dispose();
                if (backgroundCache != null)
                {
                    backgroundCache.Dispose();
                    backgroundCache = null;
                }
            }
            base.Dispose(disposing);
        }
    }
}
