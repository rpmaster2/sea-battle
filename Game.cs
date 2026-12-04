using System;
using System.Collections.Generic;
using System.Drawing;

namespace SeaBattle
{
    public enum CellState
    {
        Empty,
        Ship,
        Hit,
        Miss,
        Sunk
    }

    public enum ShotResult
    {
        Invalid,
        Miss,
        Hit,
        Sunk
    }

    public enum StatusTone
    {
        Player,
        Enemy,
        Neutral,
        Success
    }

    public class Ship
    {
        public int X;
        public int Y;
        public int Size;
        public bool Horizontal;
        public int Hits;
        public readonly List<Point> Cells;

        public Ship(int x, int y, int size, bool horizontal)
        {
            X = x;
            Y = y;
            Size = size;
            Horizontal = horizontal;
            Hits = 0;
            Cells = new List<Point>(size);
            for (int i = 0; i < size; i++)
            {
                if (horizontal)
                    Cells.Add(new Point(x + i, y));
                else
                    Cells.Add(new Point(x, y + i));
            }
        }

        public bool IsSunk
        {
            get { return Hits >= Size; }
        }

        public bool Contains(int x, int y)
        {
            for (int i = 0; i < Cells.Count; i++)
            {
                if (Cells[i].X == x && Cells[i].Y == y)
                    return true;
            }
            return false;
        }
    }

    public class GameStats
    {
        public int Shots;
        public int Hits;

        public double Accuracy
        {
            get
            {
                if (Shots <= 0)
                    return 0.0;
                return 100.0 * (double)Hits / (double)Shots;
            }
        }

        public void Reset()
        {
            Shots = 0;
            Hits = 0;
        }
    }

    public class ShipMark
    {
        public int Size;
        public bool Sunk;

        public ShipMark(int size, bool sunk)
        {
            Size = size;
            Sunk = sunk;
        }
    }

    public class GameResult
    {
        public bool Victory;
        public GameStats PlayerStats;
        public GameStats EnemyStats;
        public int DurationSeconds;
        public List<ShipMark> PlayerFleet;
        public List<ShipMark> EnemyFleet;
    }

    public class Board
    {
        public const int N = 10;
        private const string Letters = "АБВГДЕЖЗИК";

        public CellState[,] Cells;
        public List<Ship> Ships;

        public Board()
        {
            Cells = new CellState[N, N];
            Ships = new List<Ship>();
        }

        public void Clear()
        {
            for (int y = 0; y < N; y++)
            {
                for (int x = 0; x < N; x++)
                    Cells[x, y] = CellState.Empty;
            }
            Ships.Clear();
        }

        public bool CanPlace(int x, int y, int size, bool horizontal)
        {
            int dx = horizontal ? 1 : 0;
            int dy = horizontal ? 0 : 1;
            int ex = x + dx * (size - 1);
            int ey = y + dy * (size - 1);

            if (x < 0 || y < 0 || ex >= N || ey >= N)
                return false;

            int sx = Math.Max(0, x - 1);
            int sy = Math.Max(0, y - 1);
            int fx = Math.Min(N - 1, ex + 1);
            int fy = Math.Min(N - 1, ey + 1);

            for (int j = sy; j <= fy; j++)
            {
                for (int i = sx; i <= fx; i++)
                {
                    if (Cells[i, j] != CellState.Empty)
                        return false;
                }
            }
            return true;
        }

        public Ship Place(int x, int y, int size, bool horizontal)
        {
            Ship ship = new Ship(x, y, size, horizontal);
            for (int i = 0; i < ship.Cells.Count; i++)
            {
                Point p = ship.Cells[i];
                Cells[p.X, p.Y] = CellState.Ship;
            }
            Ships.Add(ship);
            return ship;
        }

        public void Remove(Ship ship)
        {
            if (ship == null)
                return;
            for (int i = 0; i < ship.Cells.Count; i++)
            {
                Point p = ship.Cells[i];
                if (p.X >= 0 && p.Y >= 0 && p.X < N && p.Y < N)
                    Cells[p.X, p.Y] = CellState.Empty;
            }
            Ships.Remove(ship);
        }

