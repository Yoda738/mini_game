using Microsoft.Xna.Framework;
using MiniGame.Engine;
using MiniGame.GameObjects.Enemies;

namespace MiniGame.GameObjects;

/// <summary>Hält immer bis zu <see cref="MaxCoins"/> Coins auf dem Spielfeld.</summary>
public class CoinSpawner : GameObject
{
    private const int MaxCoins = 40;

    public CoinSpawner(IGameWorld world) : base(world) { }

    public override void Update(float dt)
    {
        if (World.All<Coin>().Count() >= MaxCoins)
            return;

        int size = World.Assets.Coin.Width;
        int x = World.Random.Next(0, Math.Max(1, World.Width - size));
        int y = World.Random.Next(0, Math.Max(1, World.Height - size));
        World.Spawn(new Coin(World, new Vector2(x, y)));
    }
}

/// <summary>Hält bis zu <see cref="MaxSkeletons"/> Skelette im Spiel, nicht zu nah am Spieler.</summary>
public class SkeletonSpawner : GameObject
{
    private const int MaxSkeletons = 10;
    private const float MinDistanceToPlayer = 150f;

    public SkeletonSpawner(IGameWorld world) : base(world) { }

    public override void Update(float dt)
    {
        if (World.All<EnemyBase>().Count() >= MaxSkeletons)
            return;

        Player? player = World.Find<Player>();
        int size = World.Assets.Skeleton1.Width;

        // Ein paar zufällige Positionen probieren, bis eine weit genug weg ist.
        for (int attempt = 0; attempt < 20; attempt++)
        {
            var position = new Vector2(
                World.Random.Next(0, Math.Max(1, World.Width - size)),
                World.Random.Next(0, Math.Max(1, World.Height - size)));

            Vector2 center = position + new Vector2(size / 2f);
            if (player is not null && Vector2.Distance(center, player.Center) < MinDistanceToPlayer)
                continue;

            EnemyBase skeleton = World.Random.Next(2) == 0
                ? new Skeleton1(World, position)
                : new Skeleton2(World, position);
            World.Spawn(skeleton);
            return;
        }
    }
}

/// <summary>Schiesst bei Linksklick einen Feuerball vom Spieler zur Maus.</summary>
public class FireballSpawner : GameObject
{
    public FireballSpawner(IGameWorld world) : base(world) { }

    public override void Update(float dt)
    {
        if (!Input.LeftClicked)
            return;

        Player? player = World.Find<Player>();
        if (player is not null)
            World.Spawn(new FireBall(World, player.Center, Input.MousePosition));
    }
}
