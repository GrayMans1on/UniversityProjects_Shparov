using GameReplay;
using NUnit.Framework;
using System.Text;

public class WorldTests
{
    private static string TestFile(string fileName)
    {
        return Path.Combine(TestContext.CurrentContext.TestDirectory, fileName);
    }

    private static World LoadWorld()
    {
        return World.Load(TestFile("world.txt"));
    }

    private static GameSession CreateSession(string logPath = "game.log")
    {
        return new GameSession(LoadWorld(), TestFile("interactions.txt"), logPath);
    }

    private static void RunSteps(GameSession session, int count)
    {
        for (int i = 0; i < count; i++)
        {
            session.Step();
        }
    }

    [Test]
    public void Player_StartsWithFullHealth()
    {
        Player player = new Player();

        Assert.That(player.Health, Is.EqualTo(30));
        Assert.That(player.MaxHealth, Is.EqualTo(30));
    }

    [Test]
    public void Player_GetDamage_ReducesHealth()
    {
        Player player = new Player();
        player.GetDamage(10);

        Assert.That(player.Health, Is.EqualTo(20));
    }

    [Test]
    public void Player_GetDamage_StopsAtZero()
    {
        Player player = new Player();
        player.GetDamage(40);

        Assert.That(player.Health, Is.EqualTo(0));
    }

    [Test]
    public void Player_GetDamage_AtZeroDoesNotChangeHealth()
    {
        Player player = new Player();
        player.GetDamage(30);
        player.GetDamage(10);

        Assert.That(player.Health, Is.EqualTo(0));
    }

    [Test]
    public void Player_Heal_IncreasesHealth()
    {
        Player player = new Player();
        player.GetDamage(15);
        player.Heal(5);

        Assert.That(player.Health, Is.EqualTo(20));
    }

    [Test]
    public void Player_Heal_StopsAtMaxHealth()
    {
        Player player = new Player();
        player.GetDamage(2);
        player.Heal(5);

        Assert.That(player.Health, Is.EqualTo(30));
    }

    [Test]
    public void Player_Heal_WorksAtZeroHealth()
    {
        Player player = new Player();
        player.GetDamage(30);
        player.Heal(5);

        Assert.That(player.Health, Is.EqualTo(5));
    }

    [Test]
    public void Player_GetDamage_RejectsZero()
    {
        Player player = new Player();

        Assert.Throws<ArgumentOutOfRangeException>(() =>
        {
            player.GetDamage(0);
        });
    }

    [Test]
    public void Player_Heal_RejectsNegativeAmount()
    {
        Player player = new Player();

        Assert.Throws<ArgumentOutOfRangeException>(() =>
        {
            player.Heal(-5);
        });
    }

    [Test]
    public void Monster_Interact_ChangesHealthAndReturnsMessage()
    {
        Player player = new Player();
        GameObject monster = new Monster(5, 1);

        string result = monster.Interact(player);

        Assert.That(player.Health, Is.EqualTo(20));
        Assert.That(result, Is.EqualTo("Монстр нанёс 10 урона."));
    }

    [Test]
    public void Monster_Interact_DoesNotDisappear()
    {
        Player player = new Player();
        GameObject monster = new Monster(5, 1);

        monster.Interact(player);
        monster.Interact(player);

        Assert.That(player.Health, Is.EqualTo(10));
        Assert.That(monster.MapSymbol, Is.EqualTo('M'));
    }

    [Test]
    public void GameObject_StoresCoordinates()
    {
        GameObject monster = new Monster(5, 1);

        Assert.That(monster.X, Is.EqualTo(5));
        Assert.That(monster.Y, Is.EqualTo(1));
    }

    [Test]
    public void Campfire_Interact_HealsPlayer()
    {
        Player player = new Player();
        player.GetDamage(10);
        GameObject campfire = new Campfire(5, 4);

        string result = campfire.Interact(player);

        Assert.That(player.Health, Is.EqualTo(25));
        Assert.That(result, Is.EqualTo("Костёр восстановил 5 здоровья."));
        Assert.That(campfire.MapSymbol, Is.EqualTo('F'));
    }

    [Test]
    public void Campfire_Interact_AtFullHealth()
    {
        Player player = new Player();
        GameObject campfire = new Campfire(5, 4);

        Assert.That(campfire.Interact(player), Is.EqualTo("У игрока уже полное здоровье."));
        Assert.That(player.Health, Is.EqualTo(30));
    }

    [Test]
    public void Campfire_Interact_HealsOnlyMissingHealth()
    {
        Player player = new Player();
        player.GetDamage(2);
        GameObject campfire = new Campfire(5, 4);

        Assert.That(campfire.Interact(player), Is.EqualTo("Костёр восстановил 2 здоровья."));
        Assert.That(player.Health, Is.EqualTo(30));
    }

