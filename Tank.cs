namespace TankProject;

public class Tank
{
    public Position Position { get; set; }
    public Direction Facing { get; set; }
    public bool IsAlive { get; set; } = true;

    protected double MoveCooldownMs;
    protected double ShootCooldownMs;

    public Tank(Position position, Direction facing)
    {
        Position = position;
        Facing = facing;
    }

    public bool CanMove => MoveCooldownMs <= 0;
    public bool CanShoot => ShootCooldownMs <= 0;

    public Position MuzzleCell => Position.Step(Facing);

    public virtual void Tick(double dtMs)
    {
        if (MoveCooldownMs > 0)
        {
            MoveCooldownMs -= dtMs;
        }

        if (ShootCooldownMs > 0)
        {
            ShootCooldownMs -= dtMs;
        }
    }

    public void StartMoveCooldown(double ms) => MoveCooldownMs = ms;

    public void StartShootCooldown(double ms) => ShootCooldownMs = ms;
}
