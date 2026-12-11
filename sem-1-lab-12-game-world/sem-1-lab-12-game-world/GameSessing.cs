using GameReplay;
using System;
using System.Collections.Generic;
using System.Text;

namespace sem_1_lab_12_game_world;

public sealed class GameSession : IReplaySession
{
    private readonly World _world;
    private readonly List<(int X, int Y)> _targets;
    private readonly StringBuilder _log = new();
    private int _step;
    private ReplayCell? _lastTarget;

    private static List<(int X, int Y)> LoadTargets(string path)
    {
        var targets = new List<(int X, int Y)>();
        foreach (string line in File.ReadAllLines(path))
        {
            string[] parts = line.Split('|');
            targets.Add((int.Parse(parts[0]), int.Parse(parts[1])));
        }
        return targets;
    }
    public GameSession(string worldPath, string interactionsPath)
    {
        _world = World.Load(worldPath);
        _targets = LoadTargets(interactionsPath);
    }
    private List<string> BuildMapRows()
    {
        var rows = new List<string>();
        for (int y = 0; y < _world.Height; y++)
        {
            var sb = new StringBuilder();
            for (int x = 0; x < _world.Width; x++)
            {
                GameObject? obj = _world.FindAt(x, y);
                if (obj is not null)
                {
                    sb.Append(obj.MapSymbol);        
                }
                else
                {
                    char original = _world.OriginalRows[y][x];
                    sb.Append(original);           
                }
            }
            rows.Add(sb.ToString());
        }
        return rows;
    }
    public ReplayFrame GetFrame()
    {
        return new ReplayFrame(
            MapRows: BuildMapRows(),
            Health: _world.Player.Health,
            CompletedSteps: _step,
            TotalSteps: _targets.Count,
            LastTarget: _lastTarget,
            LogText: _log.ToString());
    }

    public void Step()
    {
        if (_step >= _targets.Count) return;

        var (x, y) = _targets[_step];
        _step++;
        _lastTarget = new ReplayCell(x, y);

        GameObject? obj = _world.FindAt(x, y);
        string result = obj is null ? "Объект для взаимодействия отсутствует." : obj.Interact(_world.Player);

        _log.AppendGameEvent(_step, x, y, result);

        if (_step == _targets.Count)
        {
            _log.AppendLine($"Итоговое здоровье: {_world.Player.Health}.");
            File.WriteAllText("game.log", _log.ToString());
        }
    }
}
