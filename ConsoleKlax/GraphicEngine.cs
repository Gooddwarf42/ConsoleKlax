namespace ConsoleKlax;

internal sealed class GraphicEngine
{
    private const int Width = 10;
    private const int Height = 10;
    private readonly Tile[,] _frontBuffer = new Tile[Height, Width]; // FOR NOW GOOD ENOUGH, probably need something more when adding colors
    private readonly Tile[,] _backBuffer = new Tile[Height, Width]; // FOR NOW GOOD ENOUGH, probably need something more when adding colors

    public void Initialize()
    {
        Console.Clear();
        Console.SetCursorPosition(0, 0);
        Console.CursorVisible = false;
    }

    public void Render()
    {
        for (int i = 0; i < Height; i++)
        {
            for (int j = 0; j < Width; j++)
            {
                //if (!_backBuffer[i, j].Equals(_frontBuffer[i, j]))
                if (true)
                {
                    Console.SetCursorPosition(j, i + 1);
                    _frontBuffer[i, j] = _backBuffer[i, j];
                    //Console.ForegroundColor = _frontBuffer[i, j].ForegroundColor;
                    //Console.BackgroundColor = _frontBuffer[i, j].BackgroundColor;
                    //Console.Write(_frontBuffer[i, j].Char);
                    Console.Write(j);
                }
            }
        }
    }

    public void Set(char value, Coordinate coordinate, ConsoleColor background = ConsoleColor.Black, ConsoleColor foreground = ConsoleColor.White)
    {
        _backBuffer[coordinate.Y, coordinate.X] = new Tile()
        {
            Char = value,
            BackgroundColor = background,
            ForegroundColor = foreground,
        };
    }

    internal readonly struct Coordinate
    {
        public Coordinate(int x, int y)
        {
            if (x is < 0 or >= Width)
            {
                throw new ArgumentOutOfRangeException(nameof(x), "out of buffer");
            }

            if (y is < 0 or >= Height)
            {
                throw new ArgumentOutOfRangeException(nameof(y), "out of buffer");
            }

            X = x;
            Y = y;
        }

        public int X { get; }
        public int Y { get; }
    }

    internal readonly struct Tile : IEquatable<Tile>
    {
        public Tile() { }

        public char Char { get; init; } = '.';
        public ConsoleColor ForegroundColor { get; init; } = ConsoleColor.White;
        public ConsoleColor BackgroundColor { get; init; } = ConsoleColor.Black;

        public bool Equals(Tile other)
            => Char == other.Char && ForegroundColor == other.ForegroundColor && BackgroundColor == other.BackgroundColor;

        public override bool Equals(object? obj)
            => obj is Tile other && Equals(other);

        public override int GetHashCode()
            => HashCode.Combine(Char, (int) ForegroundColor, (int) BackgroundColor);
    }
}
