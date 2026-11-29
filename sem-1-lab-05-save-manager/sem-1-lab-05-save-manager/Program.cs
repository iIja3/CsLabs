using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;

namespace lab5;

public class SaveEntry
{
    public string Name { get; set; }
    public string FileName { get; set; }
    public string UpdatedAt { get; set; }
}

public class Position
{
    public int X { get; set; }
    public int Y { get; set; }
}

public class SaveData
{
    public string character { get; set; }
    public string map { get; set; }
    public Position position { get; set; }
    public int health { get; set; }
    public List<string> inventory { get; set; }
}

public class Program
{
    private static string FormatTimestamp() => DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss");
    public static List<SaveEntry> SeedDefaultSaves(string indexPath, string savesDirectory)
    {
        Directory.CreateDirectory(savesDirectory);

        string now = FormatTimestamp();

        var defaultEntries = new List<SaveEntry>
        {
            new SaveEntry
            {
                Name = "HeroStart",
                FileName = "hero_start.json",
                UpdatedAt = now
            },
            new SaveEntry
            {
                Name = "DarkForest",
                FileName = "dark_forest.json",
                UpdatedAt = now
            }
        };

        var defaultSaves = new Dictionary<string, SaveData>
        {
            ["hero_start.json"] = new SaveData
            {
                character = "Аэлин",
                map = "Деревня новичков",
                position = new Position { X = 12, Y = 34 },
                health = 100,
                inventory = new List<string> { "Ржавый меч", "Зелье здоровья", "Хлеб" }
            },
            ["dark_forest.json"] = new SaveData
            {
                character = "Аэлин",
                map = "Тёмный лес",
                position = new Position { X = 148, Y = 92 },
                health = 75,
                inventory = new List<string> { "Стальной клинок", "Факел", "Отмычка" }
            }
        };

        foreach (var entry in defaultEntries)
        {
            if (defaultSaves.TryGetValue(entry.FileName, out var saveData))
            {
                SaveGame(savesDirectory, entry, saveData);
            }
        }

        SaveIndex(indexPath, defaultEntries);
        Console.WriteLine($"Созданы стартовые сохранения в '{savesDirectory}' и файл индекса '{indexPath}'.");
        return defaultEntries;
    }

    public static List<SaveEntry> LoadIndex(string indexPath, string savesDirectory)
    {
        if (!File.Exists(indexPath))
        {
            Console.WriteLine($"Файл индекса '{indexPath}' не найден на диске.");
            Console.WriteLine("Инициализируем данные задания по умолчанию...");
            return SeedDefaultSaves(indexPath, savesDirectory);
        }

        Console.WriteLine($"Чтение файла индекса: {indexPath}...");
        string jsonContent = File.ReadAllText(indexPath);
        if (string.IsNullOrWhiteSpace(jsonContent))
        {
            Console.WriteLine("Файл индекса пуст. Инициализируем данные задания по умолчанию...");
            return SeedDefaultSaves(indexPath, savesDirectory);
        }

        List<SaveEntry> entries = JsonConvert.DeserializeObject<List<SaveEntry>>(jsonContent);
        if (entries == null || entries.Count == 0)
        {
            Console.WriteLine("Индекс не содержит записей. Инициализируем данные задания по умолчанию...");
            return SeedDefaultSaves(indexPath, savesDirectory);
        }

        Directory.CreateDirectory(savesDirectory);
        Console.WriteLine($"Индекс успешно загружен. Записей найдено: {entries.Count}");
        return entries;
    }

    public static SaveData LoadSave(string savesDirectory, SaveEntry entry)
    {
        if (entry == null || string.IsNullOrWhiteSpace(entry.FileName))
        {
            Console.WriteLine("У выбранной записи отсутствует имя файла. Проверьте index.json.");
            return null;
        }

        string savePath = Path.Combine(savesDirectory, entry.FileName);
        if (!File.Exists(savePath))
        {
            Console.WriteLine($"Файл сохранения '{savePath}' не найден.");
            return null;
        }

        string json = File.ReadAllText(savePath);
        return JsonConvert.DeserializeObject<SaveData>(json);
    }

