using System.Collections.ObjectModel;

namespace CharacterRPG;

public class Character
{
    private readonly string _name;
    public string Name => _name;

    private string _characterClass;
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

    private string[] _inventory;
    public string[] Inventory => _inventory;


    public Character(string name, string characterClass, int maxHealth, int level, int experience, int gold, int strength, int defence, string[] inventory)
    {
        if (string.IsNullOrEmpty(characterClass))
        {
            throw new ArgumentNullException("Класс не может быть пустым");
        }
        if (maxHealth <= 0)
        {
            throw new ArgumentOutOfRangeException("Максимальное здоровье должно быть больше нуля");
        }
        if (gold < 0)
        {
            throw new ArgumentOutOfRangeException("Золото не может быть меньше нуля");
        }
        if (level < 0)
        {
            throw new ArgumentOutOfRangeException("Уровень не может быть меньше нуля");
        }
        if (experience < 0)
        {
            throw new ArgumentOutOfRangeException("Опыт не может быть меньше нуля");
        }
        if (strength <= 0)
        {
            throw new ArgumentOutOfRangeException("Сила должна быть больше нуля");
        }
        if (defence <= 0)
        {
            throw new ArgumentOutOfRangeException("Защита должна быть больше нуля");
        }
        foreach (string item in inventory)
        {
            if (string.IsNullOrEmpty(item))
            {
                throw new ArgumentNullException("Каждый предмет должен быть непустой строкой");
            }
        }

        _name = name;
        _characterClass = characterClass;
        _level = level;
        _experience = experience;
        _health = maxHealth;
        _maxHealth = maxHealth;
        _gold = gold;
        _strength = strength;
        _defence = defence;
        _inventory = inventory;
    }

    public void GetDamage(int damage)
    {
        if (damage <= 0)
        {
            throw new ArgumentException("Урон должен быть положительным");
        }

        _health = _health - damage;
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
            throw new ArgumentException("Восстановление здоровье должно быть положительным");
        }

        _health = Math.Clamp(_health + healAmount, 0, _maxHealth);
    }

    public void AddExperience(int addAmount)
    {
        if (addAmount <= 0)
        {
            throw new ArgumentException("Количество опыта должно быть положительным");
        }

        _experience += addAmount;
    }

    public void UpgradeLevelByOne()
    {
        _level++;
    }

    public void UpgradeLevel(int upgradeAmount = 1)
    {
        if (upgradeAmount <= 0)
        {
            throw new ArgumentException("Количество уровней прокачки должно быть положительным");
        }

        _level += upgradeAmount;
    }

    public void AddGold(int goldAmount)
    {
        if (goldAmount <= 0)
        {
            throw new ArgumentException("Количество полученного золота должно быть положительным");
        }

        _gold += goldAmount;
    }

    public bool TrySpendGold(int spendAmount)
    {
        if (spendAmount <= 0)
        {
            throw new ArgumentException("Нельзя потратить отрицательное или нулевое число золота");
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
        if (string.IsNullOrEmpty(item))
        {
            throw new ArgumentNullException("Предмет должен быть непустой строкой");    
        }

        List<string> cachedInventory = _inventory.ToList();
        cachedInventory.Add(item);
        _inventory = cachedInventory.ToArray();

    }
    public void RemoveItem(string item)
    {
        if (string.IsNullOrEmpty(item))
        {
            throw new ArgumentNullException("Предмет должен быть непустой строкой");
        }
        if (!_inventory.Contains(item))
        {
            throw new InvalidOperationException("Этого предмета в инвентаре нет!");
        }

        List<string> cachedInventory = _inventory.ToList();
        cachedInventory.Remove(item);
        _inventory = cachedInventory.ToArray();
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
               $"Инвентарь: {inventory[..^2]}";
    }
}
