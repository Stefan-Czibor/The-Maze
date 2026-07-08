using System.Windows.Forms;
using TheMaze.Logic;

namespace TheMazeTests;


[TestClass]
public class GameTests
{
    private Map map;
    private Settings settings;

    [TestInitialize]
    public void Initialize()
    {
        map = new Map(30, 30, 3, 2);
        settings = new Settings
        {
            playerSlowness = 1, 
        };
    }

    [TestMethod]
    public void DetectWinWhenPlayerReachesEnd()
    {
        Game game =  new Game(map, settings);
        game.player.Position = new Pos(map.EndPosition.x, map.EndPosition.y);
        game.Update();
        Assert.IsTrue(game.IsWon);
    }

    [TestMethod]
    public void DetectLoseWhenPlayerIsDead()
    {
        Game game = new Game(map, settings);
        game.player.TakeDamage(settings.playerHealth);
        game.Update();
        Assert.IsTrue(game.IsLost);
    }

    [TestMethod]
    public void RemoveDeadEnemies()
    {
        Game game = new Game(map, settings);

        Enemy target = game.enemies[0];
        target.TakeDamage(Enemy.MAX_HP);
        Assert.IsFalse(target.isAlive);

        game.Update();
        Assert.IsFalse(game.enemies.Contains(target));
    }

    [TestMethod]
    public void HandleKeyPressWorks()
    {
        Game game = new Game(map, settings);
        game.player.Position = new Pos(10, 10);
        map.grid[10, 11] = Map.FLOOR;

        HashSet<Keys> pressedKeys = new HashSet<Keys>{Keys.S};
        game.HandleKeyPress(pressedKeys);

        Assert.AreEqual(10, game.player.Position.x);
        Assert.AreEqual(11, game.player.Position.y);

        // These shouldn't move the player
        pressedKeys.Add(Keys.Space);
        pressedKeys.Add(Keys.T);
        game.HandleKeyPress(pressedKeys);

        Assert.AreEqual(10, game.player.Position.x);
        //Assert.AreEqual(11, game.player.Position.y);
    }
}
