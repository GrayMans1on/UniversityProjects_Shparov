namespace GameServerLab;

public class Player
{
    private readonly string _login;
    public string Login => _login;

    private int _level;
    public int Level => _level;

    private int _health;
    public int Health => _health;

    private bool _isOnline;
    public bool IsOnline => _isOnline;

    public Player(string login, int level, int health, bool isOnline)
    {
        if (string.IsNullOrWhiteSpace(login))
        {
            throw new ArgumentException("Логин не может быть пустым.");
        }

        _login = login.Trim();
        SetCharacteristics(level, health);
        _isOnline = isOnline;
    }

    public void SetCharacteristics(int level, int health)
    {
        if (level < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(level), "Уровень не может быть отрицательным.");
        }

        if (health < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(health), "Здоровье не может быть отрицательным.");
        }

        _level = level;
        _health = health;
    }

    public void SetLevel(int level)
    {
        SetCharacteristics(level, _health);
    }

    public void SetHealth(int health)
    {
        SetCharacteristics(_level, health);
    }

    public void SetOnline(bool isOnline)
    {
        _isOnline = isOnline;
    }

    public override string ToString()
    {
        string status = _isOnline ? "Онлайн" : "Офлайн";
        return $"{_login} | Уровень: {_level} | Здоровье: {_health} | {status}";
    }
}
