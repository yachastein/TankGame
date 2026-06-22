namespace TankProject;

public class Game
{
    private readonly GameState _state;
    private readonly int _tickIntervalMs;
    private bool _isRunning;

    public Game(GameState state, int tickIntervalMs)
    {
        _state = state;
        _tickIntervalMs = tickIntervalMs;
    }

    public void Run()
    {
        _isRunning = true;

        while (_isRunning && !_state.IsFinished)
        {
            _state.HandleInput();
            _state.Update();
            _state.Render();
            Thread.Sleep(_tickIntervalMs);
        }
    }

    public void Stop()
    {
        _isRunning = false;
    }
}
