using System;
using System.Collections.Generic;
using System.Text;

namespace TheMaze.Logic
{
    internal class Knight : Enemy
    {
        private const int INVERTED_KNIGHT_SPEED = 4;
        private const int KNIGHT_DAMAGE = 3;
        private const int KNIGHT_SIGHT_RADIUS = 7;
        private const int KNIGHT_ATTACK_RADIUS = 1;
        public Knight(Map map) : base(map, INVERTED_KNIGHT_SPEED, KNIGHT_DAMAGE, KNIGHT_SIGHT_RADIUS, KNIGHT_ATTACK_RADIUS) {}

        public override void Attack(Player player)
        {
            player.TakeDamage(KNIGHT_DAMAGE);
        }
    }
}
