using GameServerLab;
using NUnit.Framework;

namespace GameServerLab.Tests;

[TestFixture]
public class GameServerTests
{
    private Player CreatePlayer()
    {
        return new Player("TestPlayer", 5, 80, true);
    }

    private GameServer CreateServer()
    {
        return GameServer.Load("players.csv");
    }

    [Test]
    public void Player_Constructor_SetsCharacteristics()
    {
        Player player = CreatePlayer();

        Assert.That(player.Login, Is.EqualTo("TestPlayer"));
        Assert.That(player.Level, Is.EqualTo(5));
        Assert.That(player.Health, Is.EqualTo(80));
        Assert.That(player.IsOnline, Is.True);
    }

    [Test]
    public void Player_Constructor_TrimsLogin()
    {
        Player player = new Player("  TestPlayer  ", 5, 80, true);
        Assert.That(player.Login, Is.EqualTo("TestPlayer"));
    }

    [TestCase("")]
    [TestCase("   ")]
    public void Player_Constructor_RejectsEmptyLogin(string login)
    {
        Assert.Throws<ArgumentException>(() =>
        {
            new Player(login, 5, 80, true);
        });
    }

    [TestCase(-1, 80)]
    [TestCase(5, -1)]
    public void Player_Constructor_RejectsNegativeCharacteristics(int level, int health)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
        {
            new Player("TestPlayer", level, health, true);
        });
    }

    [Test]
    public void Player_Constructor_AllowsZeroHealth()
    {
        Player player = new Player("TestPlayer", 5, 0, false);
        Assert.That(player.Health, Is.Zero);
        Assert.That(player.IsOnline, Is.False);
    }

    [Test]
    public void Player_SetLevel_ChangesLevelOnly()
    {
        Player player = CreatePlayer();
        player.SetLevel(10);

        Assert.That(player.Level, Is.EqualTo(10));
        Assert.That(player.Health, Is.EqualTo(80));
    }

    [Test]
    public void Player_SetHealth_ChangesHealthOnly()
    {
        Player player = CreatePlayer();
        player.SetHealth(30);

        Assert.That(player.Health, Is.EqualTo(30));
        Assert.That(player.Level, Is.EqualTo(5));
    }

    [Test]
    public void Player_SetCharacteristics_ChangesBothValues()
    {
        Player player = CreatePlayer();
        player.SetCharacteristics(10, 50);

        Assert.That(player.Level, Is.EqualTo(10));
        Assert.That(player.Health, Is.EqualTo(50));
    }

    [Test]
    public void Player_SetLevel_RejectsNegativeValue()
    {
        Player player = CreatePlayer();

        Assert.Throws<ArgumentOutOfRangeException>(() =>
        {
            player.SetLevel(-1);
        });
        Assert.That(player.Level, Is.EqualTo(5));
    }

    [Test]
    public void Player_SetHealth_RejectsNegativeValue()
    {
        Player player = CreatePlayer();

        Assert.Throws<ArgumentOutOfRangeException>(() =>
        {
            player.SetHealth(-1);
        });
        Assert.That(player.Health, Is.EqualTo(80));
    }

    [Test]
    public void Player_SetCharacteristics_PreservesValuesOnError()
    {
        Player player = CreatePlayer();

        Assert.Throws<ArgumentOutOfRangeException>(() =>
        {
            player.SetCharacteristics(10, -1);
        });

        Assert.That(player.Level, Is.EqualTo(5));
        Assert.That(player.Health, Is.EqualTo(80));
    }

    [Test]
    public void Player_SetOnline_ChangesStatus()
    {
        Player player = CreatePlayer();
        player.SetOnline(false);
        Assert.That(player.IsOnline, Is.False);

        player.SetOnline(true);
        Assert.That(player.IsOnline, Is.True);
    }

    [Test]
    public void Player_ToString_ContainsInformation()
    {
        Player player = CreatePlayer();
        string result = player.ToString();

        Assert.That(result, Does.Contain("TestPlayer"));
        Assert.That(result, Does.Contain("Уровень: 5"));
        Assert.That(result, Does.Contain("Здоровье: 80"));
        Assert.That(result, Does.Contain("Онлайн"));
    }

    [Test]
    public void Load_LoadsAllPlayers()
    {
        GameServer server = CreateServer();
        Assert.That(server.Players.Count, Is.EqualTo(5));
    }

    [Test]
    public void FindByLogin_ReturnsExpectedPlayer()
    {
        GameServer server = GameServer.Load("players.csv");
        Assert.That(server.FindByLogin("PixelMage").Level, Is.EqualTo(12));
    }

    [Test]
    public void Load_PreservesOfflinePlayer()
    {
        GameServer server = CreateServer();
        Player player = server.FindByLogin("StoneWolf");

        Assert.That(player.Health, Is.Zero);
        Assert.That(player.IsOnline, Is.False);
    }

    [Test]
    public void Load_PreservesPlayerOrder()
    {
        GameServer server = CreateServer();

        Assert.That(server.Players[0].Login, Is.EqualTo("NorthernFox"));
        Assert.That(server.Players[4].Login, Is.EqualTo("OldMiner"));
    }

    [Test]
    public void FindByLogin_OutReturnsPlayer()
    {
        GameServer server = CreateServer();
        bool found = server.FindByLogin("PixelMage", out Player player);

        Assert.That(found, Is.True);
        Assert.That(player.Health, Is.EqualTo(75));
    }

    [Test]
    public void FindByLogin_ReturnsFalseForUnknownLogin()
    {
        GameServer server = CreateServer();
        bool found = server.FindByLogin("UnknownPlayer", out Player player);

        Assert.That(found, Is.False);
    }

    [Test]
    public void FindByLogin_ThrowsForUnknownLogin()
    {
        GameServer server = CreateServer();

        Assert.Throws<KeyNotFoundException>(() =>
        {
            server.FindByLogin("UnknownPlayer");
        });
    }

    [Test]
    public void FindByLoginInList_FindsPlayer()
    {
        GameServer server = CreateServer();
        bool found = server.FindByLoginInList("OldMiner", out Player player);

        Assert.That(found, Is.True);
        Assert.That(player.Level, Is.EqualTo(4));
    }

    [Test]
    public void FindByLoginInList_ReturnsFalseForUnknownLogin()
    {
        GameServer server = CreateServer();
        bool found = server.FindByLoginInList("UnknownPlayer", out Player player);

        Assert.That(found, Is.False);
    }

    [Test]
    public void Collections_ContainSamePlayerObject()
    {
        GameServer server = CreateServer();
        Assert.That(server.FindByLoginInList("PixelMage", out Player fromList), Is.True);
        Assert.That(server.FindByLogin("PixelMage", out Player fromDictionary), Is.True);
        Assert.That(fromList, Is.SameAs(fromDictionary));
    }

    [Test]
    public void ConnectPlayer_AddsNewPlayer()
    {
        GameServer server = CreateServer();
        server.ConnectPlayer("NewPlayer");

        Player player = server.FindByLogin("NewPlayer");
        Assert.That(server.Players.Count, Is.EqualTo(6));
        Assert.That(player.IsOnline, Is.True);
        Assert.That(player.Level, Is.EqualTo(1));
        Assert.That(player.Health, Is.EqualTo(100));
        Assert.That(server.FindByLoginInList("NewPlayer", out Player fromList), Is.True);
        Assert.That(fromList, Is.SameAs(player));
    }

    [Test]
    public void ConnectPlayer_RejectsAlreadyOnlinePlayer()
    {
        GameServer server = CreateServer();

        Assert.Throws<InvalidOperationException>(() =>
        {
            server.ConnectPlayer("PixelMage");
        });

        Assert.That(server.Players.Count, Is.EqualTo(5));
    }

    [Test]
    public void ConnectPlayer_ReconnectsWithoutDuplicating()
    {
        GameServer server = CreateServer();
        server.ConnectPlayer("OldMiner");

        Player player = server.FindByLogin("OldMiner");
        Assert.That(server.Players.Count, Is.EqualTo(5));
        Assert.That(player.IsOnline, Is.True);
        Assert.That(player.Level, Is.EqualTo(4));
        Assert.That(player.Health, Is.EqualTo(30));
    }

    [Test]
    public void DisconnectPlayer_ChangesStatusWithoutRemoving()
    {
        GameServer server = CreateServer();
        server.DisconnectPlayer("NorthernFox");

        Assert.That(server.FindByLogin("NorthernFox").IsOnline, Is.False);
        Assert.That(server.Players.Count, Is.EqualTo(5));
        Assert.That(server.FindByLoginInList("NorthernFox", out Player player), Is.True);
        Assert.That(player.IsOnline, Is.False);
    }

    [Test]
    public void DisconnectPlayer_RejectsAlreadyOfflinePlayer()
    {
        GameServer server = CreateServer();

        Assert.Throws<InvalidOperationException>(() =>
        {
            server.DisconnectPlayer("OldMiner");
        });

        Assert.That(server.FindByLogin("OldMiner").IsOnline, Is.False);
    }

    [Test]
    public void DisconnectPlayer_RejectsUnknownPlayer()
    {
        GameServer server = CreateServer();

        Assert.Throws<KeyNotFoundException>(() =>
        {
            server.DisconnectPlayer("UnknownPlayer");
        });
    }

    [Test]
    public void UpdatePlayer_ChangesCharacteristicsInBothCollections()
    {
        GameServer server = CreateServer();
        server.UpdatePlayer("PixelMage", 20, 90);

        Assert.That(server.FindByLogin("PixelMage").Level, Is.EqualTo(20));
        Assert.That(server.FindByLogin("PixelMage").Health, Is.EqualTo(90));
        Assert.That(server.FindByLoginInList("PixelMage", out Player player), Is.True);
        Assert.That(player.Level, Is.EqualTo(20));
        Assert.That(player.Health, Is.EqualTo(90));
    }

    [Test]
    public void UpdatePlayer_PreservesCharacteristicsOnError()
    {
        GameServer server = CreateServer();

        Assert.Throws<ArgumentOutOfRangeException>(() =>
        {
            server.UpdatePlayer("PixelMage", 20, -1);
        });

        Assert.That(server.FindByLogin("PixelMage").Level, Is.EqualTo(12));
        Assert.That(server.FindByLogin("PixelMage").Health, Is.EqualTo(75));
    }

    [Test]
    public void UpdatePlayer_RejectsUnknownPlayer()
    {
        GameServer server = CreateServer();

        Assert.Throws<KeyNotFoundException>(() =>
        {
            server.UpdatePlayer("UnknownPlayer", 20, 90);
        });
    }

    [Test]
    public void Players_ReturnsCopyOfList()
    {
        GameServer server = CreateServer();
        List<Player> players = server.Players;
        players.Clear();

        Assert.That(server.Players.Count, Is.EqualTo(5));
        Assert.That(server.FindByLogin("PixelMage").Level, Is.EqualTo(12));
    }

    [Test]
    public void Server_ToString_ContainsAllPlayers()
    {
        GameServer server = CreateServer();
        string result = server.ToString();

        Assert.That(result, Does.Contain("Всего игроков: 5"));
        Assert.That(result, Does.Contain("NorthernFox"));
        Assert.That(result, Does.Contain("PixelMage"));
        Assert.That(result, Does.Contain("StoneWolf"));
        Assert.That(result, Does.Contain("RiverPilot"));
        Assert.That(result, Does.Contain("OldMiner"));
    }

    [Test]
    public void Load_EmptyFile_ReturnsEmptyServer()
    {
        string path = Path.GetTempFileName();

        try
        {
            GameServer server = GameServer.Load(path);
            Assert.That(server.Players, Is.Empty);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [TestCase("TestPlayer|abc|80|true")]
    [TestCase("TestPlayer|5|80|unknown")]
    [TestCase("TestPlayer|5|80")]
    [TestCase("TestPlayer|5|-1|true")]
    [TestCase("TestPlayer|5|80|true\nTestPlayer|6|90|false")]
    public void Load_RejectsInvalidFile(string contents)
    {
        string path = Path.GetTempFileName();

        try
        {
            File.WriteAllText(path, contents);

            Assert.Throws<InvalidDataException>(() =>
            {
                GameServer.Load(path);
            });
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Test]
    public void Load_RejectsMissingFile()
    {
        string path = Path.GetTempFileName();
        File.Delete(path);

        Assert.Throws<FileNotFoundException>(() =>
        {
            GameServer.Load(path);
        });
    }
}