    [Test]
    public void Chest_InitiallyClosed()
    {
        GameObject chest = new Chest(7, 3);

        Assert.That(chest.MapSymbol, Is.EqualTo('C'));
    }

    [Test]
    public void Chest_Interact_ChangesMapSymbol()
    {
        Player player = new Player();
        GameObject chest = new Chest(7, 3);

        Assert.That(chest.Interact(player), Is.EqualTo("Сундук открыт."));
        Assert.That(chest.MapSymbol, Is.EqualTo('c'));
        Assert.That(player.Health, Is.EqualTo(30));
    }

    [Test]
    public void Chest_Interact_AgainKeepsChestOpen()
    {
        Player player = new Player();
        GameObject chest = new Chest(7, 3);

        chest.Interact(player);

        Assert.That(chest.Interact(player), Is.EqualTo("Сундук уже открыт."));
        Assert.That(chest.MapSymbol, Is.EqualTo('c'));
    }

    [Test]
    public void World_Load_SetsDimensionsAndPlayer()
    {
        World world = LoadWorld();

        Assert.That(world.Width, Is.EqualTo(12));
        Assert.That(world.Height, Is.EqualTo(7));
        Assert.That(world.Player.Health, Is.EqualTo(30));
    }

    [Test]
    public void World_GetMapRows_MatchesInput()
    {
        World world = LoadWorld();
        string[] rows = world.GetMapRows();

        Assert.That(rows, Is.EqualTo(new string[]
        {
            "############",
            "#....M...M.#",
            "#..P.......#",
            "#......C...#",
            "#....F.....#",
            "#.F......C.#",
            "############"
        }));
    }

    [Test]
    public void World_FindAt_FindsMonster()
    {
        World world = LoadWorld();

        Assert.That(world.FindAt(5, 1).MapSymbol, Is.EqualTo('M'));
    }

    [Test]
    public void World_FindAt_FindsCampfire()
    {
        World world = LoadWorld();

        Assert.That(world.FindAt(2, 5).MapSymbol, Is.EqualTo('F'));
    }

    [Test]
    public void World_FindAt_FindsChest()
    {
        World world = LoadWorld();

        Assert.That(world.FindAt(9, 5).MapSymbol, Is.EqualTo('C'));
    }

    [Test]
    public void World_FindAt_ReturnsNullForEmptyCell()
    {
        Assert.That(LoadWorld().FindAt(2, 2), Is.Null);
    }

    [Test]
    public void World_FindAt_ReturnsNullForWall()
    {
        Assert.That(LoadWorld().FindAt(0, 1), Is.Null);
    }

    [Test]
    public void World_FindAt_ReturnsNullForPlayer()
    {
        Assert.That(LoadWorld().FindAt(3, 2), Is.Null);
    }

    [Test]
    public void World_FindAt_ReturnsNullOutsideMap()
    {
        World world = LoadWorld();

        Assert.That(world.FindAt(-1, 0), Is.Null);
        Assert.That(world.FindAt(12, 2), Is.Null);
        Assert.That(world.FindAt(0, 7), Is.Null);
    }

    [Test]
    public void Interact_ChangesPlayerHealthDependingOnObject()
    {
        World world = LoadWorld();
        GameObject monster = world.FindAt(5, 1);
        GameObject campfire = world.FindAt(5, 4);

        monster.Interact(world.Player);
        Assert.That(world.Player.Health, Is.EqualTo(20));

        campfire.Interact(world.Player);
        Assert.That(world.Player.Health, Is.EqualTo(25));
    }

    [Test]
    public void Interact_TwiceWithSameChest_ReportsDifferentResults()
    {
        World world = LoadWorld();
        GameObject chest = world.FindAt(7, 3);

        string firstResult = chest.Interact(world.Player);
        string secondResult = chest.Interact(world.Player);

        Assert.That(secondResult, Is.Not.EqualTo(firstResult));
    }

    [Test]
    public void World_GetMapRows_ShowsOnlyOpenedChest()
    {
        World world = LoadWorld();
        world.FindAt(7, 3).Interact(world.Player);

        string[] rows = world.GetMapRows();

        Assert.That(rows[3][7], Is.EqualTo('c'));
        Assert.That(rows[5][9], Is.EqualTo('C'));
    }

    [Test]
    public void Session_GetFrame_InitialState()
    {
        GameSession session = CreateSession();
        ReplayFrame frame = session.GetFrame();

        Assert.That(frame.Health, Is.EqualTo(30));
        Assert.That(frame.CompletedSteps, Is.EqualTo(0));
        Assert.That(frame.TotalSteps, Is.EqualTo(18));
        Assert.That(frame.LastTarget, Is.Null);
        Assert.That(frame.LogText, Is.Empty);
    }

