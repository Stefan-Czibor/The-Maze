using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime;
using System.Text;
using TheMaze.Logic;

namespace TheMaze.GUI
{
    internal class Render
    {
        private const int SIGHT_RADIUS = 8;
        private const int TRANSITION_RADIUS = 5;
        private const int MAX_FOG_ALPHA = 240;
        private const int HALF_FOG_ALPHA = 120;

        Dictionary<int, Brush> tileTypes = new Dictionary<int, Brush>();
        Dictionary<string, Pen> penTypes = new Dictionary<string, Pen>();
        public static int TILE_SIZE;
        private const int INVERTED_THICKNESS_WIDTH = 7;

        private Map maze;
        private Graphics graphics;

        public Render(Map maze, Graphics graphics)
        {
            this.maze = maze;
            this.graphics = graphics;
            InitializeBrushes();
            InitializePens();
        }

        public void DrawFog(Player player)
        {
            int offsetX = (int)(graphics.VisibleClipBounds.Width - (maze.Width * TILE_SIZE)) / 2;
            int offsetY = (int)(graphics.VisibleClipBounds.Height -  (maze.Height * TILE_SIZE)) / 2  ;

            using (Brush halfFogBrush = new SolidBrush(Color.FromArgb(HALF_FOG_ALPHA, 0, 0, 0)))
            using (Brush maxFogBrush = new SolidBrush(Color.FromArgb(MAX_FOG_ALPHA, 0, 0, 0)))
            {
                for (int i = 0; i < maze.Width; i++)
                {
                    for (int j = 0; j < maze.Height; j++)
                    {
                        int distanceX = Math.Abs(i - player.Position.x);
                        int distanceY = Math.Abs(j - player.Position.y);
                        double distance = Math.Sqrt(distanceX * distanceX + distanceY * distanceY);

                        Brush currentBrush;

                        // the player's close radius => no need to draw
                        if (distance <= TRANSITION_RADIUS)
                            continue;

                        // The transition zone
                        else if (distance <= SIGHT_RADIUS)
                            currentBrush = halfFogBrush;

                        else
                            currentBrush = maxFogBrush;

                        graphics.FillRectangle(currentBrush,
                            offsetX + i * TILE_SIZE,
                            offsetY + j * TILE_SIZE,
                            TILE_SIZE, TILE_SIZE);
                    }
                }
            }
        }

        public void DrawScreen(Player player)
        {

            // X, Y distance of the game window from the actual windows app window
            int offsetX = (int)(graphics.VisibleClipBounds.Width - (maze.Width * TILE_SIZE)) / 2;
            int offsetY = (int)(graphics.VisibleClipBounds.Height - (maze.Height * TILE_SIZE)) / 2;

            for (int i = 0; i < maze.Width; i++)
            {
                for (int j = 0; j < maze.Height; j++)
                {
                    Brush brush;

                    if (maze.grid[i, j] == Map.FLOOR)
                    {
                        // Player is attacking and the floor is in the attack radius
                        if (player.isAttacking &&
                            Math.Sqrt(
                                Math.Pow(i - player.Position.x, 2) +
                                Math.Pow(j - player.Position.y, 2)) <= Player.ATTACK_RADIUS)
                            brush = tileTypes[Map.ATTACK_FLOOR];
                        // player isn't attacking or isn't in the radius
                        else
                            brush = tileTypes[Map.FLOOR];
                    }
                    else if (maze.grid[i, j] == Map.END_POSITION)
                        brush = tileTypes[Map.END_POSITION];
                    else
                        brush = tileTypes[Map.WALL];

                    graphics.FillRectangle(brush, offsetX + (i * TILE_SIZE), offsetY + (j * TILE_SIZE), TILE_SIZE, TILE_SIZE);
                }
            }
        }

        private void InitializeBrushes()
        {
            tileTypes.Add(Map.WALL, new SolidBrush(Color.Beige));
            tileTypes.Add(Map.FLOOR, new SolidBrush(Color.Chocolate));
            tileTypes.Add(Map.END_POSITION, new SolidBrush(Color.GreenYellow));
            tileTypes.Add(Map.ATTACK_FLOOR, new SolidBrush(Color.DarkGray));
        }

        private void InitializePens()
        {
            penTypes.Add("enemy", new Pen(Color.DarkMagenta, TILE_SIZE / INVERTED_THICKNESS_WIDTH));
            penTypes.Add("player", new Pen(Color.DarkSlateBlue, TILE_SIZE / INVERTED_THICKNESS_WIDTH));
        }

        public void DrawPlayer(Player player)
        {
            int offsetX = (int)(graphics.VisibleClipBounds.Width - (maze.Width * TILE_SIZE)) / 2;
            int offsetY = (int)(graphics.VisibleClipBounds.Height - (maze.Height * TILE_SIZE)) / 2;

            // Body of the player
            graphics.FillRectangle(Brushes.SkyBlue,     // main color of the player
                offsetX + player.Position.x * TILE_SIZE, 
                offsetY + player.Position.y * TILE_SIZE,
                TILE_SIZE, TILE_SIZE);

            // Outline the player
            graphics.DrawRectangle(penTypes["player"],
                offsetX + player.Position.x * TILE_SIZE,
                offsetY + player.Position.y * TILE_SIZE,
                TILE_SIZE, TILE_SIZE);

            // Red is the empty health
            graphics.FillRectangle(Brushes.Red,
                offsetX + player.Position.x * TILE_SIZE,
                offsetY + player.Position.y * TILE_SIZE - TILE_SIZE / 2,
                TILE_SIZE, TILE_SIZE / 4);

            // On top of it render the actual health
            graphics.FillRectangle(Brushes.LightSeaGreen,
                offsetX + player.Position.x * TILE_SIZE,
                offsetY + player.Position.y * TILE_SIZE - TILE_SIZE / 2,
                (int)(TILE_SIZE * ((float)player.CurrentHealth / Player.MAX_HP)), TILE_SIZE / 4);
        }

        public void DrawEnemies(List<Enemy> enemies)
        {
            int offsetX = (int)(graphics.VisibleClipBounds.Width - (maze.Width * TILE_SIZE)) / 2;
            int offsetY = (int)(graphics.VisibleClipBounds.Height - (maze.Height * TILE_SIZE)) / 2;

            foreach (Enemy enemy in enemies)
            {
                // Body of the enemy
                graphics.FillRectangle(Brushes.HotPink,         // main color of the enemy
                    offsetX + enemy.Position.x * TILE_SIZE, 
                    offsetY + enemy.Position.y * TILE_SIZE,
                    TILE_SIZE, TILE_SIZE);

                // Outline the enemy
                graphics.DrawRectangle(penTypes["enemy"],
                    offsetX + enemy.Position.x * TILE_SIZE,
                    offsetY + enemy.Position.y * TILE_SIZE,
                    TILE_SIZE, TILE_SIZE);

                // Red is the empty health
                graphics.FillRectangle(Brushes.Red,
                    offsetX + enemy.Position.x * TILE_SIZE,
                    offsetY + enemy.Position.y * TILE_SIZE - TILE_SIZE / 2,
                    TILE_SIZE, TILE_SIZE / 4);

                // On top of it render the actual health
                graphics.FillRectangle(Brushes.LightSeaGreen,
                    offsetX + enemy.Position.x * TILE_SIZE,
                    offsetY + enemy.Position.y * TILE_SIZE - TILE_SIZE / 2,
                    (int)(TILE_SIZE * ((float)enemy.CurrentHealth / Enemy.MAX_HP)), TILE_SIZE / 4);
            }
        }
    }
}