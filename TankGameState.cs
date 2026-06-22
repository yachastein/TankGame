namespace TankProject;

public class TankGameState : GameState
{
    private readonly Renderer _renderer;
    private readonly Random _rng = new();

    private World _world = null!;
    private InputCommand _command = InputCommand.None;

    private int _level;
    private int _lives = GameConfig.PlayerLives;
    private int _total;
    private int _spawned;
    private int _killed;
    private int _spawnCursor;
    private bool _paused;

    public int LevelsCleared { get; private set; }

    public TankGameState(InputReader inputReader, Renderer renderer) : base(inputReader)
    {
        _renderer = renderer;
        StartLevel(1);
    }

    public override void HandleInput()
    {
        _command = InputReader.ReadCommand();

        if (_command.Quit)
        {
            IsFinished = true;
            return;
        }

        if (_command.Pause)
        {
            _paused = !_paused;
        }
    }

    public override void Update()
    {
        if (IsFinished || _paused)
        {
            return;
        }

        FillSpawnQueue();
        _world.Update(_command, GameConfig.TickMs);
        _killed += _world.EnemiesKilledThisStep;

        if (_world.PlayerWasHit)
        {
            _lives--;
            if (_lives <= 0)
            {
                IsFinished = true;
                return;
            }

            RespawnPlayer();
        }

        if (_killed >= _total && _world.EnemiesAlive == 0)
        {
            LevelsCleared++;
            StartLevel(_level + 1);
        }
    }

    public override void Render()
    {
        if (_paused)
        {
            _renderer.DrawMessage("ПАУЗА", "Нажми P чтобы продолжить");
            return;
        }

        _renderer.Draw(_world, _level, _lives, _total - _killed);
    }

    private void StartLevel(int level)
    {
        _level = level;
        GameMap map = MazeGenerator.Generate(GameConfig.MapCols, GameConfig.MapRows, level, _rng.Next());
        _world = new World(map, _rng);

        _total = GameConfig.BaseEnemiesPerLevel + (level - 1) * GameConfig.EnemyIncrementPerLevel;
        _spawned = 0;
        _killed = 0;
        _spawnCursor = 0;
    }

    private void FillSpawnQueue()
    {
        IReadOnlyList<Position> spots = _world.Map.EnemySpawns;
        int tried = 0;
        while (_spawned < _total && _world.EnemiesAlive < GameConfig.MaxConcurrentEnemies && tried < spots.Count)
        {
            Position spot = spots[_spawnCursor % spots.Count];
            _spawnCursor++;
            tried++;

            if (IsSpawnFree(spot))
            {
                _world.SpawnEnemy(spot);
                _spawned++;
                tried = 0;
            }
        }
    }

    private bool IsSpawnFree(Position spot)
    {
        if (!_world.Map.CanEnter(spot))
        {
            return false;
        }

        if (_world.Player.IsAlive && _world.Player.Position == spot)
        {
            return false;
        }

        foreach (EnemyTank e in _world.Enemies)
        {
            if (e.IsAlive && e.Position == spot)
            {
                return false;
            }
        }

        return true;
    }

    private void RespawnPlayer()
    {
        _world.Player.IsAlive = true;
        _world.Player.Position = _world.Map.PlayerSpawn;
        _world.Player.Facing = Direction.Up;
    }
}
