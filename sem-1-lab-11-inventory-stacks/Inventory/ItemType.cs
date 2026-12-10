namespace Inventory;

public enum ItemType
{
    Stone,
    Torch,
    Wood,
    IronIngot
}

internal static class ItemTypeInfo
{
    public static string GetDisplayName(ItemType itemType)
    {
        switch (itemType)
        {
            case ItemType.Stone:
                return "Камень";
            case ItemType.Torch:
                return "Факел";
            case ItemType.Wood:
                return "Дерево";
            case ItemType.IronIngot:
                return "Железный слиток";
            default:
                throw new ArgumentOutOfRangeException(nameof(itemType), "Неизвестный тип предмета.");
        }
    }

    public static ItemType Parse(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Название предмета не может быть пустым.", nameof(name));
        }

        switch (name.Trim())
        {
            case "Камень":
                return ItemType.Stone;
            case "Факел":
                return ItemType.Torch;
            case "Дерево":
                return ItemType.Wood;
            case "Железный слиток":
                return ItemType.IronIngot;
            default:
                throw new InvalidDataException($"Неизвестный тип предмета: {name}");
        }
    }

    public static int GetMaxStackSize(ItemType itemType)
    {
        switch (itemType)
        {
            case ItemType.Stone:
            case ItemType.Wood:
            case ItemType.IronIngot:
                return 999;
            case ItemType.Torch:
                return 99;
            default:
                throw new ArgumentOutOfRangeException(nameof(itemType), "Неизвестный тип предмета.");
        }
    }
}
