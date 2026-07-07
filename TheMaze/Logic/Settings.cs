using System;
using System.Collections.Generic;
using System.Security.Policy;
using System.Text;

namespace TheMaze.Logic
{
    internal class Settings
    {
        // Default values for the game

        // Map
        public int mapWidth = 50;
        public int mapHeight = 50;
        public int floorWidth = 4;
        public int wallThickness = 2;
        public int darkFogIntensity = 220;
        public int lightFogIntensity = 150;

        // Player
        public int playerAttackRadius = 4;
        public int playerAttackDamage = 35;
        public int playerSlowness = 2;
        public int playerHealth = 100;
        public int playerStrongVisionRadius = 3;
        public int playerWeakVisionRadius = 7;

        // Enemy
        public int enemySlowness = 4;
        public int enemyDamage = 2;
        public int enemyVisionRadius = 7;
        public int enemyDensityRatio = 40;
    }
}
