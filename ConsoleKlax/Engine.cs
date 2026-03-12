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
    private readonly Random _random = new Random();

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

        if (count % 60 != 0)
        {
            return;
        }

        var coordX = _random.Next(0, GraphicEngine.Width);
        var coordY = _random.Next(0, GraphicEngine.Width);
        var width = _random.Next(1, GraphicEngine.Width - coordX);
        var height = _random.Next(1, GraphicEngine.Height - coordY);

        var color = _random.Next(1, 16);

        _graphicEngine.DrawSolidRectangle(new Coordinate(coordX, coordY), width, height, (ConsoleColor)color);
    }

    private void DrawScreen()
    {
        Console.SetCursorPosition(0, 0); // non molto elegante, devo trovare come farglielo fare al graphic engine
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