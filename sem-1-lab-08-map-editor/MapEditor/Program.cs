using Newtonsoft.Json;

namespace MapEditor;

public class Program
{
    private static void Main()
    {
        try
        {
            string mapPath = Path.Combine(AppContext.BaseDirectory, "map.txt");
            string[] lines = File.ReadAllLines(mapPath);

            if (lines.Length == 0)
            {
                throw new InvalidDataException("Файл карты пуст.");
            }

            string[] dimensions = lines[0].Split('|');

            if (dimensions.Length != 2)
            {
                throw new InvalidDataException("Первая строка должна содержать ширину и высоту карты.");
            }

            int width = int.Parse(dimensions[0]);
            int height = int.Parse(dimensions[1]);

            if (width <= 0 || height <= 0 || lines.Length != height + 1)
            {
                throw new InvalidDataException("Размеры карты не соответствуют содержимому файла.");
            }

            List<Cell> cells = new List<Cell>();
            Position playerPosition = new Position(1, 1);
            bool playerFound = false;

            for (int y = 0; y < height; y++)
            {
                string row = lines[y + 1];

                if (row.Length != width)
                {
                    throw new InvalidDataException("Длина строки карты не соответствует её ширине.");
                }

                for (int x = 0; x < width; x++)
                {
                    Position position = new Position(x + 1, y + 1);

                    switch (row[x])
                    {
                        case '#':
                            cells.Add(new Cell(CellType.Wall, position));
                            break;
                        case 'W':
                            cells.Add(new Cell(CellType.Water, position));
                            break;
                        case 'P':
                            if (playerFound)
                            {
                                throw new InvalidDataException("На карте может находиться только один игрок.");
                            }

                            playerPosition = position;
                            playerFound = true;
                            break;
                        case '.':
                            break;
                        default:
                            throw new InvalidDataException($"Неизвестный символ карты: {row[x]}");
                    }
                }
            }

            if (!playerFound)
            {
                throw new InvalidDataException("На карте не найден игрок.");
            }

            Map map = new Map(width, height, cells.ToArray(), new Player(playerPosition));
            string snapshot = "";
            bool hasSnapshot = false;

            while (true)
            {
                Console.Clear();
                Console.WriteLine(map);
                Console.WriteLine("1 - Показать карту");
                Console.WriteLine("2 - Изменить клетку");
                Console.WriteLine("3 - Переместить игрока");
                Console.WriteLine("4 - Создать снимок карты");
                Console.WriteLine("5 - Восстановить снимок");
                Console.WriteLine("6 - Создать новую карту");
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
                            Console.WriteLine("Текущая карта показана выше.");
                            break;
                        case "2":
                        {
                            Console.Write("Введите X: ");
                            int x = int.Parse(Console.ReadLine() ?? "");
                            Console.Write("Введите Y: ");
                            int y = int.Parse(Console.ReadLine() ?? "");
                            Console.WriteLine("1 - Земля");
                            Console.WriteLine("2 - Стена");
                            Console.WriteLine("3 - Вода");
                            Console.Write("> ");

                            string cellType = Console.ReadLine() ?? "";
                            Position position = new Position(x, y);

                            switch (cellType)
                            {
                                case "1":
                                {
                                    int index = map.FindCellIndex(position);

                                    if (index >= 0)
                                    {
                                        map.RemoveCell(map.Cells[index]);
                                    }
                                    else
                                    {
                                        Console.WriteLine("Клетка уже является землёй.");
                                    }

                                    break;
                                }
                                case "2":
                                    map.ChangeCell(new Cell(CellType.Wall, position));
                                    break;
                                case "3":
                                    map.ChangeCell(new Cell(CellType.Water, position));
                                    break;
                                default:
                                    throw new ArgumentException("Неизвестный тип клетки.");
                            }

                            break;
                        }
                        case "3":
                        {
                            Console.WriteLine("Введите направление: W/A/S/D");
                            string move = (Console.ReadLine() ?? "").ToUpperInvariant();
                            Direction direction;

                            switch (move)
                            {
                                case "W":
                                    direction = Direction.North;
                                    break;
                                case "S":
                                    direction = Direction.South;
                                    break;
                                case "A":
                                    direction = Direction.West;
                                    break;
                                case "D":
                                    direction = Direction.East;
                                    break;
                                default:
                                    throw new ArgumentException("Неизвестное направление.");
                            }

                            if (!map.TryMovePlayer(direction))
                            {
                                Console.WriteLine("Перемещение невозможно.");
                            }
                            else
                            {
                                Console.WriteLine("Игрок перемещён.");
                            }

                            break;
                        }
                        case "4":
                            snapshot = JsonConvert.SerializeObject(map, Formatting.Indented);
                            hasSnapshot = true;
                            Console.WriteLine("Снимок карты создан.");
                            break;
                        case "5":
                        {
                            if (!hasSnapshot)
                            {
                                Console.WriteLine("Сначала создайте снимок карты.");
                                break;
                            }

                            map = JsonConvert.DeserializeObject<Map>(snapshot)
                                ?? throw new InvalidDataException("Не удалось восстановить снимок карты.");
                            Console.WriteLine("Карта восстановлена.");
                            break;
                        }
                        case "6":
                        {
                            Console.Write("Введите ширину: ");
                            int newWidth = int.Parse(Console.ReadLine() ?? "");
                            Console.Write("Введите высоту: ");
                            int newHeight = int.Parse(Console.ReadLine() ?? "");
                            Console.Write("Введите X игрока: ");
                            int playerX = int.Parse(Console.ReadLine() ?? "");
                            Console.Write("Введите Y игрока: ");
                            int playerY = int.Parse(Console.ReadLine() ?? "");

                            map = new Map(newWidth, newHeight, Array.Empty<Cell>(),
                                new Player(new Position(playerX, playerY)));
                            Console.WriteLine("Новая карта создана.");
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

    public static Map LoadMap(string path)
    {
        string json = File.ReadAllText(path);
        Map map = JsonConvert.DeserializeObject<Map>(json)
            ?? throw new InvalidDataException("Файл карты пуст или повреждён.");

        return map;
    }

    public static void SaveMap(Map map, string path)
    {
        string json = JsonConvert.SerializeObject(map, Formatting.Indented);
        File.WriteAllText(path, json);
    }
}
