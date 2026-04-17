using System;
using System.Collections.Generic;
using System.Security.Cryptography.Xml;
using System.Text;

namespace TheMaze.Logic
{
    internal abstract class Enemy
    {
        public const int MAX_HP = 100;
        private const int DIRECTION_COUNT = 8;

        private Map map;
        private Random random;

        private int[] dx = { -1, -1, -1, 0, 0, 1, 1, 1 };
        private int[] dy = { -1, 0, 1, -1, 1, -1, 0, 1 };

        public Pos Position;
        public int CurrentHealth;
        public int Speed;
        public int Damage;
        public int SightRadius;

        public Enemy(Map map)
        {
            this.map = map;
            CurrentHealth = MAX_HP;
            random = new Random();
        }
        
        public bool CanSeePlayer(Player player)
        {
            return Math.Abs(player.Position.x - Position.x) <= SightRadius &&
                Math.Abs(player.Position.y - Position.y) <= SightRadius;
        }

        public void DecideAction(Player player)
        {
            if (CanSeePlayer(player))
                Chase();
            else
                WanderAround();
        }

        public void Chase()
        {
            

        }

        public virtual void Move(Pos newPosition)
        {
            if (map.IsWall(newPosition))
                return;

            Position = newPosition;
        }

        private void Die()
        {

        }

        public virtual void WanderAround()
        {
            int newDirectionIndex = random.Next(DIRECTION_COUNT);
            int newX = Position.x + dx[newDirectionIndex];
            int newY = Position.y + dy[newDirectionIndex];
            var newPosition = new Pos(newX, newY);
            Move(newPosition);
        }

        public virtual void TakeDamage(int damage)
        {
            CurrentHealth -= damage;
            if (CurrentHealth <= 0)
                Die();
        }

        public abstract void Attack();

    }
}
