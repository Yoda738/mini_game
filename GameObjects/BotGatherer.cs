using Microsoft.Xna.Framework;
using MiniGame.Engine;

namespace MiniGame.GameObjects;

/// <summary>Ein computergesteuerter Zauberer, der immer zum nächsten Coin läuft.</summary>
public class BotGatherer : GameObject, ICollidable
{
    private const float Speed = 150f; // Pixel pro Sekunde

    public int Coins { get; set; }

    public BotGatherer(IGameWorld world, Vector2 position) : base(world)
    {
        Sprite = world.Assets.Bot;
        Position = position;
    }

    public override void Update(float dt)
    {
        Coin? target = FindClosestCoin();
        if (target is not null)
            MoveTowards(target.Center - Size / 2f, Speed * dt);
    }

    private Coin? FindClosestCoin()
    {
        Coin? closest = null;
        float closestDistance = float.MaxValue;

        foreach (Coin coin in World.All<Coin>())
        {
            float distance = Vector2.DistanceSquared(coin.Center, Center);
            if (distance < closestDistance)
            {
                closestDistance = distance;
                closest = coin;
            }
        }

        return closest;
    }

    public void OnCollision(GameObject other)
    {
        // Das Einsammeln erledigt der Coin selbst.
    }
}
