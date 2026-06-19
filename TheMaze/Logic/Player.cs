using System;
using System.Collections.Generic;
using System.Text;

namespace TheMaze.Logic
{
    internal class Player
    {
        private const int ATTACK_EFFECT_TIME = 5;

        public int MaxHealth = 100;
        public int AttackDamage = 35;
        public int AttackRadius = 4;
        public int StrongVisionRadius = 3;
        public int WeakVisionRadius = 8;
        public int Slowness = 2;

        private int moveCounter = 0;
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
            // Kesobb foglalkozok vele
        }

        public void Attack(List<Enemy> enemies)
        {
            foreach (Enemy enemy in enemies)
            {
                if (enemy.IsInRadius(this, AttackRadius))
                    enemy.TakeDamage(AttackDamage);
            }

            isAttacking = true;
            attackTimer = ATTACK_EFFECT_TIME;
        }

        public void Update()
        {
            if (isAttacking && attackTimer > 0)
                attackTimer--;

            if (attackTimer == 0)
                isAttacking = false;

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
            if (moveCounter < Slowness)
                return false;

            moveCounter = 0;
            return true;
        }
        public void Move(int dx, int dy)
        {
            int newX = Position.x + dx;
            int newY = Position.y + dy;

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
