using System.Diagnostics;

namespace ConsoleKlax;

internal sealed class Engine
{
    // Some placeholderThings
    private int count = 0;
    private const long FrameTicks = TimeSpan.TicksPerSecond / 60;
    private readonly Stopwatch _timer = new();
    private readonly GraphicEngine _graphicEngine = new();

    public void Run()
    {
        while (true)
        {
            _timer.Restart();

            PerformLogic();
            DrawScreen();

            WasteTime(_timer);

            if (count > 600)
            {
                break;
            }
        }
    }

    private void PerformLogic()
    {
        count++;

        for (int i = 0; i < 5; i++)
        {
            for (int j = 0; j < 10; j++)
            {
                var gigi = i + j + (count / 60);

                var value = gigi % 2 == 0
                    ? '@'
                    : '#';

                _graphicEngine.Set(value, new GraphicEngine.Coordinate(i, j));
            }
        }
    }

    private void DrawScreen()
    {
        _graphicEngine.Render();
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
