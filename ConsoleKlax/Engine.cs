using System.Diagnostics;
using ConsoleKlax.Graphics;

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
        GraphicEngine.Initialize();

        while (true)
        {
            if (count >= 600)
            {
                break;
            }
            
            _timer.Restart();

            PerformLogic();
            DrawScreen();

            WasteTime(_timer);
        }
        
        GraphicEngine.RestoreConsole();
    }

    private void PerformLogic()
    {
        count++;

        for (int i = 0; i < 10; i++)
        {
            for (int j = 0; j < 10; j++)
            {
                var gigi = i + j + (count / 60);

                var value = gigi % 2 == 0
                    ? '@'
                    : '#';

                //value = (char)(65 + j);
                

                var background = (ConsoleColor) ((i + (count / 60)) % 16);
                _graphicEngine.Set(value, new Coordinate(j, i), background, (ConsoleColor)((int)(background + 5) % 16));
            }
        }
    }

    private void DrawScreen()
    {
        Console.SetCursorPosition(0,0); // non molto elegante, devo trovare come farglielo fare al graphic engine
        Console.BackgroundColor = ConsoleColor.Black; // non molto elegante, devo trovare come farglielo fare al graphic engine
        Console.ForegroundColor = ConsoleColor.White; // non molto elegante, devo trovare come farglielo fare al graphic engine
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
