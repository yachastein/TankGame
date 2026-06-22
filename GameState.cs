namespace TankProject;

public abstract class GameState
{
    protected InputReader InputReader { get; }

    protected GameState(InputReader inputReader)
    {
        InputReader = inputReader;
    }

    public bool IsFinished { get; protected set; }

    public abstract void HandleInput();

    public abstract void Update();

    public abstract void Render();
}
