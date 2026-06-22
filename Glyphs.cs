namespace TankProject;

public static class Glyphs
{
    public const ConsoleColor PlayerColor = ConsoleColor.Green;
    public const ConsoleColor EnemyColor = ConsoleColor.White;
    public const ConsoleColor BulletColor = ConsoleColor.Yellow;

    public static (char ch, ConsoleColor color) ForCell(Cell cell) => cell.Type switch
    {
        CellType.Empty => (' ', ConsoleColor.Black),
        CellType.Steel => ('█', ConsoleColor.DarkRed),
        CellType.Water => ('█', ConsoleColor.Blue),
        CellType.Brick => cell.Hp switch
        {
            >= 3 => ('█', ConsoleColor.DarkRed),
            2 => ('▓', ConsoleColor.DarkRed),
            _ => ('░', ConsoleColor.DarkRed),
        },
        _ => (' ', ConsoleColor.Black),
    };

    public static string[] TankSprite(Direction facing) => facing switch
    {
        Direction.Up => ["╔▲╗ ", "╚═╝ "],
        Direction.Down => ["╔═╗ ", "╚▼╝ "],
        Direction.Left => [" ╔═╗", "◄╚═╝"],
        Direction.Right => ["╔═╗►", "╚═╝ "],
        _ => ["    ", "    "],
    };

    public static string[] BulletSprite() => [" ●  ", "    "];
}
