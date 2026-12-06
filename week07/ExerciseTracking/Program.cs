
using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        Running running = new Running(
            new DateTime(2026, 12, 1), 30, 3.0);

        Cycling cycling = new Cycling(
            new DateTime(2026, 12, 2), 45, 15.0);

        Swimming swimming = new Swimming(
            new DateTime(2026, 12, 3), 40, 40);

        List<Activity> activities = new List<Activity>();

        activities.Add(running);
        activities.Add(cycling);
        activities.Add(swimming);

        foreach (Activity activity in activities)
        {
            Console.WriteLine(activity.GetSummary());
        }
    }
}
