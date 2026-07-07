using System;
using System.Collections.Generic;

namespace TheMaze.Logic
{
    internal abstract class Enemy
    {
        public const int MAX_HP = 100;
        public const int DIRECTION_COUNT = 4;

        private Map map;
        private Random random;

        private int[] dx = { -1, 1, 0, 0 };
        private int[] dy = { 0, 0, 1, -1 };
        private int moveCounter;    // enemy can move only if this is big enough

        public Pos Position;
        public int CurrentHealth;
        public int Speed;
        public int Damage;
        public int SightRadius;
        public int AttackRadius;

        public bool isAlive => CurrentHealth > 0;   // true if health is positive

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
            double distance = Math.Sqrt(
                (player.Position.x - Position.x) * (player.Position.x - Position.x) +
                (player.Position.y - Position.y) * (player.Position.y - Position.y));

            return distance <= radius;
        }

        public void DecideAction(Player player, List<Enemy> enemies)
        {
            moveCounter++;
            // Didn't built up enough speed yet to actually move
            if (moveCounter < Speed)
                return;

            // Enough frames have passed to finally move
            moveCounter = 0;

            if (IsInRadius(player, SightRadius))
                Chase(player, enemies);
            // enemy too far away
            else
                WanderAround(enemies);
        }

        public void Chase(Player player, List<Enemy> enemies)
        {
            if (IsInRadius(player, AttackRadius))
            {
                Attack(player);
                return;
            }

            Pos step = BFS(map, Position, player.Position);
            Move(step, enemies);
        }

        public virtual void Move(Pos newPosition, List<Enemy> enemies)
        {
            if (map.IsWall(newPosition))
                return;

            // Checks if the new pos is occupied by another enemy
            foreach (Enemy enemy in enemies)
            {
                if (this == enemy) // the enemy checks itself
                    continue;

                if (Pos.IsTheSame(enemy.Position, newPosition))
                    return;
            }

            Position = newPosition;
        }
        private void Die()
        {
            // Add some sound-visual effect
        }
        public virtual void WanderAround(List<Enemy> enemies)
        {
            // pick a random position that is reachable from where the enemy is
            int newDirectionIndex = random.Next(DIRECTION_COUNT);
            int newX = Position.x + dx[newDirectionIndex];
            int newY = Position.y + dy[newDirectionIndex];
            var newPosition = new Pos(newX, newY);
            Move(newPosition, enemies);
        }
        public virtual void TakeDamage(int damage)
        {
            CurrentHealth -= damage;
            if (CurrentHealth <= 0)
                Die();
        }

        private static Pos BacktrackFirstStep(Pos[,] predecessor, Pos start, Pos end)
        {
            // The shortest path is calculated by the BFS() and
            // here we pick the first step in the shortest path
            Pos current = end;
            Pos previous = end;

            while (!Pos.IsTheSame(start, current))
            {
                // all the way from the last step we backtrack to the first step
                previous = current;
                current = predecessor[current.x, current.y];
            }

            return previous;
        }
        private static Pos BFS(Map map, Pos start, Pos end)
        {
            int[] dx = { 1, -1, 0, 0 };
            int[] dy = { 0, 0, -1, 1 };

            bool[,] visited = new bool[map.Width, map.Height];
            Pos[,] predecessor = new Pos[map.Width, map.Height];

            Queue<Pos> queue = new Queue<Pos>();
            queue.Enqueue(start);
            visited[start.x, start.y] = true;

            while (queue.Count > 0)
            {
                var current = queue.Dequeue();

                // found the player
                if (Pos.IsTheSame(current, end))
                    return BacktrackFirstStep(predecessor, start, end);

                for (int i = 0; i < DIRECTION_COUNT; i++)
                {
                    int newX = current.x + dx[i];
                    int newY = current.y + dy[i];
                    Pos newPos = new Pos(newX, newY);

                    // the unpleasent situations 
                    if (map.IsWall(newX, newY))
                        continue;

                    if (visited[newX, newY])
                        continue;

                    queue.Enqueue(newPos);
                    visited[newX, newY] = true;
                    predecessor[newX, newY] = current;
                }
            }
            return null;
        }

        public abstract void Attack(Player player);

    }
}
