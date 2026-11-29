using System;
using System.IO;

namespace lab9;

public class Character
{
    public string Name { get; }
    public string ClassName { get; }
    public int MaxHp { get; }
    public int Level { get; private set; }
    public int Experience { get; private set; }
    public int Hp { get; private set; }
    public int Gold { get; private set; }
    public int Strength { get; private set; }
    public int Defense { get; private set; }
    private const int ExperiencePerLevel = 100;

    public Character(
        string name,
        int maxHealth,
        string className = "Warrior",
        int level = 1,
        int experience = 0,
        int gold = 0,
        int strength = 10,
        int defense = 5)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Имя персонажа не может быть пустым.", nameof(name));
        if (maxHealth <= 0)
            throw new ArgumentOutOfRangeException(nameof(maxHealth), "Максимальное здоровье должно быть положительным.");
        if (level < 1)
            throw new ArgumentOutOfRangeException(nameof(level), "Уровень не может быть меньше 1.");
        if (experience < 0)
            throw new ArgumentOutOfRangeException(nameof(experience), "Опыт не может быть отрицательным.");
        if (gold < 0)
            throw new ArgumentOutOfRangeException(nameof(gold), "Золото не может быть отрицательным.");

        Name = name;
        ClassName = className;
        MaxHp = maxHealth;
        Hp = MaxHp;
        Level = level;
        Experience = experience;
        Gold = gold;
        Strength = strength;
        Defense = defense;
    }

    public void TakeDamage(int damage)
    {
        if (damage < 0)
            throw new ArgumentOutOfRangeException(nameof(damage), "Урон не может быть отрицательным.");

        Hp = Math.Max(0, Hp - damage);
    }

    public void Heal(int amount)
    {
        if (amount < 0)
            throw new ArgumentOutOfRangeException(nameof(amount), "Количество лечения не может быть отрицательным.");
        if (Hp == 0)
            throw new InvalidOperationException("Нельзя лечить персонажа с нулевым здоровьем.");

        int missingHp = MaxHp - Hp;
        if (amount > missingHp)
            throw new ArgumentOutOfRangeException(
                nameof(amount),
                $"Лечение ({amount}) превышает недостающее здоровье ({missingHp}).");

        Hp += amount;
    }

    public void GainExperience(int amount)
    {
        if (amount < 0)
            throw new ArgumentOutOfRangeException(nameof(amount), "Опыт не может быть отрицательным.");

        long totalExperience = (long)Experience + amount;
        while (totalExperience >= ExperiencePerLevel)
        {
            totalExperience -= ExperiencePerLevel;
            LevelUp();
        }

        Experience = (int)totalExperience;
    }

    public void LevelUp()
    {
        if ((long)Level + 1 > int.MaxValue)
            throw new OverflowException("Достигнут максимальный уровень персонажа.");
        if ((long)Strength + 1 > int.MaxValue || (long)Defense + 1 > int.MaxValue)
            throw new OverflowException("Достигнуто максимальное значение характеристик.");

        Level += 1;
        Strength += 1;
        Defense += 1;
    }

    public void AddGold(int amount)
    {
        if (amount < 0)
            throw new ArgumentOutOfRangeException(nameof(amount), "Количество золота не может быть отрицательным.");

        long newGold = (long)Gold + amount;
        if (newGold > int.MaxValue)
            throw new OverflowException("Количество золота превышает допустимый максимум.");

        Gold = (int)newGold;
    }

    public void delGold(int amount)
    {
        if (amount < 0)
            throw new ArgumentOutOfRangeException(nameof(amount), "Количество золота не может быть отрицательным.");
        if (amount > Gold)
            throw new InvalidOperationException($"Недостаточно золота: требуется {amount}, доступно {Gold}.");

        Gold -= amount;
    }

    public override string ToString() =>
        $"Имя: {Name} | Класс: {ClassName} | Уровень: {Level} | " +
        $"Опыт: {Experience}/{ExperiencePerLevel} | Здоровье: {Hp}/{MaxHp} | " +
        $"Золото: {Gold} | Сила: {Strength} | Защита: {Defense}";
}

class Program
{
    public static int ReadInt(string prompt)
    {
        Console.Write(prompt);
        string? input = Console.ReadLine();
        if (input is null)
            throw new FormatException("Ввод не может быть пустым.");

        return int.Parse(input);
    }

    public static void Main()
    {
        var lines = File.ReadAllText("character.txt").Split('|');

        var character = new Character(
            name: lines[0].Trim(),
            className: lines[1].Trim(),
            maxHealth: int.Parse(lines[2]),
            level: int.Parse(lines[3]),
            experience: int.Parse(lines[4]),
            gold: int.Parse(lines[5]),
            strength: int.Parse(lines[6]),
            defense: int.Parse(lines[7]));

        while (true)
        {
            Console.WriteLine("Меню РПГ:");
            Console.WriteLine("1 - Показать информацию");
            Console.WriteLine("2 - Получить урон");
            Console.WriteLine("3 - Восстановить здоровье");
            Console.WriteLine("4 - Получить опыт");
            Console.WriteLine("5 - Получить золото");
            Console.WriteLine("6 - Потратить золото");
            Console.WriteLine("7 - Повысить уровень");
            Console.WriteLine("0 - Выход");

            var choice = Console.ReadLine();

            try
            {
                switch (choice)
                {
                    case "1":
                        Console.WriteLine(character);
                        break;
                    case "2":
                        character.TakeDamage(ReadInt("Введите количество урона: "));
                        break;
                    case "3":
                        character.Heal(ReadInt("Введите количество лечения: "));
                        break;
                    case "4":
                        character.GainExperience(ReadInt("Введите количество опыта: "));
                        break;
                    case "5":
                        character.AddGold(ReadInt("Введите количество золота: "));
                        break;
                    case "6":
                        character.delGold(ReadInt("Введите сумму траты: "));
                        break;
                    case "7":
                        character.LevelUp();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Неизвестная команда.");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }
    }
}