        public Ship ShipAt(int x, int y)
        {
            for (int i = 0; i < Ships.Count; i++)
            {
                if (Ships[i].Contains(x, y))
                    return Ships[i];
            }
            return null;
        }

        public int ShipsRemaining
        {
            get
            {
                int n = 0;
                for (int i = 0; i < Ships.Count; i++)
                {
                    if (!Ships[i].IsSunk)
                        n++;
                }
                return n;
            }
        }

        public int ShipsSunk
        {
            get { return Ships.Count - ShipsRemaining; }
        }

        public bool AllSunk
        {
            get
            {
                if (Ships.Count == 0)
                    return false;
                for (int i = 0; i < Ships.Count; i++)
                {
                    if (!Ships[i].IsSunk)
                        return false;
                }
                return true;
            }
        }

        public bool IsUnknown(int x, int y)
        {
            if (x < 0 || y < 0 || x >= N || y >= N)
                return false;
            CellState s = Cells[x, y];
            return s == CellState.Empty || s == CellState.Ship;
        }

        public ShotResult Shoot(int x, int y, out Ship hitShip)
        {
            hitShip = null;
            if (x < 0 || y < 0 || x >= N || y >= N)
                return ShotResult.Invalid;

            CellState s = Cells[x, y];
            if (s == CellState.Miss || s == CellState.Hit || s == CellState.Sunk)
                return ShotResult.Invalid;

            if (s == CellState.Empty)
            {
                Cells[x, y] = CellState.Miss;
                return ShotResult.Miss;
            }

            hitShip = ShipAt(x, y);
            if (hitShip == null)
            {
                Cells[x, y] = CellState.Miss;
                return ShotResult.Miss;
            }

            hitShip.Hits++;
            if (hitShip.IsSunk)
            {
                for (int i = 0; i < hitShip.Cells.Count; i++)
                {
                    Point p = hitShip.Cells[i];
                    Cells[p.X, p.Y] = CellState.Sunk;
                }
                MarkAround(hitShip);
                return ShotResult.Sunk;
            }

            Cells[x, y] = CellState.Hit;
            return ShotResult.Hit;
        }

        private void MarkAround(Ship ship)
        {
            for (int i = 0; i < ship.Cells.Count; i++)
            {
                Point p = ship.Cells[i];
                for (int dy = -1; dy <= 1; dy++)
                {
                    for (int dx = -1; dx <= 1; dx++)
                    {
                        if (dx == 0 && dy == 0)
                            continue;
                        int nx = p.X + dx;
                        int ny = p.Y + dy;
                        if (nx < 0 || ny < 0 || nx >= N || ny >= N)
                            continue;
                        if (Cells[nx, ny] == CellState.Empty)
                            Cells[nx, ny] = CellState.Miss;
                    }
                }
            }
        }

        public void Randomize(int[] sizes, Random rng)
        {
            for (int attempt = 0; attempt < 400; attempt++)
            {
                Clear();
                bool failed = false;
                for (int i = 0; i < sizes.Length; i++)
                {
                    if (!PlaceRandomShip(sizes[i], rng))
                    {
                        failed = true;
                        break;
                    }
                }
                if (!failed)
                    return;
            }
            // Extremely unlikely fallback: keep retrying with a clear board.
            Clear();
            for (int i = 0; i < sizes.Length; i++)
                PlaceRandomShip(sizes[i], rng);
        }

        private bool PlaceRandomShip(int size, Random rng)
        {
            for (int attempt = 0; attempt < 500; attempt++)
            {
                bool horizontal = rng.Next(2) == 0;
                int maxX = horizontal ? N - size : N - 1;
                int maxY = horizontal ? N - 1 : N - size;
                int x = rng.Next(maxX + 1);
                int y = rng.Next(maxY + 1);
                if (CanPlace(x, y, size, horizontal))
                {
                    Place(x, y, size, horizontal);
                    return true;
                }
            }
            return false;
        }

        public List<int> RemainingSizes()
        {
            List<int> result = new List<int>(Ships.Count);
            for (int i = 0; i < Ships.Count; i++)
            {
                if (!Ships[i].IsSunk)
                    result.Add(Ships[i].Size);
            }
            result.Sort();
            result.Reverse();
            return result;
        }

