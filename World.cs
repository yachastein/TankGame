namespace TankProject;

public class World
{
    private readonly Random _rng;

    public GameMap Map { get; }
    public Tank Player { get; }
    public List<EnemyTank> Enemies { get; } = new();
    public List<Bullet> Bullets { get; } = new();

    public bool PlayerWasHit { get; private set; }

    public int EnemiesKilledThisStep { get; private set; }

    public int EnemiesAlive => Enemies.Count;

    public World(GameMap map, Random rng)
    {
        Map = map;
        _rng = rng;
        Player = new Tank(map.PlayerSpawn, Direction.Up);
    }

    public void SpawnEnemy(Position position) =>
        Enemies.Add(new EnemyTank(position, Direction.Down));

    public void Update(InputCommand input, double dtMs)
    {
        PlayerWasHit = false;
        EnemiesKilledThisStep = 0;

        Player.Tick(dtMs);
        foreach (EnemyTank e in Enemies)
        {
            e.Tick(dtMs);
        }

        foreach (Bullet b in Bullets)
        {
            b.Tick(dtMs);
        }

        HandlePlayerInput(input);
        UpdateEnemies();
        UpdateBullets();

        Enemies.RemoveAll(e => !e.IsAlive);
        Bullets.RemoveAll(b => !b.IsAlive);
    }

    private void HandlePlayerInput(InputCommand input)
    {
        if (!Player.IsAlive)
        {
            return;
        }

        if (input.Move is Direction dir)
        {
            Player.Facing = dir;
            if (Player.CanMove)
            {
                Position target = Player.Position.Step(dir);
                if (Map.CanEnter(target) && !IsOccupied(target, Player))
                {
                    Player.Position = target;
                }

                Player.StartMoveCooldown(GameConfig.PlayerMoveCooldownMs);
            }
        }

        if (input.Shoot && Player.CanShoot)
        {
            Fire(Player, ownerIsPlayer: true);
            Player.StartShootCooldown(GameConfig.PlayerShootCooldownMs);
        }
    }

    private void UpdateEnemies()
    {
        foreach (EnemyTank e in Enemies)
        {
            if (!e.IsAlive || !e.CanAct)
            {
                continue;
            }

            Direction? aim = EnemyAi.AimAtPlayer(Map, e.Position, Player.Position);
            if (aim is Direction shootDir)
            {
                e.Facing = shootDir;
                Fire(e, ownerIsPlayer: false);
            }
            else
            {
                Wander(e);
            }

            e.StartActionCooldown(_rng.Next(GameConfig.EnemyActionMinMs, GameConfig.EnemyActionMaxMs));
        }
    }

    private void Wander(EnemyTank e)
    {
        if (_rng.Next(100) < 30)
        {
            e.Facing = EnemyAi.RandomDirection(_rng);
        }

        Position target = e.Position.Step(e.Facing);
        if (Map.CanEnter(target) && !IsOccupied(target, e))
        {
            e.Position = target;
        }
        else
        {
            e.Facing = EnemyAi.RandomDirection(_rng);
        }

        if (_rng.Next(100) < 10)
        {
            Fire(e, ownerIsPlayer: false);
        }
    }

    private void UpdateBullets()
    {
        foreach (Bullet b in Bullets)
        {
            if (!b.IsAlive || !b.CanStep)
            {
                continue;
            }

            b.Position = b.Position.Step(b.Direction);
            ResolveBullet(b);
            b.StartStepCooldown(GameConfig.BulletStepMs);
        }

        ResolveBulletCrossfire();
    }

    private void ResolveBullet(Bullet b)
    {
        if (!Map.InBounds(b.Position))
        {
            b.IsAlive = false;
            return;
        }

        Tank? target = TankAt(b.Position);
        if (target is not null && IsHostile(b, target))
        {
            target.IsAlive = false;
            b.IsAlive = false;
            if (target == Player)
            {
                PlayerWasHit = true;
            }
            else
            {
                EnemiesKilledThisStep++;
            }

            return;
        }

        switch (CollisionSystem.ClassifyTerrain(Map, b.Position))
        {
            case BulletTerrain.Brick:
                Map.DamageCell(b.Position);
                b.IsAlive = false;
                break;
            case BulletTerrain.Blocked:
                b.IsAlive = false;
                break;
            case BulletTerrain.Pass:
                break;
        }
    }

    private void ResolveBulletCrossfire()
    {
        for (int i = 0; i < Bullets.Count; i++)
        {
            if (!Bullets[i].IsAlive)
            {
                continue;
            }

            for (int j = i + 1; j < Bullets.Count; j++)
            {
                if (Bullets[j].IsAlive && Bullets[i].Position == Bullets[j].Position)
                {
                    Bullets[i].IsAlive = false;
                    Bullets[j].IsAlive = false;
                    break;
                }
            }
        }
    }

    private void Fire(Tank tank, bool ownerIsPlayer)
    {
        var bullet = new Bullet(tank.MuzzleCell, tank.Facing, ownerIsPlayer);
        ResolveBullet(bullet);
        if (bullet.IsAlive)
        {
            Bullets.Add(bullet);
        }
    }

    private static bool IsHostile(Bullet b, Tank target) =>
        b.OwnerIsPlayer ? target is EnemyTank : target is not EnemyTank;

    private Tank? TankAt(Position p)
    {
        if (Player.IsAlive && Player.Position == p)
        {
            return Player;
        }

        foreach (EnemyTank e in Enemies)
        {
            if (e.IsAlive && e.Position == p)
            {
                return e;
            }
        }

        return null;
    }

    private bool IsOccupied(Position p, Tank exclude)
    {
        if (Player != exclude && Player.IsAlive && Player.Position == p)
        {
            return true;
        }

        foreach (EnemyTank e in Enemies)
        {
            if (e != exclude && e.IsAlive && e.Position == p)
            {
                return true;
            }
        }

        return false;
    }
}
