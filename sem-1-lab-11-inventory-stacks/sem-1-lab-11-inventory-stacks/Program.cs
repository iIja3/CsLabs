using System;
using System.Text;

namespace lab11;

public class ItemStack
{
    public string Item { get; }
    public int Count { get; }
    public ItemStack(string item, int count)
    {
        if (string.IsNullOrWhiteSpace(item))
            throw new ArgumentException("Название предмета не должно быть пустым.", nameof(item));
        if (count <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(count), "Количество должно быть больше 0.");
        }
        Item = item;
        Count = count;
    }

    public static ItemStack operator +(ItemStack one, ItemStack second)
    {
        if (one is null || second is null)
            throw new ArgumentNullException("Первый или второй элемент пустой");
        if (!string.Equals(one.Item, second.Item, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Нельзя объединить два разный типа.");
        checked
        {
            return new ItemStack(one.Item, one.Count + second.Count);
        }
    }

    public static ItemStack operator -(ItemStack stack, int scount)
    {
        if (stack is null)
            throw new ArgumentNullException(nameof(stack));
        if (scount <= 0)
            throw new ArgumentOutOfRangeException(nameof(scount), "Невозможно уменьшить отрицательное число");
        int remaining = stack.Count - scount;
        if (remaining <= 0)
            throw new InvalidOperationException("Недостаточно тредметов в стопке");
        return new ItemStack(stack.Item, remaining);
    }

    public ItemStack[] Split(int parts)
    {
        if (parts <= 1)
            throw new ArgumentOutOfRangeException(nameof(parts), "Количество частей должно быть больше 1");
        if (parts > Count)
            throw new InvalidOperationException($"Нельзя разделить стопку из {Count} шт. на {parts} частей.");

        int baseCount = Count / parts;
        int remainder = Count % parts;

        var result = new ItemStack[parts];
        for (int i = 0; i < parts;  i++)
        {
            int currentCount = baseCount + (i == 0 ? remainder : 0);
            result[i] = new ItemStack(Item, currentCount);
        }
        return result;
    }
    public bool Equals(ItemStack? other)
    {
        if (other is null)
            return false;
        if (ReferenceEquals(this, other)) 
            return true;
        return Count == other.Count && string.Equals(Item, other.Item, StringComparison.OrdinalIgnoreCase);
    }
    public override bool Equals(object? obj) => Equals(obj as ItemStack);

    public override int GetHashCode() =>
        HashCode.Combine(Item.ToLowerInvariant(), Count);

    public static bool operator ==(ItemStack? one, ItemStack? second)
    {
        if (ReferenceEquals(one, second))
            return true;
        if (one is null || second is null) 
            return false;
        return one.Equals(second);
    }
    public static bool operator !=(ItemStack? one, ItemStack? second) => !(one == second);
    public override string ToString() => $"{Item} | {Count}";
}
public class StackLoader
{
    public static List<ItemStack> LoadFromFile(string fileName)
    {
        string path = ResolvePath(fileName);
        if (!File.Exists(path))
            throw new FileNotFoundException($"Файл со стопками не найден: {fileName}", path);

        var stacks = new List<ItemStack>();
        string[] lines = File.ReadAllLines(path, Encoding.UTF8);

        for (int i = 0; i < lines.Length; i++)
        {
            string line = lines[i].Trim();
            if (string.IsNullOrEmpty(line))
                continue;

            string[] parts = line.Split('|');
            if (parts.Length != 2)
                throw new FormatException($"Ошибка в строке {i + 1}: ожидался формат 'item|count'.");

            string item = parts[0].Trim();
            if (!int.TryParse(parts[1].Trim(), out int count))
                throw new FormatException($"Ошибка в строке {i + 1}: некорректное количество '{parts[1]}'.");

            stacks.Add(new ItemStack(item, count));
        }

        return stacks;
    }

    private static string ResolvePath(string fileName)
    {
        if (Path.IsPathRooted(fileName))
            return fileName;

        string baseDirPath = Path.Combine(AppContext.BaseDirectory, fileName);
        return File.Exists(baseDirPath) ? baseDirPath : Path.GetFullPath(fileName);
    }
}
class Program
{
    public static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        List<ItemStack> stacks;
        try
        {
            stacks = StackLoader.LoadFromFile("stacks.txt");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Не удалось загрузить stacks.txt: {ex.Message}");
            stacks = new List<ItemStack>();
        }

        while (true)
        {
            PrintMenu();
            string? choice = Console.ReadLine()?.Trim();

            try
            {
                switch (choice)
                {
                    case "1":
                        CreateStack(stacks);
                        break;
                    case "2":
                        MergeStacks(stacks);
                        break;
                    case "3":
                        SplitStack(stacks);
                        break;
                    case "4":
                        CompareStacks(stacks);
                        break;
                    case "5":
                        ShowAllStacks(stacks);
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Неизвестная команда. Выберите пункт от 0 до 5.");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }

            Console.WriteLine();
        }
    }

    private static void PrintMenu()
    {
        Console.WriteLine("1 - Создать стопку");
        Console.WriteLine("2 - Объединить стопки");
        Console.WriteLine("3 - Разделить стопку");
        Console.WriteLine("4 - Сравнить стопки");
        Console.WriteLine("5 - Показать все стопки");
        Console.WriteLine("0 - Выход");
        Console.Write("Выберите действие: ");
    }

    private static void ShowAllStacks(List<ItemStack> stacks)
    {
        if (stacks.Count == 0)
        {
            Console.WriteLine("Инвентарь пуст");
            return;
        }
        for (int i = 0; i < stacks.Count; i++)
            Console.WriteLine($"{i + 1}. {stacks[i]}");
    }
    private static void CreateStack(List<ItemStack> stacks)
    {
        Console.Write("Введите название предмета: ");
        string item = Console.ReadLine() ?? string.Empty;

        int count = ReadInt("Введите количество: ");
        var stack = new ItemStack(item, count);
        stacks.Add(stack);
        Console.WriteLine($"Создана стопка: {stack}");
    }
    private static int ReadInt(string prompt)
    {
        Console.Write(prompt);
        string? input = Console.ReadLine();
        if (!int.TryParse(input, out int value))
            throw new FormatException("Ожидалось целое число.");
        return value;
    }
    private static void MergeStacks(List<ItemStack> stacks)
    {
        ShowAllStacks(stacks);
        if (stacks.Count < 2)
        {
            Console.WriteLine("Нужно минимум две стопки для объединения.");
            return;
        }

        int firstIdx = ReadInt("Номер первой стопки: ") - 1;
        int secondIdx = ReadInt("Номер второй стопки: ") - 1;
        ValidateIndex(firstIdx, stacks.Count);
        ValidateIndex(secondIdx, stacks.Count);

        if (firstIdx == secondIdx)
            throw new InvalidOperationException("Выберите две разные стопки из списка.");

        ItemStack merged = stacks[firstIdx] + stacks[secondIdx];

        int maxIdx = Math.Max(firstIdx, secondIdx);
        int minIdx = Math.Min(firstIdx, secondIdx);
        stacks.RemoveAt(maxIdx);
        stacks.RemoveAt(minIdx);
        stacks.Add(merged);

        Console.WriteLine($"Результат объединения: {merged}");
    }
    private static void ValidateIndex(int index, int count)
    {
        if (index < 0 || index >= count)
            throw new ArgumentOutOfRangeException(nameof(index), "Неверный номер стопки.");
    }
    private static void SplitStack(List<ItemStack> stacks)
    {
        ShowAllStacks(stacks);
        if (stacks.Count == 0)
        {
            Console.WriteLine("Нет стопок для разделения.");
            return;
        }

        int idx = ReadInt("Номер стопки для разделения: ") - 1;
        ValidateIndex(idx, stacks.Count);

        int parts = ReadInt("На сколько частей разделить: ");
        ItemStack[] splitResult = stacks[idx].Split(parts);
        stacks.RemoveAt(idx);
        stacks.AddRange(splitResult);

        Console.WriteLine("Результат разделения:");
        foreach (var part in splitResult)
        {
            Console.WriteLine(part);
        }
    }
    private static void CompareStacks(List<ItemStack> stacks)
    {
        ShowAllStacks(stacks);
        if (stacks.Count < 2)
                {
                    Console.WriteLine("Нужно минимум две стопки для сравнения.");
                    return;
                }
        int firstIdx = ReadInt("Номер первой стопки: ") - 1;
        int secondIdx = ReadInt("Номер второй стопки: ") - 1;
        ValidateIndex(firstIdx, stacks.Count);
        ValidateIndex(secondIdx, stacks.Count);

        var a = stacks[firstIdx];
        var b = stacks[secondIdx];

        Console.WriteLine($"({a} == {b}) -> ({a == b})");
        Console.WriteLine($"({a} != {b}) -> ({a != b})");
    }
}
