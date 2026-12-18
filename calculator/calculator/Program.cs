using System;
using System.Numerics;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

const string Digits = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz";
const int MinBase = 2;
const int MaxBase = 50;

PrintAlphabetHint(compact: true);

while (true)
{
    Console.WriteLine();
    Console.WriteLine($"=== Калькулятор систем счисления ({MinBase}..{MaxBase}) ===");
    Console.WriteLine("1. Перевести число из одной системы в другую");
    Console.WriteLine("2. Сложить два числа");
    Console.WriteLine("3. Умножить два числа");
    Console.WriteLine("4. Подсказка по алфавиту цифр");
    Console.WriteLine("0. Выход");
    Console.Write("Выберите пункт: ");

    string? choice = Console.ReadLine()?.Trim();
    if (choice == "0") break;

    try
    {
        switch (choice)
        {
            case "1":
                ConvertMenu();
                break;
            case "2":
                MathMenu("+");
                break;
            case "3":
                MathMenu("*");
                break;
            case "4":
                PrintAlphabetHint(compact: false);
                break;
            default:
                Console.WriteLine("Неверный выбор.");
                break;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Ошибка: {ex.Message}");
    }
}

static void PrintAlphabetHint(bool compact)
{
    Console.WriteLine("Подсказка по алфавиту цифр:");
    Console.WriteLine("  0–9 : значения 0..9");
    Console.WriteLine("  A–Z : значения 10..35 (в системах <= 36 регистр не важен)");
    Console.WriteLine("  a–n : значения 36..49 (нужны только для оснований 37..50, регистр важен)");

    if (!compact)
    {
        Console.WriteLine("Примеры максимальной цифры: осн. 2 -> 1; осн. 4 -> 3; осн. 16 -> F; осн. 36 -> Z; осн. 50 -> n.");
    }
}

static void ConvertMenu()
{
    Console.WriteLine("Подсказка: в осн. 2 допустимы только 0 и 1 (например, 1100 -> осн. 4 = 30).");
    string numStr = ReadString("Введите число: ");
    int fromBase = ReadBase($"Из какой системы счисления ({MinBase}..{MaxBase}): ");
    int toBase = ReadBase($"В какую систему счисления ({MinBase}..{MaxBase}): ");

    BigInteger decimalValue = ParseFromBase(numStr, fromBase);
    string result = FormatToBase(decimalValue, toBase);

    Console.WriteLine($"Результат: {numStr} (осн. {fromBase}) = {result} (осн. {toBase})");
    Console.WriteLine($"В десятичной (10): {decimalValue}");
}

static void MathMenu(string op)
{
    string num1Str = ReadString("Первое число: ");
    int base1 = ReadBase($"Система первого числа ({MinBase}..{MaxBase}): ");

    string num2Str = ReadString("Второе число: ");
    int base2 = ReadBase($"Система второго числа ({MinBase}..{MaxBase}): ");

    int resultBase = ReadBase($"В какой системе вывести результат ({MinBase}..{MaxBase}): ");

    BigInteger v1 = ParseFromBase(num1Str, base1);
    BigInteger v2 = ParseFromBase(num2Str, base2);

    BigInteger res = op == "+" ? v1 + v2 : v1 * v2;
    string resFormatted = FormatToBase(res, resultBase);

    Console.WriteLine($"Результат: {num1Str}({base1}) {op} {num2Str}({base2}) = {resFormatted}({resultBase})");
    Console.WriteLine($"В десятичной (10): {res}");
}

static string ReadString(string prompt)
{
    Console.Write(prompt);
    string? s = Console.ReadLine()?.Trim();
    if (string.IsNullOrWhiteSpace(s))
        throw new ArgumentException("Пустой ввод.");
    return s;
}

static int ReadBase(string prompt)
{
    Console.Write(prompt);
    if (!int.TryParse(Console.ReadLine(), out int b) || b < MinBase || b > MaxBase)
        throw new ArgumentOutOfRangeException(nameof(b), $"Основание должно быть от {MinBase} до {MaxBase}.");
    return b;
}

static BigInteger ParseFromBase(string value, int fromBase)
{
    bool isNegative = value.StartsWith('-');
    string s = isNegative ? value[1..] : value;

    if (s.Length == 0)
        throw new ArgumentException("Некорректное число.");

    BigInteger result = 0;
    foreach (char c in s)
    {
        int digit = Digits.IndexOf(c);
        if (digit == -1 || digit >= fromBase)
            throw new ArgumentException($"Символ '{c}' недопустим для системы с основанием {fromBase}.");

        result = result * fromBase + digit;
    }

    return isNegative ? -result : result;
}

static string FormatToBase(BigInteger value, int toBase)
{
    if (value == 0) return "0";

    bool isNegative = value < 0;
    BigInteger n = BigInteger.Abs(value);
    var sb = new StringBuilder();

    while (n > 0)
    {
        int remainder = (int)(n % toBase);
        sb.Insert(0, Digits[remainder]);
        n /= toBase;
    }

    if (isNegative) sb.Insert(0, '-');
    return sb.ToString();
}