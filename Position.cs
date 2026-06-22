namespace TankProject;

public readonly record struct Position(int Row, int Col)
{
    public Position Step(Direction dir)
    {
        var (dRow, dCol) = dir.Delta();
        return new Position(Row + dRow, Col + dCol);
    }

    public override string ToString() => $"({Row},{Col})";
}
