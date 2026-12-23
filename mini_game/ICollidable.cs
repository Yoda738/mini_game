using Microsoft.Xna.Framework;

namespace mini_game
{
    // Everything that can collide with something else implements ICollidable.
    // The game checks every pair of ICollidable objects each tick.
    public interface ICollidable
    {
        Point Position { get; }
        bool[,] Hitbox { get; }

        // Returns true if this object should be removed because it touched "other"
        bool Intersect(ICollidable other);
    }
}
