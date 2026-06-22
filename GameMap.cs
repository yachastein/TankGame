namespace TankProject;

public class GameMap
{
    private readonly Cell[,] _cells;

    public int Rows { get; }
    public int Cols { get; }

    public Position PlayerSpawn { get; }

    public IReadOnlyList<Position> EnemySpawns { get; }

    public GameMap(Cell[,] cells, Position playerSpawn, IReadOnlyList<Position> enemySpawns)
    {
        _cells = cells;
        Rows = cells.GetLength(0);
        Cols = cells.GetLength(1);
        PlayerSpawn = playerSpawn;
        EnemySpawns = enemySpawns;
    }

    public bool InBounds(Position p) => p.Row >= 0 && p.Row < Rows && p.Col >= 0 && p.Col < Cols;

    public Cell At(Position p) => _cells[p.Row, p.Col];

    public bool CanEnter(Position p) => InBounds(p) && _cells[p.Row, p.Col].IsPassable;

    public bool BlocksBullet(Position p) => !InBounds(p) || _cells[p.Row, p.Col].BlocksBullet;

    public bool DamageCell(Position p)
    {
        if (!InBounds(p))
        {
            return false;
        }

        Cell before = _cells[p.Row, p.Col];
        if (before.Type != CellType.Brick)
        {
            return false;
        }

        _cells[p.Row, p.Col] = before.Damaged();
        return true;
    }
}
