public class Chest : GameObject
{
    private bool _isOpened = false;

    public Chest(int x, int y) : base(x, y)
    {
    }

    public override char MapSymbol => _isOpened ? 'c' : 'C';

    public override string Interact(Player player)
    {
        if (_isOpened)
        {
            return "Сундук уже открыт.";
        }

        _isOpened = true;
        return "Сундук открыт.";
    }
}
