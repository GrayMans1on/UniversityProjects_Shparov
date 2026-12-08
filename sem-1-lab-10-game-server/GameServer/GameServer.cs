namespace GameServerLab;

public class GameServer
{
    private readonly List<Player> _players = new List<Player>();
    private readonly Dictionary<string, Player> _playersByLogin = new Dictionary<string, Player>();

    public List<Player> Players => new List<Player>(_players);

    private void AddPlayer(Player player)
    {
        if (_playersByLogin.ContainsKey(player.Login))
        {
            throw new InvalidOperationException($"Игрок {player.Login} уже существует.");
        }

        _playersByLogin.Add(player.Login, player);
        _players.Add(player);
    }

    public bool FindByLogin(string login, out Player player)
    {
        if (string.IsNullOrWhiteSpace(login))
        {
            throw new ArgumentException("Логин не может быть пустым.");
        }

        return _playersByLogin.TryGetValue(login.Trim(), out player);
    }

    public Player FindByLogin(string login)
    {
        if (!FindByLogin(login, out Player player))
        {
            throw new KeyNotFoundException($"Игрок {login} не найден.");
        }

        return player;
    }

    public bool FindByLoginInList(string login, out Player player)
    {
        if (string.IsNullOrWhiteSpace(login))
        {
            throw new ArgumentException("Логин не может быть пустым.");
        }

        login = login.Trim();

        foreach (Player currentPlayer in _players)
        {
            if (currentPlayer.Login == login)
            {
                player = currentPlayer;
                return true;
            }
        }

        player = null;
        return false;
    }

    public void ConnectPlayer(string login)
    {
        if (FindByLogin(login, out Player player))
        {
            if (player.IsOnline)
            {
                throw new InvalidOperationException($"Игрок {player.Login} уже подключён.");
            }

            player.SetOnline(true);
        }
        else
        {
            AddPlayer(new Player(login, 1, 100, true));
        }
    }

    public void DisconnectPlayer(string login)
    {
        Player player = FindByLogin(login);

        if (!player.IsOnline)
        {
            throw new InvalidOperationException($"Игрок {player.Login} уже отключён.");
        }

        player.SetOnline(false);
    }

    public void UpdatePlayer(string login, int level, int health)
    {
        Player player = FindByLogin(login);
        player.SetCharacteristics(level, health);
    }

    public static GameServer Load(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            throw new ArgumentException("Путь к файлу не может быть пустым.");
        }

        path = Path.Combine(AppContext.BaseDirectory, path);

        if (!File.Exists(path))
        {
            throw new FileNotFoundException($"Файл не найден: {path}", path);
        }

        GameServer server = new GameServer();
        string[] lines = File.ReadAllLines(path);

        for (int i = 0; i < lines.Length; i++)
        {
            string line = lines[i].Trim();

            if (line == "")
            {
                continue;
            }

            string[] buffer = line.Split('|');

            if (buffer.Length != 4)
            {
                throw new InvalidDataException($"Строка {i + 1}: требуется четыре поля.");
            }

            try
            {
                string login = buffer[0];
                int level = int.Parse(buffer[1]);
                int health = int.Parse(buffer[2]);
                bool isOnline = bool.Parse(buffer[3]);

                Player player = new Player(login, level, health, isOnline);
                server.AddPlayer(player);
            }
            catch (Exception e)
            {
                throw new InvalidDataException($"Строка {i + 1}: {e.Message}");
            }
        }

        return server;
    }

    public override string ToString()
    {
        string result = $"Всего игроков: {_players.Count}\n";

        foreach (Player player in _players)
        {
            result += player.ToString() + "\n";
        }

        return result;
    }
}
