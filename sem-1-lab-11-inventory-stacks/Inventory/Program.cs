namespace Inventory;

internal class Program
{
    private static void Main()
    {
        try
        {
            string path = Path.Combine(AppContext.BaseDirectory, "stacks.txt");
            List<ItemStack> stacks = LoadStacks(path);

            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("1 - Создать стопку");
                Console.WriteLine("2 - Объединить стопки");
                Console.WriteLine("3 - Разделить стопку");
                Console.WriteLine("4 - Сравнить стопки");
                Console.WriteLine("5 - Показать все стопки");
                Console.WriteLine("6 - Уменьшить количество предметов");
                Console.WriteLine("0 - Выход");
                Console.Write("> ");

                string command = Console.ReadLine() ?? "";

                if (command == "0")
                {
                    return;
                }

                try
                {
                    switch (command)
                    {
                        case "1":
                            CreateStack(stacks);
                            break;
                        case "2":
                            CombineStacks(stacks);
                            break;
                        case "3":
                            SplitStack(stacks);
                            break;
                        case "4":
                            CompareStacks(stacks);
                            break;
                        case "5":
                            ShowStacks(stacks);
                            break;
                        case "6":
                            SubtractFromStack(stacks);
                            break;
                        default:
                            Console.WriteLine("Неизвестная команда.");
                            break;
                    }
                }
                catch (Exception exception)
                {
                    Console.WriteLine($"Ошибка: {exception.Message}");
                }
            }
        }
        catch (Exception exception)
        {
            Console.WriteLine($"Не удалось загрузить инвентарь: {exception.Message}");
        }
    }

    private static List<ItemStack> LoadStacks(string path)
    {
        string[] lines = File.ReadAllLines(path);
        List<ItemStack> stacks = new List<ItemStack>();

        for (int i = 0; i < lines.Length; i++)
        {
            if (string.IsNullOrWhiteSpace(lines[i]))
            {
                continue;
            }

            string[] fields = lines[i].Split('|');

            if (fields.Length != 2)
            {
                throw new InvalidDataException($"Строка {i + 1}: требуется два поля.");
            }

            ItemType itemType = ItemTypeInfo.Parse(fields[0]);

            if (!int.TryParse(fields[1], out int count))
            {
                throw new InvalidDataException($"Строка {i + 1}: некорректное количество предметов.");
            }

            try
            {
                stacks.AddRange(new ItemStack(itemType, count).SplitWithOverflow());
            }
            catch (ArgumentOutOfRangeException exception)
            {
                throw new InvalidDataException($"Строка {i + 1}: {exception.Message}");
            }
        }

        return stacks;
    }

    private static void CreateStack(List<ItemStack> stacks)
    {
        ItemType itemType = ReadItemType();
        int count = ReadNumber("Количество предметов: ");
        List<ItemStack> newStacks = new ItemStack(itemType, count).SplitWithOverflow();
        stacks.AddRange(newStacks);
        Console.WriteLine("Стопка добавлена.");
    }

    private static ItemType ReadItemType()
    {
        while (true)
        {
            Console.WriteLine("1 - Камень");
            Console.WriteLine("2 - Факел");
            Console.WriteLine("3 - Дерево");
            Console.WriteLine("4 - Железный слиток");
            int choice = ReadNumber("Тип предмета: ");

            switch (choice)
            {
                case 1:
                    return ItemType.Stone;
                case 2:
                    return ItemType.Torch;
                case 3:
                    return ItemType.Wood;
                case 4:
                    return ItemType.IronIngot;
                default:
                    Console.WriteLine("Выберите тип из списка.");
                    break;
            }
        }
    }

    private static void CombineStacks(List<ItemStack> stacks)
    {
        if (stacks.Count < 2)
        {
            throw new InvalidOperationException("Для объединения нужны хотя бы две стопки.");
        }

        int firstIndex = ReadStackIndex(stacks, "Номер первой стопки: ");
        int secondIndex = ReadStackIndex(stacks, "Номер второй стопки: ");

        if (firstIndex == secondIndex)
        {
            throw new InvalidOperationException("Нужно выбрать две разные стопки.");
        }

        ItemStack combinedStack = stacks[firstIndex] + stacks[secondIndex];
        List<ItemStack> combinedStacks = combinedStack.SplitWithOverflow();
        int insertIndex = Math.Min(firstIndex, secondIndex);
        int removeIndex = Math.Max(firstIndex, secondIndex);

        stacks.RemoveAt(removeIndex);
        stacks.RemoveAt(insertIndex);
        stacks.InsertRange(insertIndex, combinedStacks);

        Console.WriteLine("Стопки объединены.");
    }

    private static void SplitStack(List<ItemStack> stacks)
    {
        int index = ReadStackIndex(stacks, "Номер стопки: ");
        int parts = ReadNumber("На сколько частей разделить: ");
        List<ItemStack> dividedStacks = stacks[index].Split(parts);

        stacks.RemoveAt(index);
        stacks.InsertRange(index, dividedStacks);

        Console.WriteLine("Стопка разделена.");
    }

    private static void CompareStacks(List<ItemStack> stacks)
    {
        if (stacks.Count == 0)
        {
            throw new InvalidOperationException("Инвентарь пуст.");
        }

        int firstIndex = ReadStackIndex(stacks, "Номер первой стопки: ");
        int secondIndex = ReadStackIndex(stacks, "Номер второй стопки: ");

        if (stacks[firstIndex] == stacks[secondIndex])
        {
            Console.WriteLine("Стопки одинаковые.");
        }
        else
        {
            Console.WriteLine("Стопки отличаются.");
        }
    }

    private static void SubtractFromStack(List<ItemStack> stacks)
    {
        int index = ReadStackIndex(stacks, "Номер стопки: ");
        int count = ReadNumber("Сколько предметов убрать: ");

        if (count == stacks[index].Count)
        {
            stacks.RemoveAt(index);
        }
        else
        {
            stacks[index] = stacks[index] - count;
        }

        Console.WriteLine("Количество предметов изменено.");
    }

    private static int ReadStackIndex(List<ItemStack> stacks, string message)
    {
        if (stacks.Count == 0)
        {
            throw new InvalidOperationException("Инвентарь пуст.");
        }

        while (true)
        {
            int index = ReadNumber(message) - 1;

            if (index >= 0 && index < stacks.Count)
            {
                return index;
            }

            Console.WriteLine("Стопки с таким номером нет.");
        }
    }

    private static int ReadNumber(string message)
    {
        while (true)
        {
            Console.Write(message);

            if (int.TryParse(Console.ReadLine(), out int number))
            {
                return number;
            }

            Console.WriteLine("Введите целое число.");
        }
    }

    private static void ShowStacks(List<ItemStack> stacks)
    {
        if (stacks.Count == 0)
        {
            Console.WriteLine("Инвентарь пуст.");
            return;
        }

        for (int i = 0; i < stacks.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {stacks[i]}");
        }
    }
}
