using Newtonsoft.Json;

namespace CharacterRPG;

internal class Program
{
    private static void Main()
    {
        try
        {
            string path = Path.Combine(AppContext.BaseDirectory, "character.txt");
            Character player = ReadCharacterFromFileNonJson(path);

            while (true)
            {
                Console.Clear();
                Console.WriteLine("1 - Показать информацию о персонаже");
                Console.WriteLine("2 - Получить урон");
                Console.WriteLine("3 - Восстановить здоровье");
                Console.WriteLine("4 - Получить опыт");
                Console.WriteLine("5 - Получить золото");
                Console.WriteLine("6 - Потратить золото");
                Console.WriteLine("7 - Повысить уровень");
                Console.WriteLine("0 - Выход");
                Console.Write("> ");

                string command = Console.ReadLine() ?? "";

                if (command == "0")
                {
                    return;
                }

                try
                {
                    switch (command)
                    {
                        case "1":
                            Console.WriteLine(player);
                            break;
                        case "2":
                        {
                            Console.Write("Введите количество урона: ");

                            if (!int.TryParse(Console.ReadLine(), out int damage))
                            {
                                throw new FormatException("Введите целое число.");
                            }

                            player.GetDamage(damage);
                            Console.WriteLine(player);
                            break;
                        }
                        case "3":
                        {
                            Console.Write("Введите количество восстановления: ");

                            if (!int.TryParse(Console.ReadLine(), out int healAmount))
                            {
                                throw new FormatException("Введите целое число.");
                            }

                            player.Heal(healAmount);
                            Console.WriteLine(player);
                            break;
                        }
                        case "4":
                        {
                            Console.Write("Введите количество опыта: ");

                            if (!int.TryParse(Console.ReadLine(), out int experience))
                            {
                                throw new FormatException("Введите целое число.");
                            }

                            player.AddExperience(experience);
                            Console.WriteLine(player);
                            break;
                        }
                        case "5":
                        {
                            Console.Write("Введите количество золота: ");

                            if (!int.TryParse(Console.ReadLine(), out int gold))
                            {
                                throw new FormatException("Введите целое число.");
                            }

                            player.AddGold(gold);
                            Console.WriteLine(player);
                            break;
                        }
                        case "6":
                        {
                            Console.Write("Введите количество золота для траты: ");

                            if (!int.TryParse(Console.ReadLine(), out int spendAmount))
                            {
                                throw new FormatException("Введите целое число.");
                            }

                            if (!player.TrySpendGold(spendAmount))
                            {
                                Console.WriteLine("Недостаточно золота.");
                            }
                            else
                            {
                                Console.WriteLine(player);
                            }

                            break;
                        }
                        case "7":
                        {
                            Console.Write("Введите количество уровней: ");

                            if (!int.TryParse(Console.ReadLine(), out int upgradeAmount))
                            {
                                throw new FormatException("Введите целое число.");
                            }

                            player.UpgradeLevel(upgradeAmount);
                            Console.WriteLine(player);
                            break;
                        }
                        default:
                            Console.WriteLine("Неизвестная команда.");
                            break;
                    }
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                }

                Console.WriteLine("Нажмите Enter для продолжения.");
                Console.ReadLine();
            }
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }
    }

    public static Character ReadCharacterFromFile(string path)
    {
        if (!File.Exists(path))
        {
            throw new FileNotFoundException($"Не найден файл по пути: {path}");
        }

        string json = File.ReadAllText(path);

        try
        {
            Character character = JsonConvert.DeserializeObject<Character>(json);

            if (character == null)
            {
                throw new NullReferenceException("Файл пуст.");
            }

            return character;
        }
        catch (Exception e)
        {
            throw new Exception(e.Message);
        }
    }

    public static Character ReadCharacterFromFileNonJson(string path)
    {
        if (!File.Exists(path))
        {
            throw new FileNotFoundException($"Не найден файл по пути: {path}");
        }

        string[] buffer = File.ReadAllText(path).TrimEnd('\r', '\n').Split('|');

        try
        {
            if (buffer.Length < 8 || buffer.Length > 9)
            {
                throw new FormatException();
            }

            string name = buffer[0];
            string characterClass = buffer[1];
            int maxHealth = int.Parse(buffer[2]);
            int level = int.Parse(buffer[3]);
            int experience = int.Parse(buffer[4]);
            int gold = int.Parse(buffer[5]);
            int strength = int.Parse(buffer[6]);
            int defence = int.Parse(buffer[7]);
            List<string> inventory = new List<string>();

            if (buffer.Length == 9 && !string.IsNullOrWhiteSpace(buffer[8]))
            {
                string[] items = buffer[8].Split(',');

                foreach (string item in items)
                {
                    inventory.Add(item.Trim());
                }
            }

            return new Character(name, characterClass, maxHealth, level, experience, gold, strength, defence,
                inventory);
        }
        catch (Exception)
        {
            throw new Exception("Файл повреждён, структура не соблюдена");
        }
    }

    public static void SaveCharacterToFile(string path, Character character)
    {
    }
}
