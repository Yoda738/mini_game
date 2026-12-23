using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using MiniGame.Engine;

namespace MiniGame.GameObjects;

/// <summary>Der Spieler-Zauberer, gesteuert mit WASD oder den Pfeiltasten.</summary>
public class Player : GameObject, ICollidable
{
    private const float Speed = 150f; // Pixel pro Sekunde

    public int Coins { get; set; }

    public Player(IGameWorld world, Vector2 position) : base(world)
    {
        Sprite = world.Assets.Player;
        Position = position;
    }

    public override void Update(float dt)
    {
        Vector2 direction = Vector2.Zero;
        if (Input.IsKeyDown(Keys.W) || Input.IsKeyDown(Keys.Up)) direction.Y -= 1;
        if (Input.IsKeyDown(Keys.S) || Input.IsKeyDown(Keys.Down)) direction.Y += 1;
        if (Input.IsKeyDown(Keys.A) || Input.IsKeyDown(Keys.Left)) direction.X -= 1;
        if (Input.IsKeyDown(Keys.D) || Input.IsKeyDown(Keys.Right)) direction.X += 1;

        // Diagonal nicht schneller als geradeaus
        if (direction != Vector2.Zero)
            direction.Normalize();

        Vector2 next = Position + direction * Speed * dt;

        // Im Fenster bleiben
        next.X = Math.Clamp(next.X, 0, Math.Max(0, World.Width - Size.X));
        next.Y = Math.Clamp(next.Y, 0, Math.Max(0, World.Height - Size.Y));
        Position = next;
    }

    public void OnCollision(GameObject other)
    {
        // Das Einsammeln erledigt der Coin selbst.
    }
}
