using System;
using System.Drawing;

public class Map
{
    private int[,] grid;
    private int tileSize = 40;

    public int Rows => grid.GetLength(0);
    public int Cols => grid.GetLength(1);
    public int TileSize => tileSize;

    public enum TileType
    {
        Wall = 1,
        Coin = 0,
        PowerPellet = 2,
        Collected = 9
    }

    private bool IsPath(int x, int y)
    {
        return x >= 0 && y >= 0 && y < Rows && x < Cols && grid[y, x] != (int)TileType.Wall;
    }

    public Map()
    {
        LoadLevel(1);
    }

    public void Reset()
    {
        LoadLevel(1);
    }

    public void LoadLevel(int level)
    {
        if (level == 1)
        {
            grid = new int[,]
            {
                {1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1},
                {1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1},
                {1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1},
                {1,1,9,9,9,9,9,0,1,1,0,0,0,0,0,0,0,0,0,2,1},
                {1,1,9,1,1,1,1,0,1,1,1,1,0,1,1,0,1,1,1,0,1},
                {1,1,9,9,1,1,0,0,0,0,0,0,0,0,0,0,0,0,1,0,1},
                {1,1,1,9,1,1,0,1,0,1,9,9,9,1,0,1,1,0,1,0,1},
                {1,0,0,0,1,1,0,1,0,1,9,9,9,1,0,0,0,0,1,0,1},
                {1,0,0,0,1,1,0,0,0,1,1,1,1,1,0,1,1,0,0,0,1},
                {1,1,1,0,1,1,0,1,0,0,0,0,0,0,0,0,0,0,1,0,1},
                {1,1,1,0,0,0,0,1,0,1,1,0,0,1,1,1,1,0,1,0,1},
                {1,1,2,0,1,1,0,1,0,1,1,1,1,1,0,0,1,0,1,0,1},
                {1,1,1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1},
                {1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1}
            };
        }
        else if (level == 2)
        {
            grid = new int[,]
            {
                {1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1},
                {1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1},
                {1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1},
                {1,9,9,9,1,1,1,1,0,1,0,0,0,1,0,0,0,1,1,1,1},
                {1,0,1,0,0,0,0,0,0,1,0,1,0,1,0,1,0,0,0,1,1},
                {1,0,1,1,0,1,0,1,0,1,0,1,0,0,0,1,0,0,0,0,1},
                {1,0,1,0,0,1,0,1,0,0,9,9,9,1,0,0,0,1,1,0,1},
                {1,0,0,0,1,1,0,1,0,1,1,1,0,1,0,1,0,1,1,0,1},
                {1,0,1,0,0,0,0,0,0,0,0,1,0,1,0,1,0,0,0,0,1},
                {1,0,1,0,0,0,1,1,1,1,0,1,0,1,0,1,0,1,0,1,1},
                {1,0,1,0,1,0,0,1,1,0,0,0,0,1,0,1,0,0,0,1,1},
                {1,0,1,1,1,1,0,1,1,0,1,1,0,1,0,1,0,0,1,1,1},
                {1,0,0,0,0,0,0,0,0,0,1,1,0,1,0,0,0,1,1,1,1},
                {1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1}
            };
        }
        else if (level == 3)
        {
            grid = new int[,]
            {
    {1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1},
    {1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1},
    {1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1},
    {1,9,9,9,1,0,0,0,1,0,0,0,1,0,0,2,1,9,9,9,1},
    {1,0,1,0,0,1,1,0,1,0,1,0,1,0,1,1,0,0,1,0,1},
    {1,0,1,1,0,1,0,0,0,0,1,0,0,0,0,1,0,1,1,0,1},
    {1,0,0,0,0,1,0,1,1,0,9,9,9,2,0,1,0,0,0,0,1},
    {1,0,1,1,0,1,0,0,0,1,1,1,1,1,0,0,0,1,1,0,1},
    {1,0,1,0,0,0,0,1,0,0,0,1,0,0,0,1,0,0,0,0,1},
    {1,0,1,0,1,1,0,1,1,1,0,1,1,1,0,1,1,0,1,0,1},
    {1,0,1,0,1,2,0,0,1,0,0,0,1,0,0,0,1,0,1,0,1},
    {1,0,0,0,1,1,1,0,1,1,1,1,1,1,0,1,1,1,0,0,1},
    {1,1,1,0,0,0,0,0,0,1,0,0,0,0,0,0,0,0,2,1,1},
    {1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1}
            };
        }

    }

    public void Draw(Graphics g)
    {
        for (int y = 0; y < Rows; y++)
        {
            for (int x = 0; x < Cols; x++)
            {
                Rectangle rect = new Rectangle(x * tileSize, y * tileSize, tileSize, tileSize);
                int tile = grid[y, x];

                
                g.FillRectangle(Brushes.Black, rect);

                if (tile == (int)TileType.Wall)
                {
                    using (Pen thickPen = new Pen(Color.Blue, 4))
                    {
                        if (IsPath(x, y - 1))
                            g.DrawLine(thickPen, rect.Left, rect.Top, rect.Right, rect.Top);
                        if (IsPath(x, y + 1))
                            g.DrawLine(thickPen, rect.Left, rect.Bottom - 1, rect.Right, rect.Bottom - 1);
                        if (IsPath(x - 1, y))
                            g.DrawLine(thickPen, rect.Left, rect.Top, rect.Left, rect.Bottom);
                        if (IsPath(x + 1, y))
                            g.DrawLine(thickPen, rect.Right - 1, rect.Top, rect.Right - 1, rect.Bottom);
                    }
                }
                else if (tile == (int)TileType.Coin)
                {
                    int size = tileSize / 4;
                    int offset = (tileSize - size) / 2;
                    g.FillEllipse(Brushes.Yellow, rect.X + offset, rect.Y + offset, size, size);
                }
                else if (tile == (int)TileType.PowerPellet)
                {
                    int size = tileSize / 2;
                    int offset = (tileSize - size) / 2;
                    g.FillEllipse(Brushes.White, rect.X + offset, rect.Y + offset, size, size);
                }
            }
        }
    }

    public int this[int y, int x]
    {
        get => grid[y, x];
        set => grid[y, x] = value;
    }

    public bool IsWall(int x, int y)
    {
        if (x < 0 || y < 0 || y >= Rows || x >= Cols)
            return true;

        return grid[y, x] == (int)TileType.Wall;
    }

    public bool HasCoin(int x, int y) => grid[y, x] == (int)TileType.Coin;
    public bool HasPowerPellet(int x, int y) => grid[y, x] == (int)TileType.PowerPellet;

    public void CollectCoin(int x, int y)
    {
        if (HasCoin(x, y))
            grid[y, x] = (int)TileType.Collected;
    }

    public void CollectPowerPellet(int x, int y)
    {
        if (HasPowerPellet(x, y))
            grid[y, x] = (int)TileType.Collected;
    }

    public bool AllCoinsCollected()
    {
        for (int y = 0; y < Rows; y++)
            for (int x = 0; x < Cols; x++)
                if (grid[y, x] == (int)TileType.Coin)
                    return false;

        return true;
    }
}
