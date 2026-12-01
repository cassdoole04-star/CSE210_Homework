using System;
using System.Collections.Generic;
using System.Threading;

public abstract class Activity
{
    protected string _name;
    protected string _description;
    protected int _duration;

    public Activity(string name, string description)
    {
        _name = name;
        _description = description;
    }

    // Shared run flow: starting message -> the activity -> ending message
    public void Run()
    {
        DisplayStartingMessage();
        DoActivity();
        DisplayEndingMessage();
    }

    // Each subclass implements its own activity
    protected abstract void DoActivity();

    private void DisplayStartingMessage()
    {
        Console.Clear();
        Console.WriteLine($"Welcome to the {_name}.\n");
        Console.WriteLine(_description + "\n");
        Console.Write("How long, in seconds, would you like for your session? ");
        _duration = int.Parse(Console.ReadLine());

        Console.WriteLine("\nGet ready...");
        ShowSpinner(3);
    }

    private void DisplayEndingMessage()
    {
        Console.WriteLine("\nWell done!");
        ShowSpinner(3);
        Console.WriteLine($"You have completed another {_duration} seconds of the {_name}.");
        ShowSpinner(3);
    }

    // Animation 1: a rotating spinner for 'seconds' seconds
    protected void ShowSpinner(int seconds)
    {
        DateTime end = DateTime.Now.AddSeconds(seconds);
        string[] frames = { "|", "/", "-", "\\" };
        int i = 0;
        while (DateTime.Now < end)
        {
            Console.Write(frames[i % frames.Length]);
            Thread.Sleep(200);
            Console.Write("\b \b");
            i++;
        }
    }

    // Animation 2: a visible countdown from 'count'
    protected void ShowCountDown(int count)
    {
        for (int i = count; i > 0; i--)
        {
            Console.Write(i);
            Thread.Sleep(1000);
            Console.Write("\b \b");
        }
    }

    // Animation 3: growing/shrinking breath text (used by breathing activity)
    protected void ShowBreath(string message, int seconds)
    {
        int total = seconds * 10;
        for (int i = 1; i <= total; i++)
        {
            Console.Clear();
            int width = (int)Math.Round(10.0 * i / total); // grows, then pause handled by caller
            Console.WriteLine(message.PadLeft(width));
            Thread.Sleep(100);
        }
        Console.Clear();
    }
}
