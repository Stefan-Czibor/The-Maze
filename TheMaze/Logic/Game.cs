using System;
using System.Collections.Generic;
using System.Text;
using TheMaze.GUI;

namespace TheMaze.Logic
{
    internal class Game
    {
        Map maze;
        public Player player;
        public List<Enemy> enemies;
        Random random;

        public bool IsWon = false;
        public bool IsLost = false;

        public Game(Map maze, Settings settings)
        {
            this.maze = maze;
            player = new Player(maze, settings);
            random = new Random();
            enemies = new List<Enemy>();
            SpawnEnemies(settings);
        }

        void SpawnEnemies(Settings settings)
        {
           
            int knightCount = (int)(maze.Width * maze.Height * settings.enemyDensityRatio * 0.00025);
            for (int i = 0; i < knightCount; i++)
            {
                Knight enemy = new Knight(maze, settings);
                PlaceEnemy(enemy);
                enemies.Add(enemy);
            }
        }

        void PlaceEnemy(Enemy enemy)
        {
            int x = random.Next(maze.Width);
            int y = random.Next(maze.Height);

            while (maze.IsWall(x, y))
            {
                x = random.Next(maze.Width);
                y = random.Next(maze.Height);
            }

            enemy.Position = new Pos(x, y);
        }

        public void Update()
        {
            player.Update();

            foreach (Enemy enemy in enemies)
            {
                enemy.DecideAction(player, enemies);
            }
            enemies.RemoveAll(e => !e.isAlive);

            if (player.FoundExit(maze))
                IsWon = true;

            if (player.IsDead)
                IsLost = true;
        }

        public void HandleKeyPress(HashSet<Keys> keys)
        {
            // Player didn't built up enough 'momentum' to move
            if (!player.CanMove())
                return;
              
            // MOVEMENT
            if (keys.Contains(Keys.W) || keys.Contains(Keys.Up))
                player.MoveUp(enemies);
            else if (keys.Contains(Keys.S) || keys.Contains(Keys.Down))
                player.MoveDown(enemies);
            else if (keys.Contains(Keys.A) || keys.Contains(Keys.Left))
                player.MoveLeft(enemies);
            else if (keys.Contains(Keys.D) || keys.Contains(Keys.Right))
                player.MoveRight(enemies);
        }
    }
}

