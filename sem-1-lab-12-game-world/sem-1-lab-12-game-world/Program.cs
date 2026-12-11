using System;
using System.Text;
using sem_1_lab_12_game_world;
using System.IO;
using GameReplay;

internal static class Program
{
    private static void Main()
    {
        var session = new GameSession("world.txt", "interactions.txt");
        ReplayScreen.Run(session);
    }
}