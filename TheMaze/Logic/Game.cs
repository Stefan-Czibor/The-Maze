using System;
using System.Collections.Generic;
using System.Text;

namespace TheMaze.Logic
{
    internal class Game
    {
        private const int ENEMY_RATIO = 200;

        Map maze;
        public Player player;
        public List<Enemy> enemies;
        Random random;

        public bool IsWon = false;

        public Game(Map maze)
        {
            this.maze = maze;
            player = new Player(maze);
            random = new Random();
            enemies = new List<Enemy>();
            SpawnEnemies();
        }

        void SpawnEnemies()
        {
            int knightCount = maze.Width * maze.Height / ENEMY_RATIO;
            for (int i = 0; i < knightCount; i++)
            {
                Knight enemy = new Knight(maze);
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
        }

        public void HandleKeyPress(HashSet<Keys> keys)
        {
            // ATTACK
            if (keys.Contains(Keys.Space))
                player.Attack(enemies);

            // Player didn't built up enough 'momentum' to move
            if (!player.CanMove())
                return;
              
            // MOVEMENT
            if (keys.Contains(Keys.W) || keys.Contains(Keys.Up))
                player.MoveUp();
            else if (keys.Contains(Keys.S) || keys.Contains(Keys.Down))
                player.MoveDown();
            else if (keys.Contains(Keys.A) || keys.Contains(Keys.Left))
                player.MoveLeft();
            else if (keys.Contains(Keys.D) || keys.Contains(Keys.Right))
                player.MoveRight();
        }
    }
}

