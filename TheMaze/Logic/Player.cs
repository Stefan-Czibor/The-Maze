using System.Collections.Generic;

namespace TheMaze.Logic
{
    internal class Player
    {
        private const int ATTACK_EFFECT_TIME = 5;

        public int MaxHealth;
        public int AttackDamage;
        public int AttackRadius;
        public int StrongVisionRadius;
        public int WeakVisionRadius;
        public int Slowness;
        public bool IsDead = false;

        private int moveCounter = 0;    // if big enough player can move
        private Map map;
        public SightLogic pov;

        public Pos Position;
        public int CurrentHealth;

        public bool isAttacking = false;
        public int attackTimer;

        public Player(Map map, Settings settings)
        {
            this.map = map;
            Position = map.StartPosition;

            MaxHealth = settings.playerHealth;
            CurrentHealth = MaxHealth;
            AttackDamage = settings.playerAttackDamage;
            AttackRadius = settings.playerAttackRadius;
            Slowness = settings.playerSlowness;
            StrongVisionRadius = settings.playerStrongVisionRadius;
            WeakVisionRadius = settings.playerWeakVisionRadius;

            pov = new SightLogic(map, settings.playerWeakVisionRadius);
        }

        public void TakeDamage(int damage)
        {
            CurrentHealth -= damage;
            if (CurrentHealth <= 0)
                Die();

        }
        private void Die()
        {
            // Add animation and sound effect
            IsDead = true;
        }

        public void Attack(List<Enemy> enemies)
        {
            foreach (Enemy enemy in enemies)
            {
                if (enemy.IsInRadius(this, AttackRadius))       // this == player
                    enemy.TakeDamage(AttackDamage);
            }

            // for the attack animation in the render
            isAttacking = true;
            attackTimer = ATTACK_EFFECT_TIME;
        }

        public void Update()
        {
            // animation still lasts
            if (isAttacking && attackTimer > 0)
                attackTimer--;

            // animation ended
            if (attackTimer == 0)
                isAttacking = false;

            // player sees well only near himself
            pov.WhatIsVisibleFromHere(Position);
        }

        public bool FoundExit(Map map)
        {
            return map.EndPosition.x <= Position.x && Position.x < (map.EndPosition.x + map.FloorWidth) &&
                map.EndPosition.y <= Position.y && Position.y < (map.EndPosition.y + map.FloorWidth);
        }

        public bool CanMove()
        {
            moveCounter++;

            // didn't built up enough momentum yet
            if (moveCounter < Slowness)
                return false;

            // enough momentum was built up
            moveCounter = 0;
            return true;
        }
        public void Move(int dx, int dy, List<Enemy> enemies)
        {
            int newX = Position.x + dx;
            int newY = Position.y + dy;

            // can't move through walls
            if (map.IsWall(newX, newY))
                return;

            // can't move through enemies
            foreach (Enemy enemy in enemies)
            {
                if (Pos.IsTheSame(enemy.Position, new Pos(newX, newY)))
                    return;
            }

            // make the move
            Position.x = newX;
            Position.y = newY;
        }

        public void MoveLeft(List<Enemy> enemies)
        {
            Move(-1, 0, enemies);
        }
        public void MoveRight(List<Enemy> enemies)
        {
            Move(1, 0, enemies);
        }
        public void MoveUp(List<Enemy> enemies)
        {
            Move(0, -1, enemies);
        }
        public void MoveDown(List<Enemy> enemies)
        {
            Move(0, 1, enemies);
        }
    }
}
