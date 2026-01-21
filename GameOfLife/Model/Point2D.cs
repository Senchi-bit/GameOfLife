namespace GameOfLife.Model;

public struct Point2D(int x, int y)
{
    public int X { get; set; } = x;
    public int Y { get; set; } = y;
}