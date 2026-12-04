
using System;
using System.Collections.Generic;
using System.IO;

public class GoalManager
{
    private List<Goal> _goals = new List<Goal>();
    private int _score = 0;

    public void Start()
    {
        bool running = true;

        while (running)
        {
            Console.WriteLine("\n=== ETERNAL QUEST ===");
            Console.WriteLine($"Your score: {_score}");
            Console.WriteLine($"Achievement Level: {GetAchievementLevel()}");
            Console.WriteLine("1. Create New Goal");
            Console.WriteLine("2. List Goals");
            Console.WriteLine("3. Record Goal Event");
            Console.WriteLine("4. Save Goals");
            Console.WriteLine("5. Load Goals");
            Console.WriteLine("6. Quit");
            Console.Write("Choose an option: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1": CreateGoal(); break;
                case "2": ListGoals(); break;
                case "3": RecordGoal(); break;
                case "4": SaveGoals(); break;
                case "5": LoadGoals(); break;
                case "6": running = false; break;
                default: Console.WriteLine("Invalid choice."); break;
            }
        }

        Console.WriteLine($"Final score: {_score}");
        Console.WriteLine($"Final achievement: {GetAchievementLevel()}");
        Console.WriteLine("Thanks for playing Eternal Quest!");
    }

    private string GetAchievementLevel()
    {
        if (_score >= 2000)
            return "Gold Champion";
        else if (_score >= 1000)
            return "Silver Achiever";
        else if (_score >= 500)
            return "Bronze Achiever";
        else
            return "Beginner";
    }

    private void CreateGoal()
    {
        Console.WriteLine("\nGoal Types:");
        Console.WriteLine("1. Simple Goal");
        Console.WriteLine("2. Eternal Goal");
        Console.WriteLine("3. Checklist Goal");
        Console.Write("Choose a goal type: ");

        string type = Console.ReadLine();

        Console.Write("Enter goal name: ");
        string name = Console.ReadLine();

        Console.Write("Enter goal description: ");
        string description = Console.ReadLine();

        int points = ReadNumber("Enter points: ", 1);

        if (type == "1")
            _goals.Add(new SimpleGoal(name, description, points));
        else if (type == "2")
            _goals.Add(new EternalGoal(name, description, points));
        else if (type == "3")
        {
            int target = ReadNumber("How many times must you complete it? ", 1);
            int bonus = ReadNumber("Enter completion bonus points: ", 0);
            _goals.Add(new ChecklistGoal(name, description, points, target, bonus));
        }
        else
            Console.WriteLine("Invalid goal type.");
    }

    private void ListGoals()
    {
        Console.WriteLine("\nYour Goals:");

        if (_goals.Count == 0)
        {
            Console.WriteLine("No goals created yet.");
            return;
        }

        for (int i = 0; i < _goals.Count; i++)
            Console.WriteLine($"{i + 1}. {_goals[i].GetDetailsString()}");
    }

    private void RecordGoal()
    {
        ListGoals();

        if (_goals.Count == 0)
            return;

        int number = ReadNumber("Which goal did you accomplish? ", 1);

        if (number > _goals.Count)
        {
            Console.WriteLine("Invalid goal number.");
            return;
        }

        int earned = _goals[number - 1].RecordEvent();
        _score += earned;

        Console.WriteLine($"Your new score is {_score}.");
        Console.WriteLine($"Your achievement level: {GetAchievementLevel()}");
    }

    private void SaveGoals()
    {
        using (StreamWriter writer = new StreamWriter("goals.txt"))
        {
            writer.WriteLine(_score);

            foreach (Goal goal in _goals)
                writer.WriteLine(goal.GetStringRepresentation());
        }

        Console.WriteLine("Goals and score saved successfully!");
    }

    private void LoadGoals()
    {
        if (!File.Exists("goals.txt"))
        {
            Console.WriteLine("No saved goals file found.");
            return;
        }

        _goals.Clear();

        string[] lines = File.ReadAllLines("goals.txt");
        _score = int.Parse(lines[0]);

        for (int i = 1; i < lines.Length; i++)
        {
            string[] parts = lines[i].Split('|');

            switch (parts[0])
            {
                case "SimpleGoal":
                    SimpleGoal simple = new SimpleGoal(
                        parts[1], parts[2], int.Parse(parts[3]));

                    if (bool.Parse(parts[4]))
                        simple.RecordEvent();

                    _goals.Add(simple);
                    break;

                case "EternalGoal":
                    _goals.Add(new EternalGoal(
                        parts[1], parts[2], int.Parse(parts[3])));
                    break;

                case "ChecklistGoal":
                    ChecklistGoal checklist = new ChecklistGoal(
                        parts[1], parts[2], int.Parse(parts[3]),
                        int.Parse(parts[4]), int.Parse(parts[6]));

                    int completed = int.Parse(parts[5]);

                    for (int j = 0; j < completed; j++)
                        checklist.RecordEvent();

                    _goals.Add(checklist);
                    break;
            }
        }

        Console.WriteLine("Goals and score loaded successfully!");
        Console.WriteLine($"Achievement level: {GetAchievementLevel()}");
    }

    private int ReadNumber(string message, int minimum)
    {
        int number;

        while (true)
        {
            Console.Write(message);

            if (int.TryParse(Console.ReadLine(), out number)
                && number >= minimum)
                return number;

            Console.WriteLine($"Please enter a number of at least {minimum}.");
        }
    }
}
