using TheMaze.Logic;
using TheMaze.GUI;

namespace TheMazeTests
{
    [TestClass]
    public sealed class MapTests
    {
        [DataTestMethod]
        [DataRow(20, 20, 3, 5)]
        [DataRow(50, 13, 1, 2)]
        [DataRow(10, 10, 2, 7)]
        [DataRow(125, 125, 10, 10)]
        public void StartPosNotWall(int width, int height, int floorWidth, int wallWidth)
        {
            Map map = new Map(width, height, floorWidth, wallWidth);
            Assert.IsFalse(map.IsWall(map.StartPosition));
        }

        [DataTestMethod]
        [DataRow(20, 20, 3, 5)]
        [DataRow(50, 13, 1, 2)]
        [DataRow(10, 10, 2, 7)]
        [DataRow(125, 125, 10, 10)]
        public void IsGoalCorrectlyExpanded(int width, int height, int floorWidth, int wallWidth)
        {
            Map map = new Map(width, height, floorWidth, wallWidth);

            for (int i = 0; i < map.FloorWidth; i++)
            {
                for (int j = 0; j < map.FloorWidth; j++)
                {
                    int newX = map.EndPosition.x + i;
                    int newY = map.EndPosition.y + j;

                    Assert.AreEqual(Map.END_POSITION, map.grid[newX, newY]);
                }
            }

        }

        [DataTestMethod]
        [DataRow(20, 20, 3, 5)]
        [DataRow(50, 13, 1, 2)]
        [DataRow(10, 10, 2, 7)]
        [DataRow(125, 125, 10, 10)]
        public void IsMazeSurroundedByWalls(int width, int height, int floorWidth, int wallWidth)
        {
            Map map = new Map(width, height, floorWidth, wallWidth);

            // upper and lower wall
            for (int x = 0; x < map.Width; x++)
            {
                Assert.IsTrue(map.IsWall(x, 0));
                Assert.IsTrue(map.IsWall(x, map.Height - 1));
            }

            // left and right wall
            for (int y = 0; y < map.Height; y++)
            {
                Assert.IsTrue(map.IsWall(0, y));
                Assert.IsTrue(map.IsWall(map.Width - 1, y));
            }

        }

        [DataTestMethod]
        [DataRow(20, 20, 3, 5)]
        [DataRow(50, 13, 1, 2)]
        [DataRow(10, 10, 2, 7)]
        [DataRow(125, 125, 10, 10)]
        public void IsMazeSolvable(int width, int height, int floorWidth, int wallWidth)
        {
            bool foundExit = false;

            Map map = new Map(width, height, floorWidth, wallWidth);
            Pos start = map.StartPosition;
            Pos end = map.EndPosition;

            Queue<Pos> queue = new Queue<Pos>();
            bool[,] visited = new bool[map.Width, map.Height];
            visited[start.x, start.y] = true;
            queue.Enqueue(start);

            int[] dx = { -1, 1, 0, 0 };
            int[] dy = { 0, 0, -1, 1 };

            while (queue.Count > 0)
            {
                var current = queue.Dequeue();

                if (Pos.IsTheSame(current, end))
                {
                    foundExit = true;
                    break;
                }

                for (int i = 0; i < 4; i++)
                {
                    int newX = current.x + dx[i];
                    int newY = current.y + dy[i];

                    if (newX >= 0 && newX < map.Width && newY >= 0 && newY < map.Height)
                    {
                        if (!map.IsWall(newX, newY) && !visited[newX, newY])
                        {
                            visited[newX, newY] = true;
                            queue.Enqueue(new Pos(newX, newY));
                        }
                    }
                }
            }
            Assert.IsTrue(foundExit);
        }
    }
}
