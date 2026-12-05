namespace MapEditor;

public class Map
{
    private Player _player;

    public Player Player => _player;

    private List<Cell> _cells;

    public List<Cell> Cells => _cells;

    private int _width;
    private int _height;

    public int Width => _width;
    public int Height => _height;

    public bool SetSize(int newWidth, int newHeight)
    {
        List<Cell> removedCells;
        return SetSize(newWidth, newHeight, out removedCells);
    }

    public bool SetSize(int newWidth, int newHeight, out List<Cell> removedCells)
    {
        if (newWidth <= 0 || newHeight <= 0)
        {
            throw new ArgumentOutOfRangeException("Размеры карты должны быть положительными.");
        }

        if (_player.Pos.X < 1 || _player.Pos.X > newWidth || _player.Pos.Y < 1 || _player.Pos.Y > newHeight)
        {
            throw new InvalidOperationException("Игрок окажется за пределами новой карты.");
        }

        removedCells = new List<Cell>();

        foreach (Cell cell in _cells)
        {
            if (cell.Pos.X > newWidth || cell.Pos.Y > newHeight)
            {
                removedCells.Add(cell);
            }
        }

        _width = newWidth;
        _height = newHeight;

        foreach (Cell cell in removedCells)
        {
            _cells.Remove(cell);
        }

        return removedCells.Count > 0;
    }

    public Map(int width, int height, Cell[] cells, Player player)
    {
        if (width <= 0 || height <= 0)
        {
            throw new ArgumentOutOfRangeException("Размеры карты должны быть положительными.");
        }

        if (cells == null)
        {
            throw new ArgumentNullException(nameof(cells));
        }

        _width = width;
        _height = height;
        _player = player;
        _cells = new List<Cell>();

        if (!IsPositionValid(_player.Pos))
        {
            throw new ArgumentOutOfRangeException(nameof(player), "Игрок должен находиться внутри карты.");
        }

        foreach (Cell cell in cells)
        {
            if (!IsPositionValid(cell.Pos))
            {
                throw new ArgumentOutOfRangeException(nameof(cells), "Клетка находится за пределами карты.");
            }

            if (FindCellIndex(cell.Pos) != -1)
            {
                throw new ArgumentException("В одной позиции не может находиться несколько клеток.", nameof(cells));
            }

            _cells.Add(cell);
        }
    }

    public bool AddCell(Cell cell)
    {
        if (!IsPositionValid(cell.Pos) || FindCellIndex(cell.Pos) != -1)
        {
            return false;
        }

        _cells.Add(cell);
        return true;
    }

    public void RemoveCell(Cell cell)
    {
        if (_cells.Contains(cell))
        {
            _cells.Remove(cell);
        }
    }

    public int FindCellIndex(Position position)
    {
        return _cells.FindIndex(cell => cell.Pos.X == position.X && cell.Pos.Y == position.Y);
    }

    public bool TryMovePlayer(Direction dir)
    {
        Position newPos = _player.Pos + dir.ToPosition();

        if (!IsPositionValid(newPos))
        {
            return false;
        }

        int index = FindCellIndex(newPos);

        if (index == -1 || !_player.BlockedCellTypes.Contains(_cells[index].Type))
        {
            _player.SetPosition(newPos);
            return true;
        }

        return false;
    }

    public override string ToString()
    {
        string result = "";

        for (int y = 1; y <= _height; y++)
        {
            for (int x = 1; x <= _width; x++)
            {
                if (_player.Pos == new Position(x, y))
                {
                    result += "P";
                    continue;
                }

                int index = FindCellIndex(new Position(x, y));

                if (index == -1)
                {
                    result += ".";
                    continue;
                }

                Cell cell = _cells[index];
                result += cell.Type.ToSymbol();
            }

            result += "\n";
        }

        return result;
    }

    public void ChangeCell(Cell newCell)
    {
        if (!IsPositionValid(newCell.Pos))
        {
            throw new ArgumentOutOfRangeException(nameof(newCell), "Клетка находится за пределами карты.");
        }

        int index = FindCellIndex(newCell.Pos);

        if (index == -1)
        {
            _cells.Add(newCell);
        }
        else
        {
            _cells[index] = newCell;
        }
    }

    private bool IsPositionValid(Position position)
    {
        return position.X >= 1 && position.X <= _width && position.Y >= 1 && position.Y <= _height;
    }
}
