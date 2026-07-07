using System;
using System.Collections.Generic;
using System.Text;

namespace TheMaze.Logic
{
    internal class Knight : Enemy
    {
        private const int KNIGHT_ATTACK_RADIUS = 1;
        private Settings settings;

        // we call the Enemy's constructor with the knight's variables
        public Knight(Map map, Settings settings)
            : base(map, settings.enemySlowness, settings.enemyDamage,
                  settings.enemyVisionRadius, KNIGHT_ATTACK_RADIUS)
        {
            this.settings = settings;
        }

        public override void Attack(Player player)
        {
            player.TakeDamage(settings.enemyDamage);
        }
    }
}
