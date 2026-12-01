using System;
using System.Collections.Generic;
using System.IO;

class Program
{
    private const string LogFilePath = "activity_log.txt";

    static void Main(string[] args)
    {
        Dictionary<string, int> log = LoadLog();

        bool running = true;
        while (running)
        {
            Console.Clear();
            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Start breathing activity");
            Console.WriteLine("  2. Start reflection activity");
            Console.WriteLine("  3. Start listing activity");
            Console.WriteLine("  4. Start visualization activity");
            Console.WriteLine("  5. Show activity log");
            Console.WriteLine("  6. Quit");
            Console.Write("Select a choice from the menu: ");

            string choice = Console.ReadLine()?.Trim() ?? string.Empty;

            Activity activity;
            string logKey;

            switch (choice)
            {
                case "1":
                    activity = new BreathingActivity();
                    logKey = "Breathing";
                    break;
                case "2":
                    activity = new ReflectionActivity();
                    logKey = "Reflection";
                    break;
                case "3":
                    activity = new ListingActivity();
                    logKey = "Listing";
                    break;
                case "4":
                    activity = new VisualizationActivity();
                    logKey = "Visualization";
                    break;
                case "5":
                    ShowLog(log);
                    continue;
                case "6":
                    SaveLog(log);
                    running = false;
                    continue;
                default:
                    Console.WriteLine("\nInvalid choice. Press Enter to try again.");
                    Console.ReadLine();
                    continue;
            }

            activity.Run();
            log[logKey]++;
            SaveLog(log);

            Console.WriteLine("\nPress Enter to return to the menu.");
            Console.ReadLine();
        }
    }

    private static void ShowLog(Dictionary<string, int> log)
    {
        Console.WriteLine("\nActivity log:");
        foreach (var entry in log)
        {
            Console.WriteLine($"  {entry.Key}: {entry.Value} time(s)");
        }
        Console.WriteLine("\nPress Enter to return to the menu.");
        Console.ReadLine();
    }

    private static Dictionary<string, int> LoadLog()
    {
        var log = new Dictionary<string, int>
        {
            { "Breathing", 0 },
            { "Reflection", 0 },
            { "Listing", 0 },
            { "Visualization", 0 }
        };

        if (!File.Exists(LogFilePath))
        {
            return log;
        }

        foreach (string line in File.ReadAllLines(LogFilePath))
        {
            string[] parts = line.Split('|');
            if (parts.Length == 2)
            {
                string key = parts[0].Trim();
                if (log.ContainsKey(key) && int.TryParse(parts[1].Trim(), out int count) && count >= 0)
                {
                    log[key] = count;
                }
            }
        }

        return log;
    }

    private static void SaveLog(Dictionary<string, int> log)
    {
        var lines = new List<string>();
        foreach (var entry in log)
        {
            lines.Add($"{entry.Key}|{entry.Value}");
        }
        File.WriteAllLines(LogFilePath, lines);
    }
}