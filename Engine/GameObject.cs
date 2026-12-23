using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace MiniGame.Engine;

/// <summary>
/// Basisklasse für alles im Spiel. Ein GameObject ist eine schlanke Klasse,
/// kein Windows-Steuerelement: Es hat nur Position, Bild und Logik.
/// </summary>
public abstract class GameObject
{
    protected GameObject(IGameWorld world)
    {
        World = world;
    }

    public IGameWorld World { get; }

    /// <summary>Linke obere Ecke in Pixeln.</summary>
    public Vector2 Position { get; set; }

    /// <summary>Bild und Hitbox. null bei unsichtbaren Objekten wie Spawnern.</summary>
    public Sprite? Sprite { get; protected init; }

    public Vector2 Size => Sprite is null ? Vector2.Zero : new Vector2(Sprite.Width, Sprite.Height);
    public Vector2 Center => Position + Size / 2f;

    /// <summary>Rechteck auf ganze Pixel gerundet (fürs Zeichnen und die Kollision).</summary>
    public Rectangle Bounds => new(
        (int)MathF.Round(Position.X),
        (int)MathF.Round(Position.Y),
        Sprite?.Width ?? 0,
        Sprite?.Height ?? 0);

    /// <summary>Markiert das Objekt; es wird am Ende des Frames entfernt.</summary>
    public bool IsDestroyed { get; private set; }

    public void Destroy() => IsDestroyed = true;

    /// <param name="dt">Vergangene Zeit seit dem letzten Frame in Sekunden.</param>
    public virtual void Update(float dt) { }

    public virtual void Draw(SpriteBatch spriteBatch)
    {
        if (Sprite is not null)
            spriteBatch.Draw(Sprite.Texture, Bounds.Location.ToVector2(), Color.White);
    }

    /// <summary>
    /// Bewegt das Objekt höchstens <paramref name="maxDistance"/> Pixel auf
    /// <paramref name="target"/> zu. Gibt true zurück, wenn das Ziel erreicht ist.
    /// </summary>
    protected bool MoveTowards(Vector2 target, float maxDistance)
    {
        Vector2 toTarget = target - Position;
        float distance = toTarget.Length();

        if (distance <= maxDistance)
        {
            Position = target;
            return true;
        }

        Position += toTarget / distance * maxDistance;
        return false;
    }
}
