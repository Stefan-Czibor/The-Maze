using TheMaze.Logic;

namespace TheMazeTests;

[TestClass]
public class PlayerTests
{
    private Map map = new Map(20, 20, 2, 2);
    private Settings settings = new Settings();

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
        // slowness = 2
        Player player = new Player(map, settings);

        Assert.IsFalse(player.CanMove());
        Assert.IsTrue(player.CanMove()); // finally has enough momentum
        Assert.IsFalse(player.CanMove());
        Assert.IsTrue(player.CanMove()); // finally has enough momentum
        Assert.IsFalse(player.CanMove());
    }
}
