using System.Text;

namespace TankProject;

public static class Program
{
    public static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        if (Console.IsInputRedirected)
        {
            Console.WriteLine("Эта игра требует интерактивный терминал (клавиатурный ввод).");
            Console.WriteLine("Запусти её напрямую: dotnet run");
            return;
        }

        TrySetTitle("Танки");

        bool cursorHidden = TryHideCursor();
        try
        {
            RunMenuLoop();
        }
        finally
        {
            if (cursorHidden)
            {
                Console.CursorVisible = true;
            }

            Console.ResetColor();
            Console.Clear();
            Console.WriteLine("Спасибо за игру!");
        }
    }

    private static void RunMenuLoop()
    {
        InputReader inputReader = new();
        Renderer renderer = new(GameConfig.MapRows, GameConfig.MapCols);

        while (true)
        {
            ShowTitle();
            if (IsQuitKey(Console.ReadKey(intercept: true).Key))
            {
                return;
            }

            Console.Clear();

            TankGameState state = new(inputReader, renderer);
            Game game = new(state, GameConfig.TickMs);
            game.Run();

            ShowGameOver(state.LevelsCleared);
            if (IsQuitKey(Console.ReadKey(intercept: true).Key))
            {
                return;
            }

            Console.Clear();
        }
    }

    private static bool IsQuitKey(ConsoleKey key) => key is ConsoleKey.Q or ConsoleKey.Escape;

    private static void ShowTitle()
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine();
        Console.WriteLine("   ████████  █████  ███    ██ ██   ██ ██");
        Console.WriteLine("      ██    ██   ██ ████   ██ ██  ██  ██");
        Console.WriteLine("      ██    ███████ ██ ██  ██ █████   ██");
        Console.WriteLine("      ██    ██   ██ ██  ██ ██ ██  ██  ██");
        Console.WriteLine("      ██    ██   ██ ██   ████ ██   ██ ██");
        Console.ResetColor();
        Console.WriteLine();
        Console.WriteLine("   Консольные ТАНКИ — уничтожь всех врагов в лабиринте и иди дальше.");
        Console.WriteLine();
        Console.WriteLine("   Управление: стрелки/WASD — ехать и поворачивать, Space/Enter — стрелять.");
        Console.WriteLine("   Стены: ▓ кирпич (разрушается), ≈ вода (пропускает пули), █ сталь (граница).");
        Console.WriteLine();
        Console.WriteLine("   Нажми любую клавишу чтобы начать,  Q — выход.");
    }

    private static void ShowGameOver(int levelsCleared)
    {
        Console.ResetColor();
        SafeSetCursor(0, GameConfig.MapRows * GameConfig.CellHeight + 3);
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"   ИГРА ОКОНЧЕНА.  Пройдено уровней: {levelsCleared}.");
        Console.ResetColor();
        Console.WriteLine("   Нажми любую клавишу чтобы сыграть снова,  Q — выход.");
    }

    private static bool TryHideCursor()
    {
        try
        {
            Console.CursorVisible = false;
            return true;
        }
        catch
        {
            return false;
        }
    }

    private static void TrySetTitle(string title)
    {
        try
        {
            Console.Title = title;
        }
        catch
        {
        }
    }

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
