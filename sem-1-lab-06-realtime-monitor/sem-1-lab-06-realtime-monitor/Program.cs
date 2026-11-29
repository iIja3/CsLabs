using System;
using System.IO;
using System.Timers;

namespace lab6;

public class ServerMonitor : IDisposable
{
    private readonly Random _random = new();
    private readonly System.Timers.Timer _timer;

    private double _cpu = 35;
    private double _ram = 42;
    private double _temperature = 48;

    public event Action<double, double, double>? DataReceived;

    public ServerMonitor(double intervalMs = 1000)
    {
        _timer = new System.Timers.Timer(intervalMs)
        {
            AutoReset = true
        };
        _timer.Elapsed += (_, _) => GenerateData();
    }

    public void Start()
    {
        _timer.Start();
    }

    public void Stop()
    {
        _timer.Stop();
    }

    private void GenerateData()
    {
        _cpu += _random.NextDouble() * 10 - 5;
        _ram += _random.NextDouble() * 6 - 3;
        _temperature += _random.NextDouble() * 4 - 2;

        _cpu = Math.Clamp(_cpu, 0, 100);
        _ram = Math.Clamp(_ram, 10, 100);
        _temperature = Math.Clamp(_temperature, 30, 95);

        DataReceived?.Invoke(
            Math.Round(_cpu, 1),
            Math.Round(_ram, 1),
            Math.Round(_temperature, 1));
    }

    public void RenderGraph()
    {
        Program.RenderGraph();
    }

    public void Dispose()
    {
        _timer.Stop();
        _timer.Dispose();
    }
}

public class Monitor : ServerMonitor
{
    public static string[] RenderGraph(double[] data) => Program.RenderGraph(data);
}

public class Program
{
    private static readonly object _syncLock = new();
    private static double[] cpuHi = new double[20];
    private static double[] tHi = new double[20];
    private static double[] ramHi = new double[20];
    private static int index = 0;
    private static int count = 0;

    public const int GraphWidth = 20;
    public const int GraphHeight = 15;
    private const string LogFilePath = "measurements.txt";

    public static void Main()
    {
        using var monitor = new ServerMonitor(1000);
        monitor.DataReceived += OnDataReceived;
        monitor.Start();

        Console.WriteLine("Мониторинг запущен.");
        Console.WriteLine("Для завершения программы нажмите Enter.");

        Console.ReadLine();

        monitor.Stop();
    }

    public static void OnDataReceived(double cpu, double ram, double temperature)
    {
        double[] snapshotCpu;
        int snapshotCount;
        int snapshotIndex;

        lock (_syncLock)
        {
            cpuHi[index] = cpu;
            ramHi[index] = ram;
            tHi[index] = temperature;

            index = (index + 1) % GraphWidth;
            if (count < GraphWidth)
                count++;

            snapshotCpu = (double[])cpuHi.Clone();
            snapshotCount = count;
            snapshotIndex = index;

            try
            {
                File.AppendAllText(LogFilePath, $"{cpu}|{ram}|{temperature}{Environment.NewLine}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка записи в файл: {ex.Message}");
            }

            RenderConsoleView(cpu, ram, temperature, snapshotCpu, snapshotCount, snapshotIndex);
        }
    }

    private static void RenderConsoleView(
        double currentCpu,
        double currentRam,
        double currentTemp,
        double[] bufferCpu,
        int itemCount,
        int nextIndex)
    {
        try
        {
            if (!Console.IsOutputRedirected)
            {
                Console.SetCursorPosition(0, 2);
            }
        }
        catch (IOException)
        {
            
        }
        catch (ArgumentOutOfRangeException)
        {

        }

        Console.WriteLine("Текущие значения:               ");
        Console.WriteLine($"CPU:         {currentCpu,5:F1}%            ");
        Console.WriteLine($"RAM:         {currentRam,5:F1}%            ");
        Console.WriteLine($"Temperature: {currentTemp,5:F1} °C          ");
        Console.WriteLine();

        RenderGraph(bufferCpu, itemCount, nextIndex);
    }

    public static void RenderGraph()
    {
        lock (_syncLock)
        {
            RenderGraph(cpuHi, count, index);
        }
    }

    private static void RenderGraph(double[] bufferCpu, int itemCount, int nextIndex)
    {
        var values = new double[itemCount];
        int start = (itemCount < GraphWidth) ? 0 : nextIndex;
        for (int i = 0; i < itemCount; i++)
        {
            values[i] = bufferCpu[(start + i) % GraphWidth];
        }

        var columns = RenderGraph(values);

        Console.WriteLine("График CPU (последние 20 измерений):");
        for (int row = GraphHeight - 1; row >= 0; row--)
        {
            Console.Write("|");
            for (int col = 0; col < GraphWidth; col++)
            {
                char c = (row < columns[col].Length) ? columns[col][row] : ' ';
                Console.Write(c);
            }
            Console.WriteLine("|");
        }
        Console.WriteLine("+" + new string('-', GraphWidth) + "+");
        Console.WriteLine();
    }

    public static string[] RenderGraph(double[] data)
    {
        var columns = new string[GraphWidth];

        if (data == null || data.Length == 0)
        {
            for (int i = 0; i < GraphWidth; i++)
                columns[i] = new string(' ', GraphHeight);
            return columns;
        }

        int take = Math.Min(data.Length, GraphWidth);
        int offset = GraphWidth - take;
        var values = new double[GraphWidth];

        for (int i = 0; i < take; i++)
            values[offset + i] = data[data.Length - take + i];

        for (int col = 0; col < GraphWidth; col++)
        {
            double v = Math.Clamp(values[col], 0, 100);
            int filled = (int)Math.Round(v / 100.0 * GraphHeight);
            columns[col] = new string('#', filled) + new string(' ', GraphHeight - filled);
        }

        return columns;
    }
}