using TheMaze.Logic;

namespace TheMazeTests;

[TestClass]
public class PlayerTests
{
    private Map map;
    private Settings settings;

    [TestInitialize]
    public void Initialize()
    {
        map = new Map(50, 50, 4, 2);
        settings = new Settings
        {
            playerHealth = 100,
            playerAttackDamage = 25,
            playerAttackRadius = 2,
            playerSlowness = 3,
            playerStrongVisionRadius = 3,
            playerWeakVisionRadius = 6,

            enemySlowness = 2,
            enemyDamage = 15,
            enemyVisionRadius = 5
        };
    }

    [TestMethod]
    public void PlayerInitializedCorrectly()
    {
        Player player = new Player(map, settings);

        Assert.AreEqual(settings.playerHealth, player.MaxHealth);
        Assert.AreEqual(settings.playerHealth, player.CurrentHealth);
        Assert.AreEqual(settings.playerAttackDamage, player.AttackDamage);
        Assert.AreEqual(settings.playerSlowness, player.Slowness);
        Assert.AreEqual(settings.playerWeakVisionRadius, player.WeakVisionRadius);
        Assert.AreEqual(map.StartPosition.x, player.Position.x);
        Assert.AreEqual(map.StartPosition.y, player.Position.y);
    }

    [TestMethod]
    public void PlayerFoundExitWorks()
    {
        Player player = new Player(map, settings);

        player.Position = new Pos(map.EndPosition.x, map.EndPosition.y);
        Assert.IsTrue(player.FoundExit(map));

        player.Position = new Pos(map.EndPosition.x + map.FloorWidth - 1, map.EndPosition.y + map.FloorWidth - 1);
        Assert.IsTrue(player.FoundExit(map));

        player.Position = new Pos(map.StartPosition.x, map.StartPosition.y);
        Assert.IsFalse(player.FoundExit(map));
    }

    [TestMethod]
    public void PlayerCanMoveWithEnoughMomentum()
    {
        // slowness = 3
        Player player = new Player(map, settings);

        Assert.IsFalse(player.CanMove());
        Assert.IsFalse(player.CanMove());
        Assert.IsTrue(player.CanMove()); // finally has enough momentum
        Assert.IsFalse(player.CanMove());
    }
}
