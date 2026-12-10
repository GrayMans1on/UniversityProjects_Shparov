namespace Inventory;

public readonly struct ItemStack
{
    public ItemType ItemType { get; }
    public int Count { get; }

    public ItemStack(ItemType itemType, int count)
    {
        if (!Enum.IsDefined(typeof(ItemType), itemType))
        {
            throw new ArgumentOutOfRangeException(nameof(itemType), "Неизвестный тип предмета.");
        }

        if (count <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(count), "Количество предметов должно быть больше нуля.");
        }

        ItemType = itemType;
        Count = count;
    }

    public static ItemStack operator +(ItemStack left, ItemStack right)
    {
        if (left.ItemType != right.ItemType)
        {
            throw new InvalidOperationException("Нельзя объединить стопки разных предметов.");
        }

        if (right.Count > int.MaxValue - left.Count)
        {
            throw new OverflowException("Количество предметов превышает допустимое значение.");
        }

        return new ItemStack(left.ItemType, left.Count + right.Count);
    }

    public static ItemStack operator -(ItemStack stack, int count)
    {
        if (count <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(count), "Количество для вычитания должно быть больше нуля.");
        }

        if (count >= stack.Count)
        {
            throw new InvalidOperationException("В стопке должно остаться хотя бы один предмет.");
        }

        return new ItemStack(stack.ItemType, stack.Count - count);
    }

    public static ItemStack operator -(ItemStack left, ItemStack right)
    {
        if (left.ItemType != right.ItemType)
        {
            throw new InvalidOperationException("Нельзя вычесть предметы разных типов.");
        }

        return left - right.Count;
    }

    public static bool operator ==(ItemStack left, ItemStack right)
    {
        return left.ItemType == right.ItemType && left.Count == right.Count;
    }

    public static bool operator !=(ItemStack left, ItemStack right)
    {
        return !(left == right);
    }

    public List<ItemStack> Split(int parts)
    {
        if (parts <= 0 || parts > Count)
        {
            throw new ArgumentOutOfRangeException(nameof(parts), "Количество частей должно быть от 1 до размера стопки.");
        }

        List<ItemStack> result = new List<ItemStack>();
        int baseCount = Count / parts;
        int remainder = Count % parts;

        for (int i = 0; i < parts; i++)
        {
            int currentCount = baseCount;

            if (i < remainder)
            {
                currentCount++;
            }

            result.Add(new ItemStack(ItemType, currentCount));
        }

        return result;
    }

    public List<ItemStack> SplitWithOverflow()
    {
        List<ItemStack> result = new List<ItemStack>();
        int maxStackSize = ItemTypeInfo.GetMaxStackSize(ItemType);
        int remainingCount = Count;

        while (remainingCount > 0)
        {
            int currentCount = Math.Min(remainingCount, maxStackSize);
            result.Add(new ItemStack(ItemType, currentCount));
            remainingCount -= currentCount;
        }

        return result;
    }

    public override string ToString()
    {
        return $"{ItemTypeInfo.GetDisplayName(ItemType)} x{Count}";
    }
}
