public abstract class GameObject
{
    public int X { get; }
    public int Y { get; }
    public abstract char MapSymbol { get; }

    public GameObject(int x, int y)
    {
        X = x;
        Y = y;
    }

    public abstract string Interact(Player player);
}
