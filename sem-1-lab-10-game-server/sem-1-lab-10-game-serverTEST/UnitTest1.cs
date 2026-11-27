namespace sem_1_lab_10_game_serverTEST;
using NUnit.Framework;
using lab10;
public class GameServerTests
{
    [Test]
    public void FindByLogin_ReturnsExpectedPlayer()
    {
        var server = GameServer.Load("players.csv");
        Assert.That(server.FindByLogin("PixelMage").Level, Is.EqualTo(12));
    }
}
