namespace ConsoleKlax.Graphics;

internal sealed class GraphicEngine
{
    public const int Width = 20;
    public const int Height = 20;

    private readonly Tile[,] _frontBuffer = new Tile[Height, Width]; // FOR NOW GOOD ENOUGH, probably need something more when adding colors

    private readonly Tile[,] _backBuffer = new Tile[Height, Width]; // FOR NOW GOOD ENOUGH, probably need something more when adding colors

    public static void Initialize()
    {
        Console.Clear();
        Console.SetCursorPosition(0, 0);
        Console.CursorVisible = false;
    }

    public static void RestoreConsole()
    {
        Console.CursorVisible = true;
        Console.BackgroundColor = ConsoleColor.Black;
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine();
    }

    public void Render()
    {
        for (int i = 0; i < Height; i++)
        {
            for (int j = 0; j < Width; j++)
            {
                if (_backBuffer[i, j].Equals(_frontBuffer[i, j]))
                {
                    continue;
                }

                WriteTile(j, i);
            }
        }
    }


    public void Set(char value, Coordinate coordinate, ConsoleColor background = ConsoleColor.White, ConsoleColor foreground = ConsoleColor.Black)
    {
        _backBuffer[coordinate.Y, coordinate.X].Char = value;
        _backBuffer[coordinate.Y, coordinate.X].BackgroundColor = background;
        _backBuffer[coordinate.Y, coordinate.X].ForegroundColor = foreground;
    }

    public void DrawSolidRectangle(Coordinate coordinate, int width, int height, ConsoleColor color)
    {
        for (int i = 0; i < height; i++)
        {
            for (int j = 0; j < width; j++)
            {
                Set(' ', new Coordinate(coordinate.X + j, coordinate.Y +  i), color);
            }
        }
    }

    private void WriteTile(int left, int top)
    {
        Console.SetCursorPosition(left, top + 1);
        _frontBuffer[top, left] = _backBuffer[top, left];

        if (Console.ForegroundColor != _frontBuffer[top, left].ForegroundColor)
        {
            Console.ForegroundColor = _frontBuffer[top, left].ForegroundColor;
        }

        if (Console.BackgroundColor != _frontBuffer[top, left].BackgroundColor)
        {
            Console.BackgroundColor = _frontBuffer[top, left].BackgroundColor;
        }

        Console.Write(_frontBuffer[top, left].Char);
    }
}

internal readonly struct Coordinate
{
    public Coordinate(int x, int y)
    {
        if (x is < 0 or >= GraphicEngine.Width)
        {
            throw new ArgumentOutOfRangeException(nameof(x), "out of buffer");
        }

        if (y is < 0 or >= GraphicEngine.Height)
        {
            throw new ArgumentOutOfRangeException(nameof(y), "out of buffer");
        }

        X = x;
        Y = y;
    }

    public int X { get; }
    public int Y { get; }
}

internal struct Tile : IEquatable<Tile>
{
    public Tile()
    {
    }

    public char Char { get; set; } = '.';

    public ConsoleColor ForegroundColor { get; set; } = ConsoleColor.White;

    public ConsoleColor BackgroundColor { get; set; } = ConsoleColor.Black;

    public bool Equals(Tile other)
        => Char == other.Char 
           && ForegroundColor == other.ForegroundColor 
           && BackgroundColor == other.BackgroundColor;

    public override bool Equals(object? obj)
        => obj is Tile other && Equals(other);

    public override int GetHashCode()
        => HashCode.Combine(Char, (int)ForegroundColor, (int)BackgroundColor);
}