
class Program
{
    static void Main(string[] args)
    {
        // Extra feature: Achievement levels reward users as they
        // accumulate points, giving them additional motivation
        // to continue completing their goals.
        GoalManager manager = new GoalManager();
        manager.Start();
    }
}
