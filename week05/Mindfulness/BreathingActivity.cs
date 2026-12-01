using System;

public class BreathingActivity : Activity
{
    public BreathingActivity()
        : base("Breathing Activity",
            "This activity will help you relax by walking you through breathing in and out slowly. " +
            "Clear your mind and focus on your breathing.")
    { }

    protected override void DoActivity()
    {
        int elapsed = 0;
        while (elapsed < _duration)
        {
            // Breathe in for 4 seconds, out for 6
            Console.WriteLine("Breathe in...");
            ShowCountDown(4);
            Console.WriteLine("Breathe out...");
            ShowCountDown(6);
            elapsed += 10;
        }
    }
}
