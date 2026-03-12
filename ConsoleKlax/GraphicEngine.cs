namespace ConsoleKlax;

internal sealed class GraphicEngine
{
    private const int Width = 10;
    private const int Height = 10;
    private readonly char[,] _frontBuffer = new char[Height, Width]; // FOR NOW GOOD ENOUGH, probably need something more when adding colors
    private readonly char[,] _backBuffer = new char[Height, Width]; // FOR NOW GOOD ENOUGH, probably need something more when adding colors

    public void Render()
    {
        Console.Clear();

        for (int i = 0; i < Height; i++)
        {
            for (int j = 0; j < Width; j++)
            {
                Console.Write(_frontBuffer[i, j]);
            }

            Console.WriteLine();
        }
    }

    // TODO coordinates
    public void Set(char value, Coordinate coordinate)
    {
        _frontBuffer[coordinate.Y, coordinate.X] = value;
    }

    internal record Coordinate
    {
        public Coordinate(int X, int Y)
        {
            if (X is < 0 or >= Width)
            {
                throw new ArgumentOutOfRangeException(nameof(X), "out of buffer");
            }

            if (Y is < 0 or >= Height)
            {
                throw new ArgumentOutOfRangeException(nameof(Y), "out of buffer");
            }

            this.X = X;
            this.Y = Y;
        }

        public int X { get; init; }
        public int Y { get; init; }

        public void Deconstruct(out int X, out int Y)
        {
            X = this.X;
            Y = this.Y;
        }
    }
}
