namespace TankProject;

public class Bullet
{
    public Position Position { get; set; }
    public Direction Direction { get; }
    public bool OwnerIsPlayer { get; }
    public bool IsAlive { get; set; } = true;

    private double _stepCooldownMs;

    public Bullet(Position position, Direction direction, bool ownerIsPlayer)
    {
        Position = position;
        Direction = direction;
        OwnerIsPlayer = ownerIsPlayer;
    }

    public bool CanStep => _stepCooldownMs <= 0;

    public void Tick(double dtMs)
    {
        if (_stepCooldownMs > 0)
        {
            _stepCooldownMs -= dtMs;
        }
    }

    public void StartStepCooldown(double ms) => _stepCooldownMs = ms;
}
