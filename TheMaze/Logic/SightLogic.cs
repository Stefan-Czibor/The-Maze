using System;
using System.Collections.Generic;
using System.Text;

namespace TheMaze.Logic
{
    internal class SightLogic
    {
        private Map map;
        private int sightRadius;

        public bool[,] visible;

        public SightLogic(Map map, int sightRadius)
        {
            this.map = map;
            this.sightRadius = sightRadius;
            visible = new bool[map.Width, map.Height];
        }

    }
}
