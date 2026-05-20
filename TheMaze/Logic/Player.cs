using System;
using System.Collections.Generic;
using System.Text;

namespace TheMaze.Logic
{
    internal class Player
    {
        private const int MAX_HP = 100;
        private const int SPEED = 1;
        private const int ATTACK_DAMAGE = 40;
        private const int ATTACK_RADIUS = 4;

        private Map map;

        public Pos Position;
        public int CurrentHealth;

        public Player(Map map)
        {
            this.map = map;
            Position = map.StartPosition;
            CurrentHealth = MAX_HP;
        }

        public void TakeDamage(int damage)
        {
            CurrentHealth -= damage;
            if (CurrentHealth <= 0)
                Die();

        }
        private void Die()
        {
            // Kesobb foglalkozok vele
        }

        public void Attack(List<Enemy> enemies)
        {
            foreach (Enemy enemy in enemies)
            {
                if (enemy.IsInRadius(this, ATTACK_RADIUS))
                    enemy.TakeDamage(ATTACK_DAMAGE);
            }
        }

        public bool FoundExit(Map map)
        {
            return map.EndPosition.x <= Position.x && Position.x < (map.EndPosition.x + map.FloorWidth) &&
                map.EndPosition.y <= Position.y && Position.y < (map.EndPosition.y + map.FloorWidth);
        }

        public void Move(int dx, int dy)
        {
            int newX = Position.x + dx * SPEED;
            int newY = Position.y + dy * SPEED;

            if (!map.IsWall(newX, newY))
            {
                Position.x = newX;
                Position.y = newY;
            }
        }

        public void MoveLeft()
        {
            Move(-1, 0);
        }
        public void MoveRight()
        {
            Move(1, 0);
        }
        public void MoveUp()
        {
            Move(0, -1);
        }
        public void MoveDown()
        {
            Move(0, 1);
        }
    }
}
