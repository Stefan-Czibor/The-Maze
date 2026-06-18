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
        public void WhatIsVisibleFromHere(Pos playerPos)
        {
            // It is more efficient to clear the whole array rather than remake new ones
            Array.Clear(visible, 0, visible.Length);
            visible[playerPos.x, playerPos.y] = true;

            for (int x = 0; x < map.Width; x++)
            {
                for (int y = 0; y < map.Height; y++)
                {
                    double distanceFromPlayer = Math.Sqrt(
                        (x - playerPos.x) * (x - playerPos.x) +
                        (y - playerPos.y) * (y - playerPos.y)
                        );

                    if (distanceFromPlayer > sightRadius) continue;

                    // Check if there is a line without obstacles between the block and the player
                    if (VisibleFromPlayer(playerPos.x, playerPos.y, x, y))
                        visible[x, y] = true;
                }
            }
        }

        // Bresenham's algorithm
        private bool VisibleFromPlayer(int x_0, int y_0, int x_1, int y_1)
        {
            // horizontal distance
            int dx = Math.Abs(x_1 - x_0);
            // vertical distance
            int dy = Math.Abs(y_1 - y_0);
            // player is at (x,y)
            int x = x_0;
            int y = y_0;
            // determines which direction it has to go
            int stepX = x_0 < x_1 ? 1 : -1;
            int stepY = y_0 < y_1 ? 1 : -1;
            int error = dx - dy;

            while (true)
            {
                // reached the goal without any obstacle :)
                if (x == x_1 && y == y_1)
                    return true;

                // not at the starting point and bumped into the wall
                if (map.IsWall(x, y) && !(x == x_0 && y == y_0))
                    return false;

                int error_2 = error * 2;
                // if error2 is large/small enough we move
                if (error_2 > -dy)
                {
                    error -= dy;
                    x += stepX;
                }
                if (error_2 < dx)
                {
                    error += dx;
                    y += stepY;
                }
            }
        }
    }
}