        public static string Coord(int x, int y)
        {
            if (x < 0 || y < 0 || x >= N || y >= N)
                return "?";
            return Letters.Substring(x, 1) + "-" + (y + 1).ToString();
        }
    }

    /// <summary>
    /// Probability-density battleship AI. It only uses information that is
    /// visible on the board: misses, hits and sunk ships. The remaining fleet
    /// composition is derived from the ships that were already sunk.
    /// </summary>
    public class AiShooter
    {
        private readonly Random rng;

        public AiShooter(Random random)
        {
            rng = random;
        }

        public Point Choose(Board board)
        {
            List<int> sizes = board.RemainingSizes();
            double[,] score = new double[Board.N, Board.N];
            bool[,] blocked = new bool[Board.N, Board.N];

            bool hasUnresolvedHits = false;
            for (int y = 0; y < Board.N; y++)
            {
                for (int x = 0; x < Board.N; x++)
                {
                    CellState s = board.Cells[x, y];
                    blocked[x, y] = (s == CellState.Miss || s == CellState.Sunk);
                    if (s == CellState.Hit)
                        hasUnresolvedHits = true;
                }
            }

            for (int si = 0; si < sizes.Count; si++)
            {
                int size = sizes[si];
                for (int orientation = 0; orientation < 2; orientation++)
                {
                    bool horizontal = orientation == 0;
                    int maxX = horizontal ? Board.N - size : Board.N - 1;
                    int maxY = horizontal ? Board.N - 1 : Board.N - size;
                    for (int y = 0; y <= maxY; y++)
                    {
                        for (int x = 0; x <= maxX; x++)
                        {
                            int hits = CountPlacementHits(board, blocked, x, y, size, horizontal);
                            if (hits < 0)
                                continue;
                            if (hasUnresolvedHits && hits == 0)
                                continue;

                            double weight = 1.0 + hits * 7.0;

                            for (int i = 0; i < size; i++)
                            {
                                int cx = horizontal ? x + i : x;
                                int cy = horizontal ? y : y + i;
                                CellState cell = board.Cells[cx, cy];
                                if (cell == CellState.Empty || cell == CellState.Ship)
                                    score[cx, cy] += weight;
                            }
                        }
                    }
                }
            }

            double best = -1.0;
            List<Point> candidates = new List<Point>();
            for (int y = 0; y < Board.N; y++)
            {
                for (int x = 0; x < Board.N; x++)
                {
                    if (!board.IsUnknown(x, y))
                        continue;
                    double value = score[x, y];
                    if (value > best + 0.0001)
                    {
                        best = value;
                        candidates.Clear();
                        candidates.Add(new Point(x, y));
                    }
                    else if (Math.Abs(value - best) <= 0.0001)
                    {
                        candidates.Add(new Point(x, y));
                    }
                }
            }

            if (candidates.Count == 0)
                return FirstUnknown(board);

            // A little unpredictability. Most of the time the densest cell is
            // chosen; occasionally pick a strong runner-up.
            if (best > 0.0 && rng.NextDouble() < 0.13)
            {
                List<Point> wide = new List<Point>();
                for (int y = 0; y < Board.N; y++)
                {
                    for (int x = 0; x < Board.N; x++)
                    {
                        if (!board.IsUnknown(x, y))
                            continue;
                        if (score[x, y] >= best * 0.88)
                            wide.Add(new Point(x, y));
                    }
                }
                if (wide.Count > 0)
                    return wide[rng.Next(wide.Count)];
            }

            return candidates[rng.Next(candidates.Count)];
        }

        private static int CountPlacementHits(Board board, bool[,] blocked, int x, int y, int size, bool horizontal)
        {
            int hits = 0;
            for (int i = 0; i < size; i++)
            {
                int cx = horizontal ? x + i : x;
                int cy = horizontal ? y : y + i;
                if (blocked[cx, cy])
                    return -1;
                if (board.Cells[cx, cy] == CellState.Hit)
                    hits++;
            }
            return hits;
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
    }
}
