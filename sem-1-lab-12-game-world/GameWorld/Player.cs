public class Player
{
    private const int InitialHealth = 30;
    private int _health = InitialHealth;

    public int Health => _health;
    public int MaxHealth => InitialHealth;

    public void GetDamage(int damage)
    {
        if (damage <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(damage), "Урон должен быть положительным.");
        }

        _health -= damage;

        if (_health < 0)
        {
            _health = 0;
        }
    }

    public void Heal(int amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "Лечение должно быть положительным.");
        }

        if (amount >= MaxHealth - _health)
        {
            _health = MaxHealth;
        }
        else
        {
            _health += amount;
        }
    }
}
