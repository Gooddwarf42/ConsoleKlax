namespace ConsoleKlax;

internal sealed class GraphicEngine
{
    private const int width = 10;
    private const int height = 10;
    private char[,] buffer = new char[height, width]; // FOR NOW GOOD ENOUGH, probably need something more when adding colors

    public void Render()
    {
        Console.Clear();

        for (int i = 0; i < height; i++)
        {
            for (int j = 0; j < width; j++)
            {
                Console.Write(buffer[i, j]);
            }

            Console.WriteLine();
        }
    }

    // TODO coordinates
    public void Set(char value, int x, int y)
    {
        buffer[y, x] = value;
    }
}
