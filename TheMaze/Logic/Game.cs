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

        public void HandleKeyPress(Keys key)
        {
            // MOVEMENT
            if (key == Keys.W || key == Keys.Up)
                player.MoveUp();
            else if (key == Keys.S || key == Keys.Down)
                player.MoveDown();
            else if (key == Keys.A || key == Keys.Left)
                player.MoveLeft();
            else if (key == Keys.D || key == Keys.Right)
                player.MoveRight();

            // ATTACK
            else if (key == Keys.Space)
                player.Attack(enemies);
        }
    }
}