    public static void PrintSave(SaveEntry entry, SaveData save)
    {
        if (entry == null)
        {
            Console.WriteLine("Запись сохранения не выбрана.");
            return;
        }

        if (save == null)
        {
            Console.WriteLine("Не удалось загрузить данные сохранения.");
            return;
        }

        int posX = save.position?.X ?? 0;
        int posY = save.position?.Y ?? 0;
        string inventoryText = (save.inventory != null && save.inventory.Count > 0)
            ? string.Join(", ", save.inventory)
            : "пусто";

        Console.WriteLine($"Информация о сохранении: {entry.Name}");
        Console.WriteLine($"Файл сохранения: {entry.FileName}");
        Console.WriteLine($"Последнее изменение: {entry.UpdatedAt}");
        Console.WriteLine($"Персонаж: {save.character}");
        Console.WriteLine($"Карта: {save.map}");
        Console.WriteLine($"Координаты: x = {posX}, y = {posY}");
        Console.WriteLine($"Здоровье: {save.health}");
        Console.WriteLine($"Инвентарь: {inventoryText}");
    }

    public static SaveEntry FindByName(List<SaveEntry> entries, string name)
    {
        if (entries == null || string.IsNullOrWhiteSpace(name))
        {
            return null;
        }

        return entries.Find(x => x != null && !string.IsNullOrWhiteSpace(x.Name) && x.Name.Equals(name.Trim(), StringComparison.OrdinalIgnoreCase));
    }

    public static void SaveGame(string savesDirectory, SaveEntry entry, SaveData save)
    {
        if (entry == null || string.IsNullOrWhiteSpace(entry.FileName) || save == null)
        {
            Console.WriteLine("Некорректные данные для сохранения игры.");
            return;
        }

        Directory.CreateDirectory(savesDirectory);
        string savePath = Path.Combine(savesDirectory, entry.FileName);
        string json = JsonConvert.SerializeObject(save, Formatting.Indented);
        File.WriteAllText(savePath, json);
    }

    public static void SaveIndex(string indexPath, List<SaveEntry> entries)
    {
        string json = JsonConvert.SerializeObject(entries ?? new List<SaveEntry>(), Formatting.Indented);
        File.WriteAllText(indexPath, json);
    }

    public static void CreateBackup(string savesDirectory, string backupsDirectory, SaveEntry entry)
    {
        if (entry == null || string.IsNullOrWhiteSpace(entry.FileName))
        {
            Console.WriteLine("У выбранной записи отсутствует имя файла. Проверьте index.json.");
            return;
        }

        string sourcePath = Path.Combine(savesDirectory, entry.FileName);
        if (!File.Exists(sourcePath))
        {
            Console.WriteLine($"Файл сохранения '{sourcePath}' не найден, резервная копия не создана.");
            return;
        }

        Directory.CreateDirectory(backupsDirectory);
        string backupPath = Path.Combine(backupsDirectory, entry.FileName);

        File.Copy(sourcePath, backupPath, true);
        Console.WriteLine($"Резервная копия успешно создана: {backupPath}");
    }

    public static void RestoreBackup(string savesDirectory, string backupsDirectory, SaveEntry entry)
    {
        if (entry == null || string.IsNullOrWhiteSpace(entry.FileName))
        {
            Console.WriteLine("У выбранной записи отсутствует имя файла. Проверьте index.json.");
            return;
        }

        string backupPath = Path.Combine(backupsDirectory, entry.FileName);
        if (!File.Exists(backupPath))
        {
            Console.WriteLine($"Резервная копия '{backupPath}' не найдена.");
            return;
        }

        Directory.CreateDirectory(savesDirectory);
        string targetPath = Path.Combine(savesDirectory, entry.FileName);

        File.Copy(backupPath, targetPath, true);
        entry.UpdatedAt = FormatTimestamp();
        Console.WriteLine("Сохранение успешно восстановлено из резервной копии.");
    }

    public static void DeleteSave(string savesDirectory, string indexPath, List<SaveEntry> entries, SaveEntry entry)
    {
        if (entry == null || string.IsNullOrWhiteSpace(entry.FileName))
        {
            Console.WriteLine("У выбранной записи отсутствует имя файла. Проверьте index.json.");
            return;
        }

        string savePath = Path.Combine(savesDirectory, entry.FileName);
        if (File.Exists(savePath))
        {
            File.Delete(savePath);
            Console.WriteLine("Файл сохранения удалён с диска.");
        }
        else
        {
            Console.WriteLine("Файл сохранения на диске отсутствовал.");
        }

        entries.Remove(entry);
        SaveIndex(indexPath, entries);
        Console.WriteLine("Запись успешно удалена из index.json.");
    }

    public static void ShowAllSaves(List<SaveEntry> entries)
    {
        if (entries == null || entries.Count == 0)
        {
            Console.WriteLine("Список сохранений пуст.");
            return;
        }

        Console.WriteLine("Список доступных сохранений:");
        foreach (var e in entries)
        {
            Console.WriteLine($"Название: {e.Name} | Файл: {e.FileName} | Изменено: {e.UpdatedAt}");
        }
    }

