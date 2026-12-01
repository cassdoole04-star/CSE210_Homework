using System;
using System.Collections.Generic;

public class VisualizationActivity : Activity
{
    private List<string> _scenes;

    public VisualizationActivity()
        : base("Visualization Activity",
            "This activity will help you relax by guiding you through a peaceful mental scene. " +
            "Close your eyes and picture each detail as it is described.")
    {
        _scenes = new List<string>
        {
            "Imagine a quiet forest with sunlight filtering through the trees.",
            "Picture yourself on a calm beach as waves gently roll in.",
            "See a soft meadow at sunset, with warm colors across the sky.",
            "Imagine floating slowly on a still lake under a clear blue sky."
        };
    }

    protected override void DoActivity()
    {
        string scene = _scenes[new Random().Next(_scenes.Count)];
        Console.WriteLine("\n" + scene);
        Console.WriteLine("\nTake a slow breath in, and as you breathe out, let your shoulders drop then do it again.");

        int elapsed = 0;
        while (elapsed < _duration)
        {
            Console.WriteLine("\nBreathe in...");
            ShowBreath("in", 4);
            Console.WriteLine("Breathe out...");
            ShowBreath("out", 6);
            elapsed += 10;
        }
    }
}
