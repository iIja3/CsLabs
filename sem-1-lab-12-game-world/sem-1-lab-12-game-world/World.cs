using System;
using System.Collections.Generic;
using System.Text;

namespace sem_1_lab_12_game_world;

public class World
{
    private readonly GameObject?[,] _objects;
    private readonly Player _player;
    public int Width { get; }
    public int Height { get; }
    public Player Player => _player;
    private readonly string[] _origionalRows;

    public IReadOnlyList<string> OriginalRows => _origionalRows;
    private World(int width, int height, GameObject?[,] objects, Player player, string[] origionalRows)
    {
        Width = width;
        Height = height;
        _objects = objects;
        _player = player;
        _origionalRows = origionalRows;
    }
    public static World Load(string path)
    {
        string[] lines = File.ReadAllLines(path);
        string[] size = lines[0].Split('|');
        int width = int.Parse(size[0]);
        int height = int.Parse(size[1]);
        var originalRows = new string[height];
        Player? player = null;
        var objects = new GameObject?[height,width];
        for (int y = 0; y < height; y++)
        {
            string row = lines[y + 1];
            originalRows[y] = row;
            for (int x = 0; x < width; x++)
            {
                char c = row[x];
                switch (c)
                {
                    case 'P': player = new Player(); break;
                    case 'M': objects[y, x] = new Monster(x, y); break;
                    case 'F': objects[y, x] = new Campfire(x, y); break;
                    case 'C': objects[y, x] = new Chest(x, y); break;
                }
            }
        }
        if (player is null)
            throw new InvalidDataException("В карте нет игрока 'P'.");
        return new World(width, height, objects, player, originalRows);
    }
    public GameObject? FindAt(int x, int y)
    {
        if (x < 0 || y < 0 || y >= Height || x >= Width)
            return null;
        return _objects[y, x];
    }
}