    public static SaveEntry PromptForSave(List<SaveEntry> entries)
    {
        if (entries == null || entries.Count == 0)
        {
            Console.WriteLine("Список сохранений пуст.");
            return null;
        }

        ShowAllSaves(entries);
        Console.Write("Введите имя сохранения: ");
        string name = Console.ReadLine();

        var entry = FindByName(entries, name);
        if (entry == null)
        {
            Console.WriteLine($"Сохранение с именем '{name}' не найдено.");
        }

        return entry;
    }

    public static void EditSaveData(SaveData save)
    {
        Console.WriteLine("Редактирование данных (оставьте поле пустым и нажмите Enter, чтобы не менять значение):");

        Console.Write($"Текущий персонаж [{save.character}]. Новый персонаж: ");
        string character = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(character))
        {
            save.character = character.Trim();
        }

        Console.Write($"Текущая карта [{save.map}]. Новая карта: ");
        string map = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(map))
        {
            save.map = map.Trim();
        }

        Console.Write($"Текущий X [{save.position?.X}]. Новый X: ");
        string xInput = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(xInput) && int.TryParse(xInput, out int x))
        {
            if (save.position == null) save.position = new Position();
            save.position.X = x;
        }

        Console.Write($"Текущий Y [{save.position?.Y}]. Новый Y: ");
        string yInput = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(yInput) && int.TryParse(yInput, out int y))
        {
            if (save.position == null) save.position = new Position();
            save.position.Y = y;
        }

        Console.Write($"Текущее здоровье [{save.health}]. Новое здоровье: ");
        string healthInput = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(healthInput) && int.TryParse(healthInput, out int health))
        {
            save.health = health;
        }

        string currentInventory = save.inventory != null ? string.Join(", ", save.inventory) : "";
        Console.Write($"Текущий инвентарь [{currentInventory}]. Новый инвентарь (через запятую): ");
        string invInput = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(invInput))
        {
            string[] items = invInput.Split(',', StringSplitOptions.RemoveEmptyEntries);
            save.inventory = new List<string>();
            foreach (string item in items)
            {
                string trimmed = item.Trim();
                if (!string.IsNullOrEmpty(trimmed))
                {
                    save.inventory.Add(trimmed);
                }
            }
        }
    }

    public static void Main()
    {
        string indexPath = "index.json";
        string savesPath = "saves";
        string backupsPath = "backups";

        List<SaveEntry> entries = LoadIndex(indexPath, savesPath);

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("=== МЕНЕДЖЕР СОХРАНЕНИЙ ИГРЫ ===");
            Console.WriteLine("1. Показать список сохранений");
            Console.WriteLine("2. Посмотреть данные сохранения");
            Console.WriteLine("3. Изменить данные персонажа");
            Console.WriteLine("4. Создать резервную копию");
            Console.WriteLine("5. Восстановить резервную копию");
            Console.WriteLine("6. Удалить сохранение");
            Console.WriteLine("7. Выйти");
            Console.Write("Выберите пункт меню (1-7): ");

            string choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    ShowAllSaves(entries);
                    break;

                case "2":
                    {
                        var entry = PromptForSave(entries);
                        if (entry != null)
                        {
                            var save = LoadSave(savesPath, entry);
                            PrintSave(entry, save);
                        }
                        break;
                    }

                case "3":
                    {
                        var entry = PromptForSave(entries);
                        if (entry != null)
                        {
                            var save = LoadSave(savesPath, entry);
                            if (save != null)
                            {
                                EditSaveData(save);
                                SaveGame(savesPath, entry, save);
                                entry.UpdatedAt = FormatTimestamp();
                                SaveIndex(indexPath, entries);
                                Console.WriteLine("Данные сохранения успешно изменены и обновлены в индексе!");
                            }
                        }
                        break;
                    }

                case "4":
                    {
                        var entry = PromptForSave(entries);
                        if (entry != null)
                        {
                            CreateBackup(savesPath, backupsPath, entry);
                        }
                        break;
                    }

                case "5":
                    {
                        var entry = PromptForSave(entries);
                        if (entry != null)
                        {
                            RestoreBackup(savesPath, backupsPath, entry);
                            SaveIndex(indexPath, entries);
                        }
                        break;
                    }

                case "6":
                    {
                        var entry = PromptForSave(entries);
                        if (entry != null)
                        {
                            DeleteSave(savesPath, indexPath, entries, entry);
                        }
                        break;
                    }

                case "7":
                    Console.WriteLine("Выход из программы. До свидания!");
                    return;

                default:
                    Console.WriteLine("Неверный выбор. Пожалуйста, введите число от 1 до 7.");
                    break;
            }
        }
    }
}