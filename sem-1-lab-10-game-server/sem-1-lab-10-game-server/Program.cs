using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;

namespace lab10;

public class Character
{
    public string Login { get; }
    public int Level { get; private set; }
    public int Health { get; private set; }
    public bool IsOnline { get; set; }

    public Character(string login, int level, int health, bool isOnline)
    {
        if (string.IsNullOrWhiteSpace(login))
            throw new ArgumentException("Логин не может быть пустым.", nameof(login));

        ValidateLevel(level);
        ValidateHealth(health);

        Login = login;
        Level = level;
        Health = health;
        IsOnline = isOnline;
    }

    internal void SetLevel(int level)
    {
        ValidateLevel(level);
        Level = level;
    }

    internal void SetHealth(int health)
    {
        ValidateHealth(health);
        Health = health;
    }

    private static void ValidateLevel(int level)
    {
        if (level < 1)
            throw new ArgumentOutOfRangeException(nameof(level), "Уровень не может быть меньше 1.");
    }

    private static void ValidateHealth(int health)
    {
        if (health < 0)
            throw new ArgumentOutOfRangeException(nameof(health), "Здоровье не может быть отрицательным.");
    }

    public override string ToString() =>
        $"{Login,-12} | lvl={Level,3} | hp={Health,4} | online={IsOnline}";
}

public class GameServer
{
    private readonly List<Character> _playersList = new();
    private readonly Dictionary<string, Character> _playersByLogin = new(StringComparer.OrdinalIgnoreCase);

    public IReadOnlyList<Character> AllPlayers => _playersList.AsReadOnly();

    public Character Connect(string login, int level, int health, bool isOnline = true)
    {
        if (_playersByLogin.ContainsKey(login))
            throw new InvalidOperationException($"Игрок '{login}' уже есть на сервере");

        var player = new Character(login, level, health, isOnline);
        _playersList.Add(player);
        _playersByLogin.Add(player.Login, player);
        return player;
    }

    public bool Disconnect(string login)
    {
        if (!_playersByLogin.TryGetValue(login, out var player))
            return false;

        player.IsOnline = false;
        return true;
    }

    public void PrintAll()
    {
        if (_playersList.Count == 0)
        {
            Console.WriteLine("Список игроков пуст.");
            return;
        }

        foreach (var player in _playersList)
            Console.WriteLine(player);
    }

    public Character? FindByLogin(string login) =>
        _playersByLogin.TryGetValue(login, out var player) ? player : null;

    public Character? FindByLoginInList(string login)
    {
        foreach (var player in _playersList)
        {
            if (String.Equals(player.Login, login, StringComparison.OrdinalIgnoreCase))
                return player;
        }

        return null;
    }

    public bool UpdateStats(string login, int? newLevel = null, int? newHealth = null)
    {
        if (!_playersByLogin.TryGetValue(login, out var player))
            return false;

        if (newLevel.HasValue)
            player.SetLevel(newLevel.Value);

        if (newHealth.HasValue)
            player.SetHealth(newHealth.Value);

        return true;
    }

    public void ShowInfo(string login)
    {
        var player = FindByLogin(login);
        Console.WriteLine(player is null ? $"Игрок '{login}' не найден." : player.ToString());
    }

    public static GameServer Load(string path)
    {
        if (!File.Exists(path))
            throw new FileNotFoundException("Файл с игроками не найден.", path);

        var server = new GameServer();
        foreach (var raw in File.ReadAllLines(path))
        {
            var line = raw.Trim();
            if (line.Length == 0 || line.StartsWith("#"))
                continue;

            var parts = line.Split('|');
            if (parts.Length != 4)
                throw new FormatException($"Ожидалось 4 поля, получено {parts.Length}: '{line}'");

            var login = parts[0].Trim();
            var level = int.Parse(parts[1].Trim(), CultureInfo.InvariantCulture);
            var health = int.Parse(parts[2].Trim(), CultureInfo.InvariantCulture);
            var online = bool.Parse(parts[3].Trim());

            server.Connect(login, level, health, online);
        }

        return server;
    }
}

public class Program
{
    private static GameServer _server = null!;

