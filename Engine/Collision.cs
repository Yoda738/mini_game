using Microsoft.Xna.Framework;

namespace MiniGame.Engine;

public static class Collision
{
    /// <summary>
    /// Pixelgenaue Kollision: Zuerst wird geprüft, ob sich die Rechtecke
    /// überhaupt überschneiden (schnell). Nur dann werden die einzelnen
    /// Pixel im Überlappungsbereich verglichen.
    /// </summary>
    public static bool Overlaps(GameObject a, GameObject b)
    {
        if (a.Sprite is null || b.Sprite is null)
            return false;

        Rectangle ra = a.Bounds;
        Rectangle rb = b.Bounds;
        Rectangle overlap = Rectangle.Intersect(ra, rb);
        if (overlap.IsEmpty)
            return false;

        bool[,] maskA = a.Sprite.Hitbox;
        bool[,] maskB = b.Sprite.Hitbox;

        for (int y = overlap.Top; y < overlap.Bottom; y++)
        {
            for (int x = overlap.Left; x < overlap.Right; x++)
            {
                if (maskA[x - ra.X, y - ra.Y] && maskB[x - rb.X, y - rb.Y])
                    return true;
            }
        }

        return false;
    }
}
