using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

public class Monster
{
    public int X { get; private set; }
    public int Y { get; private set; }

    private int startX, startY;
    private Map map;
    private Keys currentDirection;
    private static Random random = new Random();

    private Image[] frames;
    private int currentFrame = 0;
    private int animationCounter = 0;
    private int animationSpeed = 10;

    private bool isChasing;

    public Image NormalImage { get; set; }
    public Image AlternateImage { get; set; }
    public Image CurrentImage { get; set; }

    public Monster(int startX, int startY, Map map, Image normal, Image alternate, bool isChasing = false)
    {
        this.startX = startX;
        this.startY = startY;
        this.map = map;
        this.isChasing = isChasing;

        X = startX;
        Y = startY;
        currentDirection = Keys.Left;

        NormalImage = normal;
        AlternateImage = alternate;
        CurrentImage = normal;

        frames = new Image[] { normal, alternate };
    }

    public void ResetPosition()
    {
        X = startX;
        Y = startY;
    }

    public void Move(int playerX, int playerY)
    {
        List<Keys> possibleDirections = new List<Keys>();

        AddDirectionIfPossible(Keys.Up, 0, -1, possibleDirections);
        AddDirectionIfPossible(Keys.Down, 0, 1, possibleDirections);
        AddDirectionIfPossible(Keys.Left, -1, 0, possibleDirections);
        AddDirectionIfPossible(Keys.Right, 1, 0, possibleDirections);

        Keys opposite = GetOppositeDirection(currentDirection);
        if (possibleDirections.Count > 1 && possibleDirections.Contains(opposite))
        {
            possibleDirections.Remove(opposite);
        }

        if (possibleDirections.Count > 0)
        {
            if (isChasing)
            {
                Keys bestDir = possibleDirections[0];
                int bestDist = int.MaxValue;

                foreach (var dir in possibleDirections)
                {
                    GetDirectionOffset(dir, out int dx, out int dy);
                    int nx = X + dx;
                    int ny = Y + dy;
                    int dist = Math.Abs(playerX - nx) + Math.Abs(playerY - ny);

                    if (dist < bestDist)
                    {
                        bestDist = dist;
                        bestDir = dir;
                    }
                }

                currentDirection = bestDir;
            }
            else
            {
                currentDirection = possibleDirections[random.Next(possibleDirections.Count)];
            }
        }

        GetDirectionOffset(currentDirection, out int dxMove, out int dyMove);

        if (!map.IsWall(X + dxMove, Y + dyMove))
        {
            X += dxMove;
            Y += dyMove;
        }
    }

    public void ResetImage()
    {
        CurrentImage = NormalImage;
    }

    private void AddDirectionIfPossible(Keys dir, int dx, int dy, List<Keys> list)
    {
        if (!map.IsWall(X + dx, Y + dy))
            list.Add(dir);
    }

    private void GetDirectionOffset(Keys direction, out int dx, out int dy)
    {
        dx = 0;
        dy = 0;
        switch (direction)
        {
            case Keys.Up: dy = -1; break;
            case Keys.Down: dy = 1; break;
            case Keys.Left: dx = -1; break;
            case Keys.Right: dx = 1; break;
        }
    }

    private Keys GetOppositeDirection(Keys direction)
    {
        switch (direction)
        {
            case Keys.Up: return Keys.Down;
            case Keys.Down: return Keys.Up;
            case Keys.Left: return Keys.Right;
            case Keys.Right: return Keys.Left;
            default: return Keys.None;
        }
    }

    public void Draw(Graphics g, int tileSize)
    {
        int px = X * tileSize;
        int py = Y * tileSize;

        g.DrawImage(CurrentImage, px, py, tileSize, tileSize); 

        animationCounter++;
        if (animationCounter >= animationSpeed)
        {
            animationCounter = 0;
            currentFrame = (currentFrame + 1) % frames.Length;
        }
    }
}
