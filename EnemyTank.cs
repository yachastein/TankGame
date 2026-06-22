namespace TankProject;

public class EnemyTank : Tank
{
    private double _actionCooldownMs;

    public EnemyTank(Position position, Direction facing) : base(position, facing)
    {
    }

    public bool CanAct => _actionCooldownMs <= 0;

    public override void Tick(double dtMs)
    {
        base.Tick(dtMs);
        if (_actionCooldownMs > 0)
        {
            _actionCooldownMs -= dtMs;
        }
    }

    public void StartActionCooldown(double ms) => _actionCooldownMs = ms;
}
