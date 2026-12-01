using System;
using System.Collections.Generic;
using System.IO;

public class GoalManager
{
    private List<Goal> _goals;
    private int _score;

    public GoalManager()
    {
        _goals = new List<Goal>();
        _score = 0;
    }

    public void Start()
    {
        bool running = true;
        while (running)
        {
            DisplayPlayerInfo();
            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Create New Goal");
            Console.WriteLine("  2. List Goals");
            Console.WriteLine("  3. Save Goals");
            Console.WriteLine("  4. Load Goals");
            Console.WriteLine("  5. Record Event");
            Console.WriteLine("  6. Quit");
            Console.Write("Select a choice from the menu: ");

            string choice = Console.ReadLine()?.Trim() ?? "";
            Console.WriteLine();

            switch (choice)
            {
                case "1": CreateGoal(); break;
                case "2": ListGoalDetails(); break;
                case "3": SaveGoals(); break;
                case "4": LoadGoals(); break;
                case "5": RecordEvent(); break;
                case "6": running = false; break;
                default:
                    Console.WriteLine("Invalid choice. Please enter 1-6.");
                    break;
            }
        }
    }

    private int GetLevel() => (_score / 1000) + 1;

    private string GetRankTitle(int level)
    {
        return level switch
        {
            1 => "Novice Seeker",
            2 => "Apprentice",
            3 => "Adventurer",
            4 => "Knight",
            5 => "Master",
            _ => "Grand Legend"
        };
    }

    public void DisplayPlayerInfo()
    {
        int level = GetLevel();
        Console.WriteLine($"\nYou have {_score} points. | Level {level}: {GetRankTitle(level)}\n");
    }

    public void ListGoalDetails()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("No goals created yet.");
            return;
        }

        Console.WriteLine("The goals are:");
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetDetailsString()}");
        }
    }

    public void CreateGoal()
    {
        Console.WriteLine("The types of Goals are:");
        Console.WriteLine("  1. Simple Goal");
        Console.WriteLine("  2. Eternal Goal");
        Console.WriteLine("  3. Checklist Goal");
        Console.WriteLine("  4. Negative Goal (Bad Habit Penalty)");
        Console.Write("Which type of goal would you like to create? ");
        string type = Console.ReadLine()?.Trim() ?? "";

        Console.Write("What is the name of your goal? ");
        string name = Console.ReadLine() ?? "";

        Console.Write("What is a short description of it? ");
        string description = Console.ReadLine() ?? "";

        int points = ReadPositiveInt(
            type == "4"
                ? "How many points should be deducted when this happens? "
                : "What is the amount of points associated with this goal? "
        );

        switch (type)
        {
            case "1":
                _goals.Add(new SimpleGoal(name, description, points));
                break;
            case "2":
                _goals.Add(new EternalGoal(name, description, points));
                break;
            case "3":
                int target = ReadPositiveInt("How many times does this goal need to be accomplished for a bonus? ");
                int bonus = ReadPositiveInt("What is the bonus for accomplishing it that many times? ");
                _goals.Add(new ChecklistGoal(name, description, points, target, bonus));
                break;
            case "4":
                _goals.Add(new NegativeGoal(name, description, points));
                break;
            default:
                Console.WriteLine("Invalid goal type. Goal not created.");
                break;
        }
    }

    public void RecordEvent()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("No goals available to record.");
            return;
        }

        Console.WriteLine("The goals are:");
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"  {i + 1}. {_goals[i].GetShortName()}");
        }

        int index = ReadPositiveInt("Which goal did you accomplish? ") - 1;
        if (index < 0 || index >= _goals.Count)
        {
            Console.WriteLine("Invalid goal selection.");
            return;
        }

        int oldLevel = GetLevel();
        int pointsChange = _goals[index].RecordEvent();
        _score = Math.Max(0, _score + pointsChange);

        if (pointsChange > 0)
        {
            Console.WriteLine($"Congratulations! You have earned {pointsChange} points!");
        }
        else if (pointsChange < 0)
        {
            Console.WriteLine($"Ouch! You lost {-pointsChange} points.");
        }

        int newLevel = GetLevel();
        if (newLevel > oldLevel)
        {
            Console.WriteLine($"LEVEL UP! You are now Level {newLevel}: {GetRankTitle(newLevel)}!");
        }

        Console.WriteLine($"You now have {_score} points.");
    }

    public void SaveGoals()
    {
        Console.Write("What is the filename for the goal file? (default: goals.txt): ");
        string filename = Console.ReadLine()?.Trim() ?? "";
        if (string.IsNullOrEmpty(filename))
        {
            filename = "goals.txt";
        }

        var lines = new List<string> { _score.ToString() };
        foreach (Goal goal in _goals)
        {
            lines.Add(goal.GetStringRepresentation());
        }

        File.WriteAllLines(filename, lines);
        Console.WriteLine($"Goals saved to {filename}.");
    }

    public void LoadGoals()
    {
        Console.Write("What is the filename for the goal file? (default: goals.txt): ");
        string filename = Console.ReadLine()?.Trim() ?? "";
        if (string.IsNullOrEmpty(filename))
        {
            filename = "goals.txt";
        }

        if (!File.Exists(filename))
        {
            Console.WriteLine($"File '{filename}' not found.");
            return;
        }

        string[] lines = File.ReadAllLines(filename);
        if (lines.Length == 0)
        {
            Console.WriteLine("The file is empty.");
            return;
        }

        _goals.Clear();
        int.TryParse(lines[0], out _score);

        for (int i = 1; i < lines.Length; i++)
        {
            string[] typeAndData = lines[i].Split(':', 2);
            if (typeAndData.Length != 2) continue;

            string goalType = typeAndData[0];
            string[] parts = typeAndData[1].Split('|');

            switch (goalType)
            {
                case "SimpleGoal" when parts.Length == 4:
                    _goals.Add(new SimpleGoal(parts[0], parts[1], int.Parse(parts[2]), bool.Parse(parts[3])));
                    break;
                case "EternalGoal" when parts.Length == 3:
                    _goals.Add(new EternalGoal(parts[0], parts[1], int.Parse(parts[2])));
                    break;
                case "ChecklistGoal" when parts.Length == 6:
                    _goals.Add(new ChecklistGoal(parts[0], parts[1], int.Parse(parts[2]), int.Parse(parts[3]), int.Parse(parts[4]), int.Parse(parts[5])));
                    break;
                case "NegativeGoal" when parts.Length == 3:
                    _goals.Add(new NegativeGoal(parts[0], parts[1], int.Parse(parts[2])));
                    break;
            }
        }

        Console.WriteLine($"Goals loaded from {filename}.");
    }

    private int ReadPositiveInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine()?.Trim(), out int value) && value > 0)
            {
                return value;
            }
            Console.WriteLine("Please enter a valid positive whole number.");
        }
    }
}