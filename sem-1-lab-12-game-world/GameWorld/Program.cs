using GameReplay;

public static class Program
{
    private static void Main()
    {
        try
        {
            string worldPath = Path.Combine(AppContext.BaseDirectory, "world.txt");
            string interactionsPath = Path.Combine(AppContext.BaseDirectory, "interactions.txt");

            World world = World.Load(worldPath);
            GameSession session = new GameSession(world, interactionsPath);
            ReplayScreen.Run(session);
        }
        catch (Exception exception)
        {
            Console.WriteLine(exception.Message);
        }
    }
}
