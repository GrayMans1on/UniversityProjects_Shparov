public class Campfire : GameObject
{
    public Campfire(int x, int y) : base(x, y)
    {
    }

    public override char MapSymbol => 'F';

    public override string Interact(Player player)
    {
        int previousHealth = player.Health;

        if (previousHealth == player.MaxHealth)
        {
            return "У игрока уже полное здоровье.";
        }

        player.Heal(5);
        return $"Костёр восстановил {player.Health - previousHealth} здоровья.";
    }
}
