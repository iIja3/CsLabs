using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace lab7;

public sealed class TreeNode
{
    public TreeNode(string name)
    {
        Name = name;
    }

    public string Name { get; }

    public List<TreeNode> Children { get; } = new();
}

public static class TreeBuilder
{
    private static readonly string[] DefaultTreeLines =
    [
        "Root",
        "BEGIN A",
        "  BEGIN C",
        "  BEGIN В",
        "  END",
        "END",
        "BEGIN В",
        "END"
    ];

    public static string[] LoadOrCreateLines(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            throw new ArgumentException("Путь к файлу не может быть пустым.", nameof(filePath));
        }

        var directory = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        if (!File.Exists(filePath))
        {
            File.WriteAllLines(filePath, DefaultTreeLines);
        }

        return File.ReadAllLines(filePath);
    }

    public static TreeNode BuildFromFile(string filePath)
    {
        var lines = LoadOrCreateLines(filePath);
        return Build(lines);
    }

    public static TreeNode Build(string[] lines)
    {
        if (lines is null)
        {
            throw new ArgumentNullException(nameof(lines));
        }

        var lineIndex = 0;

        while (lineIndex < lines.Length && string.IsNullOrWhiteSpace(lines[lineIndex]))
        {
            lineIndex++;
        }

        if (lineIndex >= lines.Length)
        {
            throw new InvalidOperationException("Входной файл дерева пуст.");
        }

        var rootName = lines[lineIndex].Trim();
        if (string.IsNullOrEmpty(rootName) || rootName == "END" || rootName.StartsWith("BEGIN ", StringComparison.Ordinal))
        {
            throw new FormatException(
                $"Некорректная строка {lineIndex + 1}: \"{lines[lineIndex]}\". Ожидалось имя корневого узла.");
        }

        var root = new TreeNode(rootName);
        lineIndex++;

        PopulateChildren(lines, ref lineIndex, root);

        return root;
    }

    public static string Format(TreeNode root)
    {
        if (root is null)
        {
            throw new ArgumentNullException(nameof(root));
        }

        var sb = new StringBuilder();
        sb.AppendLine(root.Name);
        AppendFormattedChildren(root.Children, string.Empty, sb);
        return sb.ToString();
    }

    private static void PopulateChildren(string[] lines, ref int lineIndex, TreeNode parent)
    {
        while (lineIndex < lines.Length)
        {
            var rawLine = lines[lineIndex];
            var line = rawLine.Trim();

            if (string.IsNullOrEmpty(line))
            {
                lineIndex++;
                continue;
            }

            if (line == "END")
            {
                lineIndex++;
                return;
            }

            if (line.StartsWith("BEGIN ", StringComparison.Ordinal))
            {
                var name = line.Substring(6).Trim();
                var child = new TreeNode(name);
                parent.Children.Add(child);

                lineIndex++;
                PopulateChildren(lines, ref lineIndex, child);
                continue;
            }

            throw new FormatException(
                $"Неизвестная строка {lineIndex + 1}: \"{rawLine}\". Ожидалось BEGIN <имя>, END или пустая строка.");
        }
    }

    private static void AppendFormattedChildren(IReadOnlyList<TreeNode> children, string indent, StringBuilder sb)
    {
        for (var i = 0; i < children.Count; i++)
        {
            var isLast = i == children.Count - 1;
            var branchSymbol = isLast ? "└─" : "├─";
            var node = children[i];

            sb.Append(indent);
            sb.Append(branchSymbol);
            sb.AppendLine(node.Name);

            var nextIndent = indent + (isLast ? "  " : "│ ");
            AppendFormattedChildren(node.Children, nextIndent, sb);
        }
    }
}
internal class Program
{
    private const string TreeFilePath = "tree.txt";

    private static void Main()
    {
        var tree = TreeBuilder.BuildFromFile(TreeFilePath);
        Console.Write(TreeBuilder.Format(tree));
    }
}