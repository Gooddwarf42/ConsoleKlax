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
        _graphicEngine.Initialize();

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

                var background = (ConsoleColor) (i % 16);
                _graphicEngine.Set(value, new GraphicEngine.Coordinate(i, j), background);
            }
        }
    }

    private void DrawScreen()
    {
        Console.SetCursorPosition(0,0); // non molto elegante, devo trovare come farglielo fare al graphic engine
        Console.WriteLine($"frame {count}");
        _graphicEngine.Render();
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
