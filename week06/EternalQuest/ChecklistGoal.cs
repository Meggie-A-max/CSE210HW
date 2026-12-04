
public class ChecklistGoal : Goal
{
    private int _targetCount;
    private int _amountCompleted;
    private int _bonus;

    public ChecklistGoal(string name, string description, int points,
        int targetCount, int bonus)
        : base(name, description, points)
    {
        _targetCount = targetCount;
        _amountCompleted = 0;
        _bonus = bonus;
    }

    public override int RecordEvent()
    {
        if (IsComplete())
        {
            System.Console.WriteLine("This checklist goal is already complete.");
            return 0;
        }

        _amountCompleted++;

        int earnedPoints = GetPoints();

        if (IsComplete())
        {
            earnedPoints += _bonus;
            System.Console.WriteLine($"Goal completed! You earned {_bonus} bonus points!");
        }

        System.Console.WriteLine($"You earned {earnedPoints} points!");
        return earnedPoints;
    }

    public override bool IsComplete()
    {
        return _amountCompleted >= _targetCount;
    }

    public override string GetDetailsString()
    {
        string status = IsComplete() ? "X" : " ";
        return $"[{status}] {GetName()} ({GetDescription()}) -- Completed {_amountCompleted}/{_targetCount} times";
    }

    public override string GetStringRepresentation()
    {
        return $"ChecklistGoal|{GetName()}|{GetDescription()}|{GetPoints()}|{_targetCount}|{_amountCompleted}|{_bonus}";
    }
}