    [Test]
    public void Session_FirstStep_AtFullHealth()
    {
        GameSession session = CreateSession();
        session.Step();

        ReplayFrame frame = session.GetFrame();

        Assert.That(frame.CompletedSteps, Is.EqualTo(1));
        Assert.That(frame.Health, Is.EqualTo(30));
        Assert.That(frame.LastTarget, Is.EqualTo(new ReplayCell(5, 4)));
        Assert.That(frame.LogText, Does.Contain("У игрока уже полное здоровье."));
    }

    [Test]
    public void Session_SecondStep_MonsterAttacks()
    {
        GameSession session = CreateSession();
        RunSteps(session, 2);

        ReplayFrame frame = session.GetFrame();

        Assert.That(frame.Health, Is.EqualTo(20));
        Assert.That(frame.LastTarget, Is.EqualTo(new ReplayCell(5, 1)));
        Assert.That(frame.LogText, Does.Contain("Здоровье: 20."));
    }

    [Test]
    public void Session_GetFrame_DoesNotAdvanceScenario()
    {
        GameSession session = CreateSession();
        session.Step();

        ReplayFrame first = session.GetFrame();
        ReplayFrame second = session.GetFrame();

        Assert.That(second.CompletedSteps, Is.EqualTo(first.CompletedSteps));
        Assert.That(second.Health, Is.EqualTo(first.Health));
        Assert.That(second.LogText, Is.EqualTo(first.LogText));
    }

    [Test]
    public void Session_EmptyCellAndWall_DoNotStopScenario()
    {
        GameSession session = CreateSession();
        RunSteps(session, 6);
        Assert.That(session.GetFrame().Health, Is.EqualTo(15));
        Assert.That(session.GetFrame().LastTarget, Is.EqualTo(new ReplayCell(0, 1)));

        RunSteps(session, 6);
        Assert.That(session.GetFrame().CompletedSteps, Is.EqualTo(12));
        Assert.That(session.GetFrame().LastTarget, Is.EqualTo(new ReplayCell(2, 2)));
        Assert.That(session.GetFrame().LogText, Does.Contain("Объект для взаимодействия отсутствует."));
    }

    [Test]
    public void Session_ZeroHealth_DoesNotStopScenario()
    {
        GameSession session = CreateSession();
        RunSteps(session, 14);

        Assert.That(session.GetFrame().Health, Is.EqualTo(0));

        session.Step();

        Assert.That(session.GetFrame().CompletedSteps, Is.EqualTo(15));
        Assert.That(session.GetFrame().Health, Is.EqualTo(5));
    }

    [Test]
    public void Session_OutsideMap_StillRecordsTarget()
    {
        GameSession session = CreateSession();
        RunSteps(session, 16);

        ReplayFrame frame = session.GetFrame();

        Assert.That(frame.LastTarget, Is.EqualTo(new ReplayCell(12, 2)));
        Assert.That(frame.CompletedSteps, Is.EqualTo(16));
        Assert.That(frame.Health, Is.EqualTo(5));
        Assert.That(frame.LogText, Does.Contain("Ход 16 | (12, 2) | Объект для взаимодействия отсутствует."));
    }

    [Test]
    public void Session_FullScenario_SavesExactJournalAndStops()
    {
        string logPath = Path.GetTempFileName();

        try
        {
            File.Delete(logPath);
            GameSession session = CreateSession(logPath);
            RunSteps(session, 17);

            Assert.That(File.Exists(logPath), Is.False);

            session.Step();
            ReplayFrame frame = session.GetFrame();

            Assert.That(frame.Health, Is.EqualTo(10));
            Assert.That(frame.CompletedSteps, Is.EqualTo(18));
            Assert.That(frame.MapRows[3][7], Is.EqualTo('c'));
            Assert.That(frame.MapRows[5][9], Is.EqualTo('c'));
            Assert.That(frame.LastTarget, Is.EqualTo(new ReplayCell(5, 4)));
            Assert.That(File.Exists(logPath), Is.True);

            string expected = File.ReadAllText(TestFile("example-game.log.txt"));
            Assert.That(frame.LogText.Replace("\r\n", "\n"), Is.EqualTo(expected.Replace("\r\n", "\n")));
            Assert.That(File.ReadAllText(logPath), Is.EqualTo(frame.LogText));

            session.Step();

            Assert.That(session.GetFrame().CompletedSteps, Is.EqualTo(18));
            Assert.That(session.GetFrame().Health, Is.EqualTo(10));
            Assert.That(session.GetFrame().LogText, Is.EqualTo(frame.LogText));
            Assert.That(File.ReadAllText(logPath), Is.EqualTo(frame.LogText));
        }
        finally
        {
            File.Delete(logPath);
        }
    }

    [Test]
    public void AppendGameEvent_AddsFormattedLine()
    {
        StringBuilder log = new StringBuilder();
        log.AppendGameEvent(1, 5, 4, "Костёр.");

        Assert.That(log.ToString(), Is.EqualTo("Ход 1 | (5, 4) | Костёр." + Environment.NewLine));
    }
}
