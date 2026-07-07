using System;

namespace TheMaze.Logic
{
    internal class Map
    {
        // ==== Constants ====
        public const int WALL = 0;
        public const int FLOOR = 1;
        public const int ATTACK_FLOOR = 2;
        public const int END_POSITION = 3;

        private const int DIRECTION_COUNT = 4;

        private const int START_X = 1;
        private const int START_Y = 1;

        // ==== Properties ====
        public int Width;
        public int Height;
        public int FloorWidth;
        public int WallWidth;
        public int JumpSize;
        public Pos StartPosition;
        public Pos EndPosition;

        public int[,] grid; // the map itself
        private Random random;

        // needed to decide where is the end of the maze
        private int maxStepsFromStart;
        private Pos furthestPointFromStart;

        private Pos[] directions =
            {
                new Pos(-1, 0),     // Left
                new Pos(1, 0),      // Right
                new Pos(0, -1),     // Up
                new Pos(0, 1),      // Down
            };

        public Map(int width, int height, int floorWidth, int wallThickness)
        {
            FloorWidth = floorWidth;
            WallWidth = wallThickness;
            JumpSize = FloorWidth + WallWidth;
            random = new Random();

            SetupMazeSizes(width, height);
            grid = new int[Width, Height];
            GenerateMaze(new Pos(START_X, START_Y));
            ExpandEndPosition(EndPosition);
            SetupStartAndEnd();
        }

        // Only for testing
        public void Print()
        {
            Console.WriteLine("=================================");

            for (int i = 0; i < Width; i++)
            {
                for (int j = 0; j < Height; j++)
                {
                    if (grid[i, j] == WALL)
                        Console.Write("#");
                    else
                        Console.Write(".");
                }
                Console.WriteLine();
            }
            Console.WriteLine();
            Console.WriteLine("=================================");
            Console.WriteLine();
        }

        private void ExpandEndPosition(Pos endPosition)
        {
            // makes a FloorWidth * FloorWidth large square for the exit from the maze
            for (int i = 0; i < FloorWidth; i++)
            {
                for (int j = 0; j < FloorWidth; j++)
                {
                    int newX = endPosition.x + i;
                    int newY = endPosition.y + j;

                    grid[newX, newY] = END_POSITION;
                }
            }
        }

        // Ensures that the map is fully surrounded by walls
        private int EnsureProperMapSize(int size)
        {
            return size + (JumpSize - ((size - 1) % JumpSize));
        }

        private void SetupMazeSizes(int width, int height)
        {
            Width = EnsureProperMapSize(width);
            Height = EnsureProperMapSize(height);
        }

        private void SetupStartAndEnd()
        {
            StartPosition = new Pos(START_X, START_Y);
            maxStepsFromStart = 0;
            furthestPointFromStart = StartPosition;
        }

        private bool IsInBound(Pos position)
        {
            return position.x >= 0 && position.x < Width
                && position.y >= 0 && position.y < Height;
        }

        public bool IsWall(int x, int y)
        {
            return (x < 0 || x >= Width || y < 0 || y >= Height || grid[x, y] == WALL);
        }

        public bool IsWall(Pos position)
        {   // If the position is out of bounds it's ekvivalent to being a wall
            return (!IsInBound(position) || grid[position.x, position.y] == WALL);
        }

        private void GenerateMaze(Pos startPosition)
        {
            Backtrack(startPosition, 0);
            EndPosition = furthestPointFromStart;
        }

        // Drills out a FloorWidth * FloorWidth large square starting from the top left corner
        private void DrillWall(int startX, int startY)
        {
            for (int i = 0; i < FloorWidth; i++)
            {
                for (int j = 0; j < FloorWidth; j++)
                {
                    Pos cellToBeDrilled = new Pos(startX + i, startY + j);
                    grid[cellToBeDrilled.x, cellToBeDrilled.y] = FLOOR;
                }
            }
        }

        // Drills out the walls between 2 cells
        private void ConnectCorridors(Pos position, Pos direction)
        {
            // The movement was horizontal
            if (direction.x != 0)
            {
                int wallX;
                if (direction.x > 0)    // moved to the right
                    wallX = position.x + FloorWidth;
                else   // moved to the left
                    wallX = position.x - WallWidth;
                
                // drill out the vertical wall
                for (int y = 0; y < FloorWidth; y++)
                    for (int i = 0; i < WallWidth; i++)
                        grid[wallX + i, position.y + y] = FLOOR;
            }
            // The movement was vertical
            else
            {
                int wallY;
                if (direction.y > 0)    // moved down
                    wallY = position.y + FloorWidth;
                else   // moved up
                    wallY = position.y - WallWidth;

                // drill out the horizontal wall
                for (int x = 0; x < FloorWidth; x++)
                    for (int i = 0; i < WallWidth; i++)
                        grid[position.x + x, wallY + i] = FLOOR;
            }
        }

        private void Backtrack(Pos position, int steps)
        {
            // If we stand in this position it has to be a floor
            DrillWall(position.x, position.y);

            ShuffleDirections();
            foreach (Pos dir in directions)
            {   // *JumpSize ... how far are we searching for the new position to be drilled out
                int newX = position.x + dir.x * JumpSize;
                int newY = position.y + dir.y * JumpSize;
                Pos newPosition = new Pos(newX, newY);

                // In the beggining everything is a wall
                if (IsInBound(newPosition) && IsWall(newPosition))
                {
                    // refresh the furthest point from the start
                    if ((steps + 1) > maxStepsFromStart)
                    {
                        maxStepsFromStart = steps + 1;
                        furthestPointFromStart = newPosition;
                    }

                    ConnectCorridors(position, dir);
                    Backtrack(newPosition, steps + 1);
                }
            }
            // The recursive step-back happens here 
            // when we checked all 4 directions.
        }

        private void ShuffleDirections()
        {
            // Fisher - Yates shuffle, in place
            for (int i = DIRECTION_COUNT - 1; i > 0; i--)
            {
                int newIndex = random.Next(i + 1);
                Pos temp = directions[i];
                directions[i] = directions[newIndex];
                directions[newIndex] = temp;
            }
        }
    }
}
