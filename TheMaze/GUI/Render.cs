using System;
using System.Collections.Generic;
using System.Runtime;
using System.Text;
using TheMaze.Logic;

namespace TheMaze.GUI
{
    internal class Render
    {
        Dictionary<int, Brush> tileTypes = new Dictionary<int, Brush>();
        public static int TILE_SIZE;

        private Map maze;
        private Graphics graphics;
        
        public Render(Map maze, Graphics graphics)
        {
            this.maze = maze;
            this.graphics = graphics;
            InitializeBrushes();
        }

        public void DrawScreen()
        {
            int offsetX = (int)(graphics.VisibleClipBounds.Width - (maze.Width *  TILE_SIZE)) / 2;
            int offsetY = (int)(graphics.VisibleClipBounds.Height - (maze.Height * TILE_SIZE)) / 2;

            for (int i = 0; i < maze.Width; i++)
            {
                for (int j = 0; j < maze.Height; j++)
                {
                    Brush brush;

                    if (maze.IsWall(i, j))
                        brush = tileTypes[Map.WALL];
                    else
                        brush = tileTypes[Map.FLOOR];

                    graphics.FillRectangle(brush, offsetX + (i * TILE_SIZE), offsetY + (j * TILE_SIZE), TILE_SIZE, TILE_SIZE);
                }
            }
        }

        public void InitializeBrushes()
        {
            tileTypes.Add(Map.WALL, new SolidBrush(Color.Beige));
            tileTypes.Add(Map.FLOOR, new SolidBrush(Color.Chocolate));
        }

        public void DrawPlayer(Player player)
        {
            int offsetX = (int)(graphics.VisibleClipBounds.Width - (maze.Width * TILE_SIZE)) / 2;
            int offsetY = (int)(graphics.VisibleClipBounds.Height - (maze.Height * TILE_SIZE)) / 2;

            graphics.FillRectangle(Brushes.MistyRose, 
                offsetX + player.Position.x * TILE_SIZE, offsetY + player.Position.y * TILE_SIZE, 
                (int)(TILE_SIZE * 0.5), (int)(TILE_SIZE * 0.5));
        }
    }
}
