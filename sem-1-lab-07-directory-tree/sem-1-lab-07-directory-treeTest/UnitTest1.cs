using System;
using System.IO;

namespace lab7;

internal class Program
{
    private const string TreeFilePath = "tree.txt";

    private static void Main()
    {
        var lines = LoadOrCreateTreeLines(TreeFilePath);
        var tree = TreeBuilder.Build(lines);
        Console.Write(TreeBuilder.Format(tree));
    }

    private static string[] LoadOrCreateTreeLines(string filePath)
    {
        if (!File.Exists(filePath))
        {
            var defaultLines = new[]
            {
                "Root",
                "BEGIN A",
                "  BEGIN C",
                "  BEGIN В",
                "  END",
                "END",
                "BEGIN B",
                "END"
            };

            File.WriteAllLines(filePath, defaultLines);
        }

        return File.ReadAllLines(filePath);
    }
}