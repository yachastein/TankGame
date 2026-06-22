namespace TankProject;

public enum Direction
{
    Up,
    Down,
    Left,
    Right,
}

public static class DirectionExtensions
{
    public static (int dRow, int dCol) Delta(this Direction dir) => dir switch
    {
        Direction.Up => (-1, 0),
        Direction.Down => (1, 0),
        Direction.Left => (0, -1),
        Direction.Right => (0, 1),
        _ => (0, 0),
    };

    public static Direction Opposite(this Direction dir) => dir switch
    {
        Direction.Up => Direction.Down,
        Direction.Down => Direction.Up,
        Direction.Left => Direction.Right,
        Direction.Right => Direction.Left,
        _ => dir,
    };

    public static char Glyph(this Direction dir) => dir switch
    {
        Direction.Up => '▲',
        Direction.Down => '▼',
        Direction.Left => '◄',
        Direction.Right => '►',
        _ => '?',
    };
}
