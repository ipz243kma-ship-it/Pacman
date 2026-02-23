using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace PacMan
{
    public class Renderer
    {
        private Map map;
        private int tileSize;

        public Renderer(Map map)
        {
            this.map = map;
            this.tileSize = map.TileSize;
        }

        public void DrawAll(Graphics g, Pacman pacman, List<Monster> monsters, Keys currentDirection, int mouthAngle)
        {
            DrawMap(g);
            DrawPacman(g, pacman, currentDirection, mouthAngle);
            DrawMonsters(g, monsters);
        }

        private void DrawMap(Graphics g)
        {
            map.Draw(g);
        }

        private void DrawPacman(Graphics g, Pacman pacman, Keys direction, int mouthAngle)
        {
            int x = pacman.X * tileSize;
            int y = pacman.Y * tileSize;
            Rectangle rect = new Rectangle(x, y, tileSize, tileSize);

            if (direction == Keys.None)
            {
                g.FillEllipse(Brushes.Yellow, rect);
                return;
            }

            int startAngle = 0;
            switch (direction)
            {
                case Keys.Right: startAngle = mouthAngle; break;
                case Keys.Left: startAngle = 180 + mouthAngle; break;
                case Keys.Up: startAngle = 270 + mouthAngle; break;
                case Keys.Down: startAngle = 90 + mouthAngle; break;
            }

            int sweepAngle = 360 - 2 * mouthAngle;
            g.FillPie(Brushes.Yellow, rect, startAngle, sweepAngle);
        }

        private void DrawMonsters(Graphics g, List<Monster> monsters)
        {
            foreach (var monster in monsters)
            {
                monster.Draw(g, tileSize);
            }
        }
    }
}
