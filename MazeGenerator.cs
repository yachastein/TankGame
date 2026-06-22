namespace TankProject;

public static class MazeGenerator
{
    public static GameMap Generate(int cols, int rows, int level, int seed)
    {
        var rng = new Random(seed);
        Cell[,] cells = SolidGrid(rows, cols);

        Carve(1, 1, cells, rng);
        SprinkleWater(cells, rng, level);

        var playerSpawn = new Position(rows - 2, 1);
        List<Position> enemySpawns = TopRoomSpawns(cols);

        return new GameMap(cells, playerSpawn, enemySpawns);
    }

    private static Cell[,] SolidGrid(int rows, int cols)
    {
        var cells = new Cell[rows, cols];
        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                bool border = r == 0 || c == 0 || r == rows - 1 || c == cols - 1;
                cells[r, c] = border ? Cell.Steel : Cell.Brick;
            }
        }

        return cells;
    }

    private static void Carve(int r, int c, Cell[,] cells, Random rng)
    {
        cells[r, c] = Cell.Empty;

        foreach ((int dr, int dc) in ShuffledSteps(rng))
        {
            int nr = r + dr * 2;
            int nc = c + dc * 2;
            if (IsUncarvedRoom(cells, nr, nc))
            {
                cells[r + dr, c + dc] = Cell.Empty;
                Carve(nr, nc, cells, rng);
            }
        }
    }

    private static bool IsUncarvedRoom(Cell[,] cells, int r, int c)
    {
        int rows = cells.GetLength(0);
        int cols = cells.GetLength(1);
        return r > 0 && r < rows - 1 && c > 0 && c < cols - 1 && cells[r, c].Type == CellType.Brick;
    }

    private static (int, int)[] ShuffledSteps(Random rng)
    {
        (int, int)[] steps = [(-1, 0), (1, 0), (0, -1), (0, 1)];
        for (int i = steps.Length - 1; i > 0; i--)
        {
            int j = rng.Next(i + 1);
            (steps[i], steps[j]) = (steps[j], steps[i]);
        }

        return steps;
    }

    private static void SprinkleWater(Cell[,] cells, Random rng, int level)
    {
        int rows = cells.GetLength(0);
        int cols = cells.GetLength(1);
        int count = GameConfig.WaterWallsPerLevel + level / 2;

        for (int i = 0; i < count; i++)
        {
            int r = rng.Next(1, rows - 1);
            int c = rng.Next(1, cols - 1);
            if (cells[r, c].Type == CellType.Brick)
            {
                cells[r, c] = Cell.Water;
            }
        }
    }

    private static List<Position> TopRoomSpawns(int cols)
    {
        var oddCols = new List<int>();
        for (int c = 1; c < cols - 1; c += 2)
        {
            oddCols.Add(c);
        }

        var spawns = new List<Position>();
        int count = Math.Min(GameConfig.MaxConcurrentEnemies, oddCols.Count);
        for (int i = 0; i < count; i++)
        {
            int idx = count == 1 ? 0 : i * (oddCols.Count - 1) / (count - 1);
            var p = new Position(1, oddCols[idx]);
            if (!spawns.Contains(p))
            {
                spawns.Add(p);
            }
        }

        return spawns;
    }
}
