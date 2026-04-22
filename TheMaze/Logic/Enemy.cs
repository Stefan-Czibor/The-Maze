using System;
using System.Collections.Generic;
using System.Numerics;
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
        private int moveCounter;

        public Pos Position;
        public int CurrentHealth;
        public int Speed;
        public int Damage;
        public int SightRadius;
        public int AttackRadius;

        public Enemy(Map map, int speed, int damage, int sightRadius, int attackRadius)
        {
            this.map = map;

            CurrentHealth = MAX_HP;
            moveCounter = 0;
            Speed = speed;
            Damage = damage;
            SightRadius = sightRadius;
            AttackRadius = attackRadius;

            random = new Random();
        }
        
        public bool IsInRadius(Player player, int radius)
        {
            return Math.Abs(player.Position.x - Position.x) <= radius &&
                Math.Abs(player.Position.y - Position.y) <= radius;
        }

        public void DecideAction(Player player)
        {
            moveCounter++;
            // Didn't built up enough speed yet to actually move
            if (moveCounter < Speed)
                return;

            // Enough frames have passed to finally move
            moveCounter = 0;

            if (IsInRadius(player, SightRadius))
                Chase(player);
            else
                WanderAround();
        }

        public void Chase(Player player)
        {
            if (IsInRadius(player, AttackRadius))
            {
                Attack(player);
                return;
            }
            // Add the chasing via Dijkstra's algorithm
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

        public abstract void Attack(Player player);

    }
}
