using Microsoft.Xna.Framework;
using MiniGame.Engine;

namespace MiniGame.GameObjects;

/// <summary>Ein Pilz zum Einsammeln. Spieler und Bot bekommen je einen Punkt.</summary>
public class Coin : GameObject, ICollidable
{
    public Coin(IGameWorld world, Vector2 position) : base(world)
    {
        Sprite = world.Assets.Coin;
        Position = position;
    }

    public override void Update(float dt)
    {
        // Wurde das Fenster verkleinert, verschwinden Coins ausserhalb.
        if (Position.X > World.Width - Size.X || Position.Y > World.Height - Size.Y)
            Destroy();
    }

    public void OnCollision(GameObject other)
    {
        if (IsDestroyed)
            return; // nicht zweimal einsammeln

        switch (other)
        {
            case Player player:
                player.Coins++;
                Destroy();
                break;
            case BotGatherer bot:
                bot.Coins++;
                Destroy();
                break;
        }
    }
}
