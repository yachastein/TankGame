using System.Text;

namespace TankProject;

public class Renderer
{
    private readonly int _gridRows;
    private readonly int _gridCols;
    private readonly int _height;
    private readonly int _width;

    private readonly char[,] _chars;
    private readonly ConsoleColor[,] _colors;

    public Renderer(int gridRows, int gridCols)
    {
        _gridRows = gridRows;
        _gridCols = gridCols;
        _height = gridRows * GameConfig.CellHeight;
        _width = gridCols * GameConfig.CellWidth;
        _chars = new char[_height, _width];
        _colors = new ConsoleColor[_height, _width];
    }

    public void Draw(World world, int level, int lives, int enemiesLeft)
    {
        ComposeTerrain(world);
        foreach (EnemyTank e in world.Enemies)
        {
            if (e.IsAlive)
            {
                DrawSprite(e.Position, Glyphs.TankSprite(e.Facing), Glyphs.EnemyColor);
            }
        }

        if (world.Player.IsAlive)
        {
            DrawSprite(world.Player.Position, Glyphs.TankSprite(world.Player.Facing), Glyphs.PlayerColor);
        }

        foreach (Bullet b in world.Bullets)
        {
            if (b.IsAlive)
            {
                DrawSprite(b.Position, Glyphs.BulletSprite(), Glyphs.BulletColor);
            }
        }

        Flush();
        DrawHud(level, lives, enemiesLeft);
    }

    public void DrawMessage(string title, string subtitle)
    {
        SafeSetCursor(0, _height + 1);
        Console.ForegroundColor = ConsoleColor.White;
        Console.Write(Pad($"  {title} — {subtitle}"));
    }

    private void ComposeTerrain(World world)
    {
        for (int r = 0; r < _gridRows; r++)
        {
            for (int c = 0; c < _gridCols; c++)
            {
                var p = new Position(r, c);
                FillCell(p, Glyphs.ForCell(world.Map.At(p)));
            }
        }
    }

    private void FillCell(Position p, (char ch, ConsoleColor color) glyph)
    {
        int top = p.Row * GameConfig.CellHeight;
        int left = p.Col * GameConfig.CellWidth;
        for (int y = 0; y < GameConfig.CellHeight; y++)
        {
            for (int x = 0; x < GameConfig.CellWidth; x++)
            {
                _chars[top + y, left + x] = glyph.ch;
                _colors[top + y, left + x] = glyph.color;
            }
        }
    }

    private void DrawSprite(Position p, string[] rows, ConsoleColor color)
    {
        int top = p.Row * GameConfig.CellHeight;
        int left = p.Col * GameConfig.CellWidth;
        for (int y = 0; y < rows.Length && y < GameConfig.CellHeight; y++)
        {
            string row = rows[y];
            for (int x = 0; x < row.Length && x < GameConfig.CellWidth; x++)
            {
                char ch = row[x];
                if (ch == ' ')
                {
                    continue;
                }

                _chars[top + y, left + x] = ch;
                _colors[top + y, left + x] = color;
            }
        }
    }

    private void Flush()
    {
        var sb = new StringBuilder(_width);
        for (int y = 0; y < _height; y++)
        {
            SafeSetCursor(0, y);
            int x = 0;
            while (x < _width)
            {
                ConsoleColor color = _colors[y, x];
                sb.Clear();
                while (x < _width && _colors[y, x] == color)
                {
                    sb.Append(_chars[y, x]);
                    x++;
                }

                Console.ForegroundColor = color;
                Console.Write(sb.ToString());
            }
        }
    }

    private void DrawHud(int level, int lives, int enemiesLeft)
    {
        SafeSetCursor(0, _height);
        Console.ForegroundColor = ConsoleColor.White;
        Console.Write(Pad($" Уровень {level}   Жизни {lives}   Врагов осталось {enemiesLeft}"));

        SafeSetCursor(0, _height + 1);
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.Write(Pad(" Стрелки/WASD — движение,  Space/Enter — огонь,  P — пауза,  Q — выход"));
    }

    private string Pad(string text) => text.Length >= _width ? text[.._width] : text.PadRight(_width);

    private static void SafeSetCursor(int left, int top)
    {
        try
        {
            Console.SetCursorPosition(left, top);
        }
        catch (ArgumentOutOfRangeException)
        {
        }
    }
}
