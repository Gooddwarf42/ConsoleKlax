namespace ConsoleKlax;

internal sealed class GraphicEngine
{
    private const int Width = 10;
    private const int Height = 10;
    private char[,] _frontBuffer = new char[Height, Width]; // FOR NOW GOOD ENOUGH, probably need something more when adding colors
    private char[,] _backBuffer = new char[Height, Width]; // FOR NOW GOOD ENOUGH, probably need something more when adding colors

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
                if (_backBuffer[i, j] != _frontBuffer[i, j])
                {
                    Console.SetCursorPosition(j, i + 1);
                    _frontBuffer[i, j] = _backBuffer[i, j];
                    Console.Write(_frontBuffer[i, j]);
                }
            }
        }
    }

    // TODO coordinates
    public void Set(char value, Coordinate coordinate)
    {
        _backBuffer[coordinate.Y, coordinate.X] = value;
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
}
