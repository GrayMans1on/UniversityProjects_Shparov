public class Monster : GameObject
{
    public Monster(int x, int y) : base(x, y)
    {
    }

    public override char MapSymbol => 'M';

    public override string Interact(Player player)
    {
        int previousHealth = player.Health;
        player.GetDamage(10);

        if (previousHealth - player.Health == 10)
        {
            return "Монстр нанёс 10 урона.";
        }

        return "Монстр атаковал.";
    }
}
