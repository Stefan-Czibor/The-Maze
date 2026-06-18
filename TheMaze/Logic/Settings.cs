using System;
using System.Collections.Generic;
using System.Security.Policy;
using System.Text;

namespace TheMaze.Logic
{
    internal class Settings
    {
        // Map
        public int mapWidth = 125;
        public int mapHeight = 125;
        public int floorWidth = 20;
        public int wallThickness = 3;
        public int darkFogIntensity = 240;
        public int lightFogIntensity = 120;

        // Player
        public int playerAttackRadius = 4;
        public int playerAttackDamage = 35;
        public int playerSlowness = 2;
        public int playerHealth = 100;
        public int playerStrongVisionRadius = 10;
        public int playerWeakVisionRadius = 40;

        // Enemy
        public int enemySlowness = 4;
        public int enemyDamage = 10;
        public int enemyVisionRadius = 7;
        public int enemyDensityRatio = 200;
    }
}
