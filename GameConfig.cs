namespace TankProject;

public static class GameConfig
{
    public const int MapCols = 15;
    public const int MapRows = 13;

    public const int CellWidth = 4;
    public const int CellHeight = 2;

    public const int TickMs = 50;
    public const int PlayerMoveCooldownMs = 110;
    public const int PlayerShootCooldownMs = 350;
    public const int EnemyActionMinMs = 220;
    public const int EnemyActionMaxMs = 420;
    public const int BulletStepMs = 45;

    public const int BrickMaxHp = 3;

    public const int BaseEnemiesPerLevel = 3;
    public const int EnemyIncrementPerLevel = 2;
    public const int MaxConcurrentEnemies = 4;

    public const int PlayerLives = 3;

    public const int WaterWallsPerLevel = 3;
}
