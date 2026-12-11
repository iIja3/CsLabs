using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace sem_1_lab_12_game_world;
public static class GameLogExtensions
{
    public static void AppendGameEvent(this StringBuilder builder, int step, int x, int y, string result)
    {
        builder.AppendLine($"Ход {step} | ({x}, {y}) | {result}");
    }
}
