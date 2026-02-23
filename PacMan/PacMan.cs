using System.Drawing;

public class Pacman
{
    public int X { get; private set; }
    public int Y { get; private set; }
    private int tileSize;
    private Map map;

    public int Lives { get; private set; } = 3;

    private int startX, startY;

    public Pacman(int startX, int startY, int tileSize, Map map)
    {
        X = this.startX = startX;
        Y = this.startY = startY;
        this.tileSize = tileSize;
        this.map = map;
    }

    public void Move(int dx, int dy)
    {
        int newX = X + dx;
        int newY = Y + dy;

        if (!map.IsWall(newX, newY))
        {
            X = newX;
            Y = newY;

            if (map.HasCoin(X, Y))
            {
                map.CollectCoin(X, Y);
            }
        }
    }

    public void LoseLife()
    {
        Lives--;
        ResetPosition();
    }

    public void ResetPosition()
    {
        X = startX;
        Y = startY;
    }

    public bool IsDead()
    {
        return Lives <= 0;
    }

    public void Draw(Graphics g)
    {
        Rectangle rect = new Rectangle(X * tileSize + 4, Y * tileSize + 4, tileSize - 8, tileSize - 8);
        g.FillEllipse(Brushes.Orange, rect);
    }
}
