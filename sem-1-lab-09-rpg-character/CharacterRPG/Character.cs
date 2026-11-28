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

    private List<string> _inventory;
    public List<string> Inventory => _inventory.ToList();


    public Character(string name, string characterClass, int maxHealth, int level, int experience, int gold, int strength, int defence, List<string> inventory)
    {
        if (string.IsNullOrEmpty(name))
        {
            throw new ArgumentNullException("Имя не может быть пустым");
        }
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
        _inventory = inventory.ToList();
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
        if (_health == int.MaxValue)
        {
            return;
        }

        _health = Math.Clamp(_health + healAmount, 0, _maxHealth);
    }

    public void AddExperience(int addAmount)
    {
        if (addAmount <= 0)
        {
            throw new ArgumentException("Количество опыта должно быть положительным");
        }
        if (_experience == int.MaxValue)
        {
            return;
        }

        _experience += addAmount;
    }

    public void UpgradeLevelByOne()
    {
        if (_level == int.MaxValue)
        {
            return;
        }
        _level++;
    }

    public void UpgradeLevel(int upgradeAmount = 1)
    {
        if (upgradeAmount <= 0)
        {
            throw new ArgumentException("Количество уровней прокачки должно быть положительным");
        }
        if (_level == int.MaxValue)
        {
            return;
        }

        _level += upgradeAmount;
    }

    public void AddGold(int goldAmount)
    {
        if (goldAmount <= 0)
        {
            throw new ArgumentException("Количество полученного золота должно быть положительным");
        }

        if (_gold == int.MaxValue)
        {
            return;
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
        try
        {
            item = item.Trim();
            if (string.IsNullOrEmpty(item))
            {
                throw new InvalidOperationException("Предмет должен быть непустой строкой");
            }

            _inventory.Add(item);
        }
        catch (Exception e)
        {
            throw new InvalidOperationException(e.Message);
        }

    }
    public void RemoveItem(string item)
    {
        try
        {
            item = item.Trim();
            if (string.IsNullOrEmpty(item))
            {
                throw new InvalidOperationException("Предмет должен быть непустой строкой");
            }
            if (!_inventory.Contains(item))
            {
                throw new InvalidOperationException("Этого предмета в инвентаре нет!");
            }

            _inventory.Remove(item);
        }
        catch (Exception e)
        {
            throw new InvalidOperationException(e.Message);
        }
        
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
