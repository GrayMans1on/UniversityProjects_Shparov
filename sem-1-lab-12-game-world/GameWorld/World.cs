public class World
{
    private readonly char[,] _map;
    private readonly List<GameObject> _objects;

    public int Width { get; }
    public int Height { get; }
    public Player Player { get; }

    private World(int width, int height, char[,] map, List<GameObject> objects, Player player)
    {
        Width = width;
        Height = height;
        _map = map;
        _objects = objects;
        Player = player;
    }

    public static World Load(string path)
    {
        string[] lines = File.ReadAllLines(path);
        string[] sizes = lines[0].Split('|');
        int width = int.Parse(sizes[0]);
        int height = int.Parse(sizes[1]);

        if (width <= 0 || height <= 0 || lines.Length != height + 1)
        {
            throw new InvalidDataException("Некорректные размеры карты.");
        }

        char[,] map = new char[height, width];
        List<GameObject> objects = new List<GameObject>();
        Player player = null;

        for (int y = 0; y < height; y++)
        {
            string row = lines[y + 1];

            if (row.Length != width)
            {
                throw new InvalidDataException("Некорректная ширина строки карты.");
            }

            for (int x = 0; x < width; x++)
            {
                char symbol = row[x];
                map[y, x] = '.';

                switch (symbol)
                {
                    case '#':
                    case '.':
                        map[y, x] = symbol;
                        break;
                    case 'P':
                        if (player != null)
                        {
                            throw new InvalidDataException("На карте несколько игроков.");
                        }

                        player = new Player();
                        map[y, x] = 'P';
                        break;
                    case 'M':
                        objects.Add(new Monster(x, y));
                        break;
                    case 'F':
                        objects.Add(new Campfire(x, y));
                        break;
                    case 'C':
                        objects.Add(new Chest(x, y));
                        break;
                    default:
                        throw new InvalidDataException("Неизвестный символ карты.");
                }
            }
        }

        if (player == null)
        {
            throw new InvalidDataException("На карте отсутствует игрок.");
        }

        return new World(width, height, map, objects, player);
    }

    public GameObject FindAt(int x, int y)
    {
        if (x < 0 || x >= Width || y < 0 || y >= Height)
        {
            return null;
        }

        foreach (GameObject gameObject in _objects)
        {
            if (gameObject.X == x && gameObject.Y == y)
            {
                return gameObject;
            }
        }

        return null;
    }

    public string[] GetMapRows()
    {
        string[] rows = new string[Height];

        for (int y = 0; y < Height; y++)
        {
            string row = "";

            for (int x = 0; x < Width; x++)
            {
                GameObject gameObject = FindAt(x, y);

                if (gameObject == null)
                {
                    row += _map[y, x];
                }
                else
                {
                    row += gameObject.MapSymbol;
                }
            }

            rows[y] = row;
        }

        return rows;
    }
}
