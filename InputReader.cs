namespace TankProject;

public readonly record struct InputCommand(Direction? Move, bool Shoot, bool Quit, bool Pause)
{
    public static InputCommand None => new(null, false, false, false);
}

public class InputReader
{
    public InputCommand ReadCommand()
    {
        Direction? move = null;
        bool shoot = false, quit = false, pause = false;

        while (Console.KeyAvailable)
        {
            ConsoleKey key = Console.ReadKey(intercept: true).Key;
            switch (key)
            {
                case ConsoleKey.UpArrow or ConsoleKey.W:
                    move = Direction.Up;
                    break;
                case ConsoleKey.DownArrow or ConsoleKey.S:
                    move = Direction.Down;
                    break;
                case ConsoleKey.LeftArrow or ConsoleKey.A:
                    move = Direction.Left;
                    break;
                case ConsoleKey.RightArrow or ConsoleKey.D:
                    move = Direction.Right;
                    break;
                case ConsoleKey.Spacebar or ConsoleKey.Enter:
                    shoot = true;
                    break;
                case ConsoleKey.Escape or ConsoleKey.Q:
                    quit = true;
                    break;
                case ConsoleKey.P:
                    pause = true;
                    break;
            }
        }

        return new InputCommand(move, shoot, quit, pause);
    }
}
