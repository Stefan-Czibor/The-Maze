using TheMaze.Logic;

namespace TheMazeTests;

[TestClass]
public class SightLogicTests
{
    private Map map;
    private int sightRadius = 4;

    [TestInitialize]
    public void Initialize()
    {
        map = new Map(20, 20, 3, 1);
    }

    [TestMethod]
    public void NotVisibleFromFarOfPlayer()
    {
        SightLogic pov = new SightLogic(map, sightRadius);
        Pos playerPos = new Pos(10, 13);
        pov.WhatIsVisibleFromHere(playerPos);

        for (int i = 0; i < map.Width; i++)
        {
            for (int j = 0;  j < map.Height; j++)
            {
                double distance = Math.Sqrt((playerPos.x - i) * (playerPos.x - i) + (playerPos.y - j) * (playerPos.y - j));
                if (distance > sightRadius)
                    Assert.IsFalse(pov.visible[i, j]);
            }
        }
    }

    [TestMethod]
    public void CantSeeThroughWall()
    {
        SightLogic pov = new SightLogic(map, sightRadius);
        Pos playerPos = new Pos(8, 8);

        map.grid[8, 8] = Map.FLOOR;
        map.grid[8, 9] = Map.WALL; // wall between two floors
        map.grid[8, 10] = Map.FLOOR;

        pov.WhatIsVisibleFromHere(playerPos);

        Assert.IsTrue(pov.visible[8, 8]);   // Player sees himself
        Assert.IsTrue(pov.visible[8, 9]);   // Wall should still be visible
        Assert.IsFalse(pov.visible[8, 10]); // Behind the wall isn't visible

    }
}
