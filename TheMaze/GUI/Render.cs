using System;
using System.Collections.Generic;
using System.Drawing.Imaging.Effects;
using System.Numerics;
using System.Runtime;
using System.Text;
using TheMaze.Logic;

namespace TheMaze.GUI
{
    internal class Render
    {
        private int maxFogAlpha;
        private int halfFogAlpha;

        Dictionary<int, Brush> tileTypes = new Dictionary<int, Brush>();
        Dictionary<string, Pen> penTypes = new Dictionary<string, Pen>();
        public static int TILE_SIZE;
        private const int INVERTED_THICKNESS_WIDTH = 7;

        private Map maze;
        private Graphics graphics;

        public Render(Map maze, Graphics graphics, Settings settings)
        {
            this.maze = maze;
            this.graphics = graphics;
            maxFogAlpha = settings.darkFogIntensity;
            halfFogAlpha = settings.lightFogIntensity;
            InitializeBrushes();
            InitializePens();
        }

        public void DrawFog(Player player)
        {
            int offsetX = (int)(graphics.VisibleClipBounds.Width - (maze.Width * TILE_SIZE)) / 2;
            int offsetY = (int)(graphics.VisibleClipBounds.Height - (maze.Height * TILE_SIZE)) / 2;

            for (int i = 0; i < maze.Width; i++)
            {
                for (int j = 0; j < maze.Height; j++)
                {

                    // block is in the NON visible area
                    if (!player.pov.visible[i, j])
                    {
                        // paint it black
                        using (Brush fogBrush = new SolidBrush(Color.FromArgb(maxFogAlpha, 0, 0, 0)))
                            graphics.FillRectangle(fogBrush,
                                offsetX + i * TILE_SIZE,
                                offsetY + j * TILE_SIZE,
                                TILE_SIZE, TILE_SIZE);
                        continue;
                    }
                    // Should be visible

                    int distanceX = Math.Abs(i - player.Position.x);
                    int distanceY = Math.Abs(j - player.Position.y);
                    double distanceFromPlayer = Math.Sqrt(distanceX * distanceX + distanceY * distanceY);

                    int alpha;

                    // fully visible zone
                    if (distanceFromPlayer <= player.StrongVisionRadius)
                        continue;

                    // transition zone
                    else if (distanceFromPlayer <= player.WeakVisionRadius)
                    {
                        // The ratio about how far is that from the player
                        double ratio = (distanceFromPlayer - player.StrongVisionRadius) /
                            (player.WeakVisionRadius - player.StrongVisionRadius);
                        alpha = (int)(ratio * halfFogAlpha);
                    }
                    // too far away from the player
                    else
                        alpha = maxFogAlpha;

                    using (Brush fogBrush = new SolidBrush(Color.FromArgb(alpha, 0, 0, 0)))
                        graphics.FillRectangle(fogBrush,
                            offsetX + i * TILE_SIZE,
                            offsetY + j * TILE_SIZE,
                            TILE_SIZE, TILE_SIZE);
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
                                Math.Pow(j - player.Position.y, 2)) <= player.AttackRadius)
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
                (int)(TILE_SIZE * ((float)player.CurrentHealth / player.MaxHealth)), TILE_SIZE / 4);
        }

        public void DrawHealthBar(Player player)
        {
            int barWidth = (int)(graphics.VisibleClipBounds.Width * 0.2f);
            int barHeight = (int)(graphics.VisibleClipBounds.Height * 0.04f);

            // margins from the edges
            int barX = (int)(graphics.VisibleClipBounds.Width * 0.02f);
            int barY = (int)(graphics.VisibleClipBounds.Height * 0.02f);

            int currentWidth = (int)(barWidth * ((float)player.CurrentHealth / player.MaxHealth));

            // red background
            graphics.FillRectangle(Brushes.OrangeRed, barX, barY, barWidth, barHeight);
            
            // green actual current health
            graphics.FillRectangle(Brushes.LawnGreen, barX, barY, currentWidth, barHeight);

            // outline the health bar
            graphics.DrawRectangle(Pens.Black, barX, barY, barWidth, barHeight);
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