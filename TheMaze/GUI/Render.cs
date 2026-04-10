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
        public const int TILE_TO_SCREEN_RATIO = 30;

        private Map maze;
        private Graphics graphics;
        
        public Render(Map maze, Graphics graphics, int windowWidth)
        {
            this.maze = maze;
            this.graphics = graphics;
            TILE_SIZE = windowWidth / TILE_TO_SCREEN_RATIO;
            InitializeBrushes();
        }

        public void DrawScreen()
        {
            for (int i = 0; i < maze.Width; i++)
            {
                for (int j = 0; j < maze.Height; j++)
                {
                    if (maze.IsWall(new Pos(i, j)))
                        graphics.FillRectangle(tileTypes[Map.WALL], i * TILE_SIZE, j * TILE_SIZE, TILE_SIZE, TILE_SIZE);
                    else
                        graphics.FillRectangle(tileTypes[Map.FLOOR], i * TILE_SIZE, j * TILE_SIZE, TILE_SIZE, TILE_SIZE);
                }
            }
        }

        public void InitializeBrushes()
        {
            tileTypes.Add(Map.WALL, new SolidBrush(Color.Beige));
            tileTypes.Add(Map.FLOOR, new SolidBrush(Color.Chocolate));
        }

    }
}
