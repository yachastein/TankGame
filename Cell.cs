namespace TankProject;

public readonly record struct Cell(CellType Type, int Hp)
{
    public static Cell Empty => new(CellType.Empty, 0);
    public static Cell Water => new(CellType.Water, 0);
    public static Cell Steel => new(CellType.Steel, 0);
    public static Cell Brick => new(CellType.Brick, GameConfig.BrickMaxHp);

    public bool IsPassable => Type == CellType.Empty;

    public bool BlocksBullet => Type == CellType.Brick || Type == CellType.Steel;

    public Cell Damaged()
    {
        if (Type != CellType.Brick)
        {
            return this;
        }

        int hp = Hp - 1;
        return hp <= 0 ? Empty : this with { Hp = hp };
    }
}
