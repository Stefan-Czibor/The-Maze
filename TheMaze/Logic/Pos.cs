using System;
using System.Collections.Generic;
using System.Text;

namespace TheMaze.Logic
{
    internal class Pos
    {
        public int x;
        public int y;

        public Pos(int X, int Y)
        {
            x = X;
            y = Y;
        }

        public static bool IsTheSame(Pos pos1, Pos pos2)
        {
            return pos1.x == pos2.x && pos1.y == pos2.y;
        }
    }
}
