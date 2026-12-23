using Microsoft.Xna.Framework;
using MiniGame.Engine;

namespace MiniGame.GameObjects.Enemies;

/// <summary>
/// Gemeinsame Logik aller Gegner: zum Spieler laufen und bei einem
/// Feuerball-Treffer sterben. Neue Gegner erben davon und geben nur Bild
/// und Geschwindigkeit an.
/// </summary>
public abstract class EnemyBase : GameObject, ICollidable
{
    private readonly float _speed;

    protected EnemyBase(IGameWorld world, Vector2 position, Sprite sprite, float speed)
        : base(world)
    {
        Sprite = sprite;
        Position = position;
        _speed = speed;
    }

    public override void Update(float dt)
    {
        Player? player = World.Find<Player>();
        if (player is not null)
            MoveTowards(player.Position, _speed * dt);
    }

    public virtual void OnCollision(GameObject other)
    {
        if (other is FireBall)
            Destroy();
    }
}

public class Skeleton1 : EnemyBase
{
    public Skeleton1(IGameWorld world, Vector2 position)
        : base(world, position, world.Assets.Skeleton1, speed: 120f) { }
}

public class Skeleton2 : EnemyBase
{
    public Skeleton2(IGameWorld world, Vector2 position)
        : base(world, position, world.Assets.Skeleton2, speed: 120f) { }
}
