namespace TankProject;

public static class EnemyAi
{
    public static Direction? AimAtPlayer(GameMap map, Position enemy, Position player)
    {
        if (enemy == player)
        {
            return null;
        }

        if (enemy.Row == player.Row)
        {
            Direction dir = player.Col > enemy.Col ? Direction.Right : Direction.Left;
            return PathClear(map, enemy, player, dir) ? dir : null;
        }

        if (enemy.Col == player.Col)
        {
            Direction dir = player.Row > enemy.Row ? Direction.Down : Direction.Up;
            return PathClear(map, enemy, player, dir) ? dir : null;
        }

        return null;
    }

    private static bool PathClear(GameMap map, Position from, Position to, Direction dir)
    {
        Position p = from.Step(dir);
        while (p != to)
        {
            if (!map.InBounds(p) || map.At(p).BlocksBullet)
            {
                return false;
            }

            p = p.Step(dir);
        }

        return true;
    }

    public static Direction RandomDirection(Random rng) => (Direction)rng.Next(4);
}
