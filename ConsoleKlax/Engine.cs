using System.Diagnostics;

namespace ConsoleKlax;

internal sealed class Engine
{
    // Some placeholderThings
    private int count = 0;
    private const long FrameTicks = TimeSpan.TicksPerSecond / 60;
    private readonly Stopwatch timer = new();

    public void Run()
    {
        while (true)
        {
            timer.Restart();

            PerformLogic();
            DrawScreen();

            WasteTime(timer);

            if (count > 600)
            {
                break;
            }
        }
    }

    private void PerformLogic()
    {
        count++;
    }

    private void DrawScreen()
    {
        Console.WriteLine($"frame {count}");
    }

    private void WasteTime(Stopwatch stopwatch)
    {
        var remainingTicks = FrameTicks - stopwatch.ElapsedTicks;

        if (remainingTicks >= 0)
        {
            Thread.Sleep(TimeSpan.FromTicks(remainingTicks));
            return;
        }

        // This mimics lag frames if logic overruns the time we have, kinda like NES does.
        Thread.Sleep(TimeSpan.FromTicks((remainingTicks % FrameTicks) + FrameTicks));
    }
}
