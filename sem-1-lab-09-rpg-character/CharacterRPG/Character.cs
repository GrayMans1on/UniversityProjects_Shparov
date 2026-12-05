namespace CharacterRPG;

public class Character
{
    private readonly string _name;

    public string Name => _name;

    private readonly string _characterClass;

    public string CharacterClass => _characterClass;

    private int _level;

    public int Level => _level;

    private int _experience;

    public int Experience => _experience;

    private int _health;

    public int Health => _health;

    private readonly int _maxHealth;

    public int MaxHealth => _maxHealth;

    private int _gold;

    public int Gold => _gold;

    private int _strength;

    public int Strength => _strength;

    private int _defence;

    public int Defence => _defence;

    private List<string> _inventory;

    public List<string> Inventory => _inventory.ToList();

    public Character(string name, string characterClass, int maxHealth, int level, int experience, int gold,
        int strength, int defence, List<string> inventory)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentNullException(nameof(name), "Имя не может быть пустым.");
        }

        if (string.IsNullOrWhiteSpace(characterClass))
        {
            throw new ArgumentNullException(nameof(characterClass), "Класс не может быть пустым.");
        }

        if (maxHealth <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(maxHealth), "Максимальное здоровье должно быть больше нуля.");
        }

        if (gold < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(gold), "Золото не может быть меньше нуля.");
        }

        if (level < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(level), "Уровень не может быть меньше нуля.");
        }

        if (experience < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(experience), "Опыт не может быть меньше нуля.");
        }

        if (strength <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(strength), "Сила должна быть больше нуля.");
        }

        if (defence <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(defence), "Защита должна быть больше нуля.");
        }

        if (inventory == null)
        {
            throw new ArgumentNullException(nameof(inventory));
        }

        _inventory = new List<string>();

        foreach (string item in inventory)
        {
            if (string.IsNullOrWhiteSpace(item))
            {
                throw new ArgumentNullException(nameof(inventory), "Каждый предмет должен быть непустой строкой.");
            }

            _inventory.Add(item.Trim());
        }

        _name = name.Trim();
        _characterClass = characterClass.Trim();
        _level = level;
        _experience = experience;
        _health = maxHealth;
        _maxHealth = maxHealth;
        _gold = gold;
        _strength = strength;
        _defence = defence;
    }

    public void GetDamage(int damage)
    {
        if (damage <= 0)
        {
            throw new ArgumentException("Урон должен быть положительным.", nameof(damage));
        }

        _health -= damage;

        if (_health <= 0)
        {
            _health = 0;
            throw new Exception("Персонаж умер!");
        }
    }

    public void Heal(int healAmount)
    {
        if (healAmount <= 0)
        {
            throw new ArgumentException("Восстановление здоровья должно быть положительным.", nameof(healAmount));
        }

        if (healAmount >= _maxHealth - _health)
        {
            _health = _maxHealth;
        }
        else
        {
            _health += healAmount;
        }
    }

    public void AddExperience(int addAmount)
    {
        if (addAmount <= 0)
        {
            throw new ArgumentException("Количество опыта должно быть положительным.", nameof(addAmount));
        }

        if (addAmount > int.MaxValue - _experience)
        {
            throw new ArgumentOutOfRangeException(nameof(addAmount), "Количество опыта превышает допустимый предел.");
        }

        _experience += addAmount;
    }

    public void UpgradeLevelByOne()
    {
        UpgradeLevel();
    }

    public void UpgradeLevel(int upgradeAmount = 1)
    {
        if (upgradeAmount <= 0)
        {
            throw new ArgumentException("Количество уровней прокачки должно быть положительным.", nameof(upgradeAmount));
        }

        if (upgradeAmount > int.MaxValue - _level)
        {
            throw new ArgumentOutOfRangeException(nameof(upgradeAmount), "Уровень превышает допустимый предел.");
        }

        _level += upgradeAmount;
    }

    public void AddGold(int goldAmount)
    {
        if (goldAmount <= 0)
        {
            throw new ArgumentException("Количество полученного золота должно быть положительным.", nameof(goldAmount));
        }

        if (goldAmount > int.MaxValue - _gold)
        {
            throw new ArgumentOutOfRangeException(nameof(goldAmount), "Количество золота превышает допустимый предел.");
        }

        _gold += goldAmount;
    }

    public bool TrySpendGold(int spendAmount)
    {
        if (spendAmount <= 0)
        {
            throw new ArgumentException("Нельзя потратить отрицательное или нулевое число золота.", nameof(spendAmount));
        }

        if (spendAmount > _gold)
        {
            return false;
        }

        _gold -= spendAmount;
        return true;
    }

    public void AddItem(string item)
    {
        if (string.IsNullOrWhiteSpace(item))
        {
            throw new InvalidOperationException("Предмет должен быть непустой строкой.");
        }

        _inventory.Add(item.Trim());
    }

    public void RemoveItem(string item)
    {
        if (string.IsNullOrWhiteSpace(item))
        {
            throw new InvalidOperationException("Предмет должен быть непустой строкой.");
        }

        item = item.Trim();

        if (!_inventory.Contains(item))
        {
            throw new InvalidOperationException("Этого предмета в инвентаре нет!");
        }

        _inventory.Remove(item);
    }

    public override string ToString()
    {
        string inventory = "";

        foreach (string item in _inventory)
        {
            inventory += $"{item}, ";
        }

        return $"Персонаж: {_name} ({_characterClass})\n" +
               $"Уровень: {_level} (опыт: {_experience})\n" +
               $"Здоровье: {_health}/{_maxHealth}\n" +
               $"Золото: {_gold}\n" +
               $"Боевые показатели: сила — {_strength}; защита — {_defence}\n" +
               $"Инвентарь: {((_inventory.Count > 0) ? inventory[..^2] : "")}";
    }
}
