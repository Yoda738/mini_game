using Microsoft.Xna.Framework;
using MiniGame.Engine;
using MiniGame.GameObjects.Enemies;

namespace MiniGame.GameObjects;

/// <summary>Fliegt zum angeklickten Punkt und verschwindet dort oder beim ersten Treffer.</summary>
public class FireBall : GameObject, ICollidable
{
    private const float Speed = 300f; // Pixel pro Sekunde

    private readonly Vector2 _target;

    /// <param name="start">Mittelpunkt, an dem der Feuerball startet.</param>
    /// <param name="target">Mittelpunkt, zu dem er fliegt.</param>
    public FireBall(IGameWorld world, Vector2 start, Vector2 target) : base(world)
    {
        Sprite = world.Assets.FireBall;
        Position = start - Size / 2f;
        _target = target - Size / 2f;
    }

    public override void Update(float dt)
    {
        if (MoveTowards(_target, Speed * dt))
            Destroy();
    }

    public void OnCollision(GameObject other)
    {
        if (other is EnemyBase)
            Destroy();
    }
}
