using Microsoft.Xna.Framework.Graphics;

namespace MiniGame.Engine;

/// <summary>
/// Lädt alle Bilder einmal beim Start. Alle Objekte teilen sich dieselben Sprites,
/// statt dass jeder Coin sein eigenes Bild lädt.
/// </summary>
public sealed class Assets : IDisposable
{
    public Sprite Player { get; }
    public Sprite Bot { get; }
    public Sprite Coin { get; }
    public Sprite FireBall { get; }
    public Sprite Skeleton1 { get; }
    public Sprite Skeleton2 { get; }
    public Sprite Tree { get; }

    public Assets(GraphicsDevice device)
    {
        string dir = Path.Combine(AppContext.BaseDirectory, "Content");
        Sprite Load(string file, int size) => Sprite.Load(device, Path.Combine(dir, file), size, size);

        Player = Load("wizzard.png", 64);
        Bot = Load("wizzardRed.png", 64);
        Coin = Load("collectable_shrooms.png", 24);
        FireBall = Load("FireBall.png", 40);
        Skeleton1 = Load("Skelet-1400x1400.png", 64);
        Skeleton2 = Load("Skelet2.png", 64);
        Tree = Load("PixelTree.png", 70);
    }

    public void Dispose()
    {
        Player.Dispose();
        Bot.Dispose();
        Coin.Dispose();
        FireBall.Dispose();
        Skeleton1.Dispose();
        Skeleton2.Dispose();
        Tree.Dispose();
    }
}