    public static void Main()
    {
        try
        {
            _server = GameServer.Load("players.csv");
            Console.WriteLine("Сервер запущен.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Не удалось загрузить: {ex.Message}");
            return;
        }

        while (true)
        {
            PrintMenu();
            var choice = Console.ReadLine()?.Trim();

            Console.WriteLine();
            try
            {
                switch (choice)
                {
                    case "1": ConnectPlayer(); break;
                    case "2": DisconnectPlayer(); break;
                    case "3": _server.PrintAll(); break;
                    case "4": SearchPlayer(); break;
                    case "5": UpdatePlayer(); break;
                    case "6": ShowPlayerInfo(); break;
                    case "7": RunSearchBenchmarkOnLoaded(); break;
                    case "8": RunStressBenchmark(); break;
                    case "9": TestListSearch(); break;
                    case "10": TestDictionarySearch(); break;
                    case "11": TestComparison(); break;
                    case "0": Console.WriteLine("Выход."); return;
                    default: Console.WriteLine("Нет такого пункта."); break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }

            Console.WriteLine("Нажмите Enter, чтобы вернуться в меню...");
            Console.ReadLine();
        }
    }

    private static void PrintMenu()
    {
        Console.Clear();
        Console.WriteLine("===== СЕРВЕР ИГРЫ =====");
        Console.WriteLine("1.  Подключить нового игрока");
        Console.WriteLine("2.  Отключить игрока");
        Console.WriteLine("3.  Вывести список всех игроков");
        Console.WriteLine("4.  Найти игрока по логину");
        Console.WriteLine("5.  Изменить характеристики игрока");
        Console.WriteLine("6.  Показать информацию об игроке");
        Console.WriteLine("--- исследования производительности ---");
        Console.WriteLine("7.  Замер поиска на загруженных игроках (List vs Dictionary)");
        Console.WriteLine("8.  Стресс-тест на 100 000 игроков (List vs Dictionary)");
        Console.WriteLine("9.  Тест: поиск по списку (подробный отчёт)");
        Console.WriteLine("10. Тест: поиск по словарю (подробный отчёт)");
        Console.WriteLine("11. Тест: сравнение List и Dictionary в одной таблице");
        Console.WriteLine("0.  Выход");
        Console.Write("Выбор: ");
    }

    private static void ConnectPlayer()
    {
        Console.Write("Логин: ");
        var login = Console.ReadLine()!.Trim();

        Console.Write("Уровень: ");
        var level = int.Parse(Console.ReadLine()!);

        Console.Write("Здоровье: ");
        var health = int.Parse(Console.ReadLine()!);

        var player = _server.Connect(login, level, health, isOnline: true);
        Console.WriteLine($"Игрок подключён: {player}");
    }

    private static void DisconnectPlayer()
    {
        Console.Write("Логин: ");
        var login = Console.ReadLine()!.Trim();

        Console.WriteLine(_server.Disconnect(login)
            ? $"Игрок '{login}' переведён в offline."
            : $"Игрок '{login}' не найден.");
    }

    private static void SearchPlayer()
    {
        Console.Write("Логин: ");
        var login = Console.ReadLine()!.Trim();

        var player = _server.FindByLogin(login);
        Console.WriteLine(player is null ? "Не найден." : player.ToString());
    }

    private static void UpdatePlayer()
    {
        Console.Write("Логин: ");
        var login = Console.ReadLine()!.Trim();

        if (_server.FindByLogin(login) is null)
        {
            Console.WriteLine($"Игрок '{login}' не найден.");
            return;
        }

        Console.Write("Новый уровень (Enter — не менять): ");
        var levelInput = Console.ReadLine()?.Trim();
        int? newLevel = string.IsNullOrEmpty(levelInput) ? null : int.Parse(levelInput);

        Console.Write("Новое здоровье (Enter — не менять): ");
        var healthInput = Console.ReadLine()?.Trim();
        int? newHealth = string.IsNullOrEmpty(healthInput) ? null : int.Parse(healthInput);

        Console.WriteLine(_server.UpdateStats(login, newLevel, newHealth)
            ? "Характеристики обновлены."
            : "Не удалось обновить.");
    }

    private static void ShowPlayerInfo()
    {
        Console.Write("Логин: ");
        _server.ShowInfo(Console.ReadLine()!.Trim());
    }

    private static void RunSearchBenchmarkOnLoaded()
    {
        Console.Write("Логин для поиска: ");
        var login = Console.ReadLine()!.Trim();

        Console.Write("Количество повторов (по умолчанию 100000): ");
        var input = Console.ReadLine()?.Trim();
        var iterations = string.IsNullOrEmpty(input) ? 100_000 : int.Parse(input);
        ValidateIterations(iterations);

        RunBenchmark(_server, login, iterations, "загруженный players.csv");
    }

    private static void RunStressBenchmark()
    {
        const int count = 100_000;

        Console.Write("Логин для поиска (Enter — player_99999): ");
        var input = Console.ReadLine()?.Trim();
        var login = string.IsNullOrEmpty(input) ? $"player_{count - 1}" : input;

        Console.Write("Количество повторов (по умолчанию 10000): ");
        var itInput = Console.ReadLine()?.Trim();
        var iterations = string.IsNullOrEmpty(itInput) ? 10_000 : int.Parse(itInput);
        ValidateIterations(iterations);

        Console.WriteLine($"Генерация {count} игроков...");
        var stressServer = BuildStressServer(count);
        Console.WriteLine("Готово.");

        RunBenchmark(stressServer, login, iterations, $"стресс-сервер на {count} игроков");
    }

    private static void TestListSearch()
    {
        Console.Write("Логин: ");
        var login = Console.ReadLine()!.Trim();

        Console.Write("Количество повторов: ");
        var iterations = int.Parse(Console.ReadLine()!.Trim());
        ValidateIterations(iterations);

        var (listMs, found) = Measure(() => _server.FindByLoginInList(login), iterations);

        Console.WriteLine("Поиск по LIST (линейный, O(n))");
        Console.WriteLine($"  Логин:      {login}");
        Console.WriteLine($"  Повторов:   {iterations}");
        Console.WriteLine($"  Время:      {listMs:F3} мс");
        Console.WriteLine($"  В среднем:  {listMs * 1000 / iterations:F6} мкс/поиск");
        Console.WriteLine($"  Найден:     {(found is null ? "нет" : found.Login)}");
    }

    private static void TestDictionarySearch()
    {
        Console.Write("Логин: ");
        var login = Console.ReadLine()!.Trim();

        Console.Write("Количество повторов: ");
        var iterations = int.Parse(Console.ReadLine()!.Trim());
        ValidateIterations(iterations);

        var (dictMs, found) = Measure(() => _server.FindByLogin(login), iterations);

        Console.WriteLine("Поиск по DICTIONARY (хеш-таблица, O(1))");
        Console.WriteLine($"  Логин:      {login}");
        Console.WriteLine($"  Повторов:   {iterations}");
        Console.WriteLine($"  Время:      {dictMs:F3} мс");
        Console.WriteLine($"  В среднем:  {dictMs * 1000 / iterations:F6} мкс/поиск");
        Console.WriteLine($"  Найден:     {(found is null ? "нет" : found.Login)}");
    }

    private static void TestComparison()
    {
        Console.Write("Логин: ");
        var login = Console.ReadLine()!.Trim();

        Console.Write("Количество повторов: ");
        var iterations = int.Parse(Console.ReadLine()!.Trim());
        ValidateIterations(iterations);

        Console.WriteLine();
        Console.WriteLine($"{"Коллекция",-14} {"Время, мс",12} {"мкс/поиск",14} {"Сложность",10}");
        Console.WriteLine(new string('-', 56));

        var (listMs, listFound) = Measure(() => _server.FindByLoginInList(login), iterations);
        Console.WriteLine($"{"List",-14} {listMs,12:F3} {listMs * 1000 / iterations,14:F6} {"O(n)",10}");

        var (dictMs, dictFound) = Measure(() => _server.FindByLogin(login), iterations);
        Console.WriteLine($"{"Dictionary",-14} {dictMs,12:F3} {dictMs * 1000 / iterations,14:F6} {"O(1)",10}");

        Console.WriteLine(new string('-', 56));
        PrintSpeedComparison(listMs, dictMs);
        Console.WriteLine($"Найдено: List={listFound?.Login ?? "нет"}, Dictionary={dictFound?.Login ?? "нет"}");
    }

    private static void RunBenchmark(GameServer server, string login, int iterations, string label)
    {
        ValidateIterations(iterations);

        Console.WriteLine();
        Console.WriteLine($"=== Замер поиска: {label} ===");
        Console.WriteLine($"Игроков на сервере: {server.AllPlayers.Count}, повторов: {iterations}");
        Console.WriteLine();

        var (listMs, listFound) = Measure(() => server.FindByLoginInList(login), iterations);
        var (dictMs, dictFound) = Measure(() => server.FindByLogin(login), iterations);

        Console.WriteLine($"[List]       {listMs,10:F3} мс   (найден: {listFound?.Login ?? "нет"})");
        Console.WriteLine($"[Dictionary] {dictMs,10:F3} мс   (найден: {dictFound?.Login ?? "нет"})");

        PrintSpeedComparison(listMs, dictMs);
    }

    private static void PrintSpeedComparison(double listMs, double dictMs)
    {
        if (dictMs < listMs && dictMs > 0)
            Console.WriteLine($"Словарь быстрее в {listMs / dictMs:F1} раз.");
        else if (listMs < dictMs && listMs > 0)
            Console.WriteLine($"Список быстрее в {dictMs / listMs:F1} раз.");
        else
            Console.WriteLine("Время выполнения сопоставимо.");
    }

    private static void ValidateIterations(int iterations)
    {
        if (iterations <= 0)
            throw new ArgumentOutOfRangeException(nameof(iterations), "Количество повторов должно быть больше нуля.");
    }

    private static (double ms, Character? found) Measure(Func<Character?> search, int iterations)
    {
        ValidateIterations(iterations);
        search();

        var sw = Stopwatch.StartNew();
        Character? found = null;
        for (var i = 0; i < iterations; i++)
            found = search();
        sw.Stop();
        return (sw.Elapsed.TotalMilliseconds, found);
    }

    private static GameServer BuildStressServer(int count)
    {
        var stressServer = new GameServer();
        for (var i = 0; i < count; i++)
            stressServer.Connect($"player_{i}", i % 100 + 1, 100, i % 2 == 0);
        return stressServer;
    }
}