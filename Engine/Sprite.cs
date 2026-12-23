using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace MiniGame.Engine;

/// <summary>
/// Ein Bild in fester Anzeigegrösse plus pixelgenaue Hitbox.
/// Das Bild wird beim Laden einmal auf die Zielgrösse verkleinert,
/// damit es nicht jeden Frame neu skaliert werden muss.
/// </summary>
public sealed class Sprite : IDisposable
{
    /// <summary>Ab diesem Alpha-Wert (0–255) zählt ein Pixel zur Hitbox.</summary>
    private const byte HitboxAlphaThreshold = 32;

    public Texture2D Texture { get; }

    /// <summary>true = Pixel ist sichtbar und zählt für Kollisionen. Index: [x, y].</summary>
    public bool[,] Hitbox { get; }

    public int Width => Texture.Width;
    public int Height => Texture.Height;

    private Sprite(Texture2D texture, bool[,] hitbox)
    {
        Texture = texture;
        Hitbox = hitbox;
    }

    public static Sprite Load(GraphicsDevice device, string path, int width, int height)
    {
        using var source = Texture2D.FromFile(device, path);
        var sourcePixels = new Color[source.Width * source.Height];
        source.GetData(sourcePixels);

        var pixels = Downscale(sourcePixels, source.Width, source.Height, width, height);

        var hitbox = new bool[width, height];
        for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
                hitbox[x, y] = pixels[y * width + x].A >= HitboxAlphaThreshold;

        var texture = new Texture2D(device, width, height);
        texture.SetData(pixels);
        return new Sprite(texture, hitbox);
    }

    /// <summary>
    /// Verkleinert ein Bild, indem für jedes Zielpixel der Durchschnitt aller
    /// Quellpixel darunter berechnet wird. Ergebnis ist "premultiplied alpha",
    /// so wie es SpriteBatch standardmässig erwartet.
    /// </summary>
    private static Color[] Downscale(Color[] src, int srcW, int srcH, int dstW, int dstH)
    {
        var dst = new Color[dstW * dstH];

        for (int ty = 0; ty < dstH; ty++)
        {
            int y0 = ty * srcH / dstH;
            int y1 = Math.Max(y0 + 1, (ty + 1) * srcH / dstH);

            for (int tx = 0; tx < dstW; tx++)
            {
                int x0 = tx * srcW / dstW;
                int x1 = Math.Max(x0 + 1, (tx + 1) * srcW / dstW);

                long r = 0, g = 0, b = 0, a = 0;
                for (int y = y0; y < y1; y++)
                {
                    for (int x = x0; x < x1; x++)
                    {
                        Color c = src[y * srcW + x];
                        r += c.R * c.A;
                        g += c.G * c.A;
                        b += c.B * c.A;
                        a += c.A;
                    }
                }

                long count = (long)(x1 - x0) * (y1 - y0);
                dst[ty * dstW + tx] = new Color(
                    (int)(r / 255 / count),
                    (int)(g / 255 / count),
                    (int)(b / 255 / count),
                    (int)(a / count));
            }
        }

        return dst;
    }

    public void Dispose() => Texture.Dispose();
}
