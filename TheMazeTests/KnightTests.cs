using TheMaze.Logic;

namespace TheMazeTests;

[TestClass]
public class KnightTests
{
    private Map map;
    private Settings settings;

    [TestInitialize]
    public void Initialize()
    {
        map = new Map(50, 50, 4, 2);
        settings = new Settings
        {
            enemySlowness = 2,
            enemyDamage = 15,
            enemyVisionRadius = 5
        };
    }

    [TestMethod]
    public void KnightHasRightSpawnValues()
    {
        Knight knight = new Knight(map, settings);

        Assert.AreEqual(Enemy.MAX_HP, knight.CurrentHealth);
        Assert.AreEqual(settings.enemyDamage, knight.Damage);
    }

    [TestMethod]
    [DataRow(30)]
    [DataRow(50)]
    [DataRow(0)]
    [DataRow(Enemy.MAX_HP)]
    public void KnightsHealthDecreasesUponDamage(int damage)
    {
        Knight knight = new Knight(map, settings);
        knight.TakeDamage(damage);

        Assert.AreEqual(Enemy.MAX_HP - damage, knight.CurrentHealth);
    }

    [TestMethod]
    public void KnightOnlyMovesIntoUnOccupiedTile()
    {
        Knight knightA = new Knight(map, settings);
        Knight knightB = new Knight(map, settings);
        knightA.Position = new Pos(1, 1);
        knightB.Position = new Pos(2, 1);
        List<Enemy> enemies = new List<Enemy> { knightA, knightB };

        // is always a wall
        Pos wallPos = new Pos(1, 0);

        // Move into the wall
        knightA.Move(wallPos, enemies);
        Assert.AreEqual(1, knightA.Position.x);
        Assert.AreEqual(1, knightA.Position.y);

        // Move into the other knight
        knightA.Move(knightB.Position, enemies);
        Assert.AreEqual(1, knightA.Position.x);
        Assert.AreEqual(1, knightA.Position.y);

        Pos freePos = new Pos(1, 2);
        // Move to a free square
        knightA.Move(freePos, enemies);
        Assert.AreEqual(1, knightA.Position.x);
        Assert.AreEqual(2, knightA.Position.y);

    }

    [TestMethod]
    [DataRow(2, 2)]
    [DataRow(7, 7)]
    public void KnightStartsToChaseOnlyWhenPlayerIsInVisionRadius(int x, int y)
    {
        Knight knihght = new Knight(map, settings);
        knihght.Position = new Pos(5, 5);

        Player playerA = new Player(map, settings);
        playerA.Position = new Pos(x, y);

        bool isInRadius = knihght.IsInRadius(playerA, knihght.SightRadius);
        Assert.IsTrue(isInRadius);

        // out of radius
        Player playerB = new Player(map, settings);
        playerB.Position = new Pos(10, 10); // vision range is 5, but becuase it is an eucledian distance. The distance between (10, 10) and (5, 5) is sqrt(50) > 5
        bool outOfRadius = !knihght.IsInRadius(playerB, knihght.SightRadius);
        Assert.IsTrue(outOfRadius);
    }
}
