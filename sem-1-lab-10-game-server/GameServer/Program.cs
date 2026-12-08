using System.Diagnostics;

namespace GameServerLab;

public class Program
{
    private static void Main()
    {
        try
        {
            GameServer server = GameServer.Load("players.csv");

            while (true)
            {
                Console.WriteLine("\n1 - Подключить игрока");
                Console.WriteLine("2 - Отключить игрока");
                Console.WriteLine("3 - Показать всех игроков");
                Console.WriteLine("4 - Найти игрока");
                Console.WriteLine("5 - Изменить характеристики");
                Console.WriteLine("6 - Показать информацию");
                Console.WriteLine("7 - Сравнить скорость поиска");
                Console.WriteLine("0 - Выход");
                Console.Write("> ");

                string command = Console.ReadLine();

                if (command == null || command == "0")
                {
                    return;
                }

                try
                {
                    switch (command)
                    {
                        case "1":
                        {
                            Console.Write("Логин: ");
                            server.ConnectPlayer(Console.ReadLine());
                            Console.WriteLine("Игрок подключён.");
                            break;
                        }
                        case "2":
                        {
                            Console.Write("Логин: ");
                            server.DisconnectPlayer(Console.ReadLine());
                            Console.WriteLine("Игрок отключён.");
                            break;
                        }
                        case "3":
                        {
                            Console.WriteLine(server);
                            break;
                        }
                        case "4":
                        {
                            Console.Write("Логин: ");
                            string login = Console.ReadLine();

                            if (server.FindByLogin(login, out Player player))
                            {
                                Console.WriteLine($"Найден игрок: {player.Login}");
                            }
                            else
                            {
                                Console.WriteLine("Игрок не найден.");
                            }

                            break;
                        }
                        case "5":
                        {
                            Console.Write("Логин: ");
                            Player player = server.FindByLogin(Console.ReadLine());
                            Console.WriteLine(player);
                            Console.WriteLine("1 - Изменить уровень");
                            Console.WriteLine("2 - Изменить здоровье");
                            Console.WriteLine("3 - Изменить обе характеристики");
                            Console.Write("> ");

                            string choice = Console.ReadLine();
                            int level = player.Level;
                            int health = player.Health;

                            if (choice != "1" && choice != "2" && choice != "3")
                            {
                                throw new ArgumentException("Неизвестная команда.");
                            }

                            if (choice == "1" || choice == "3")
                            {
                                Console.Write("Новый уровень: ");
                                level = int.Parse(Console.ReadLine());
                            }

                            if (choice == "2" || choice == "3")
                            {
                                Console.Write("Новое здоровье: ");
                                health = int.Parse(Console.ReadLine());
                            }

                            server.UpdatePlayer(player.Login, level, health);
                            Console.WriteLine(player);
                            break;
                        }
                        case "6":
                        {
                            Console.Write("Логин: ");
                            Console.WriteLine(server.FindByLogin(Console.ReadLine()));
                            break;
                        }
                        case "7":
                        {
                            GameServer original = GameServer.Load("players.csv");
                            GameServer large = GameServer.Load("players-large.csv");

                            Console.WriteLine("\nИсходная база:");
                            CompareSearch(original);

                            Console.WriteLine("\nБольшая база:");
                            CompareSearch(large);
                            break;
                        }
                        default:
                        {
                            Console.WriteLine("Неизвестная команда.");
                            break;
                        }
                    }
                }
                catch (Exception e)
                {
                    Console.WriteLine($"Ошибка: {e.Message}");
                }
            }
        }
        catch (Exception e)
        {
            Console.WriteLine($"Ошибка запуска: {e.Message}");
        }
    }

    public static void CompareSearch(GameServer server)
    {
        List<Player> players = server.Players;

        if (players.Count == 0)
        {
            throw new InvalidOperationException("В базе нет игроков.");
        }

        string login = players[players.Count - 1].Login;
        int repetitions = 10000;

        // Warm up both search methods before measuring.
        if (!server.FindByLoginInList(login, out Player playerFromList) ||
            !server.FindByLogin(login, out Player playerFromDictionary))
        {
            throw new InvalidOperationException("Игрок не найден в одной из коллекций.");
        }

        if (playerFromList != playerFromDictionary)
        {
            throw new InvalidOperationException("Коллекции содержат разные объекты.");
        }

        Console.WriteLine($"Игроков: {players.Count}; логин: {login}; повторений: {repetitions}");

        for (int attempt = 1; attempt <= 3; attempt++)
        {
            Stopwatch stopwatch = Stopwatch.StartNew();

            for (int i = 0; i < repetitions; i++)
            {
                if (!server.FindByLoginInList(login, out playerFromList))
                {
                    throw new InvalidOperationException("Ошибка поиска в списке.");
                }
            }

            stopwatch.Stop();
            double listTime = stopwatch.Elapsed.TotalMilliseconds;

            stopwatch = Stopwatch.StartNew();

            for (int i = 0; i < repetitions; i++)
            {
                if (!server.FindByLogin(login, out playerFromDictionary))
                {
                    throw new InvalidOperationException("Ошибка поиска в словаре.");
                }
            }

            stopwatch.Stop();
            double dictionaryTime = stopwatch.Elapsed.TotalMilliseconds;

            Console.WriteLine($"Замер {attempt}: List = {listTime:F4} мс; Dictionary = {dictionaryTime:F4} мс");
        }
    }
}
