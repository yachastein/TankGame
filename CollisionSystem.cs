namespace TankProject;

public enum BulletTerrain
{
    Pass,
    Blocked,
    Brick,
}

public static class CollisionSystem
{
    public static BulletTerrain ClassifyTerrain(GameMap map, Position p)
    {
        if (!map.InBounds(p))
        {
            return BulletTerrain.Blocked;
        }

        return map.At(p).Type switch
        {
            CellType.Brick => BulletTerrain.Brick,
            CellType.Steel => BulletTerrain.Blocked,
            _ => BulletTerrain.Pass,
        };
    }
}
