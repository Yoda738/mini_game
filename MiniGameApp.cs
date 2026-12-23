using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using MiniGame.Engine;
using MiniGame.GameObjects;

namespace MiniGame;

/// <summary>
/// Hauptklasse: Fenster, Game-Loop und Spielwelt.
/// MonoGame ruft pro Frame zuerst Update() und dann Draw() auf.
/// </summary>
public class MiniGameApp : Game, IGameWorld
{

    private readonly GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch = null!;
    private Assets _assets = null!;
    private PixelFont _font = null!;

    private readonly List<GameObject> _objects = new();
    private readonly List<GameObject> _spawnQueue = new();

    private Player? _player;
    private BotGatherer? _bot;

    public MiniGameApp()
    {
        _graphics = new GraphicsDeviceManager(this)
        {
            PreferredBackBufferWidth = 800,
            PreferredBackBufferHeight = 450,
        };
        IsMouseVisible = true;
        Window.AllowUserResizing = true;
        Window.Title = "Mini Game";
        Window.ClientSizeChanged += OnWindowResized;
    }

    // ---- IGameWorld -------------------------------------------------------

    public int Width => GraphicsDevice.Viewport.Width;
    public int Height => GraphicsDevice.Viewport.Height;
    public Assets Assets => _assets;
    public Random Random { get; } = new();
    public IReadOnlyList<GameObject> Objects => _objects;

    public void Spawn(GameObject gameObject) => _spawnQueue.Add(gameObject);

    public IEnumerable<T> All<T>() where T : GameObject =>
        _objects.OfType<T>().Where(o => !o.IsDestroyed);

    public T? Find<T>() where T : GameObject => All<T>().FirstOrDefault();

    // ---- Game-Loop --------------------------------------------------------

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        _assets = new Assets(GraphicsDevice);
        _font = new PixelFont(GraphicsDevice);
        StartNewGame();
    }

    private void StartNewGame()
    {
        _objects.Clear();
        _spawnQueue.Clear();

        _player = new Player(this, new Vector2(Width / 2f - 32, Height / 2f - 32));
        _bot = new BotGatherer(this, Vector2.Zero);

        Spawn(new Tree(this, new Vector2(200, 200)));
        Spawn(_player);
        Spawn(_bot);
        Spawn(new CoinSpawner(this));
        Spawn(new SkeletonSpawner(this));
        Spawn(new FireballSpawner(this));
        ApplySpawnsAndRemovals();
    }

    protected override void Update(GameTime gameTime)
    {
        Input.Update(IsActive);

        if (Input.IsKeyDown(Keys.Escape))
            Exit();
        if (Input.WasKeyPressed(Keys.R))
            StartNewGame();

        float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;

        foreach (GameObject gameObject in _objects)
        {
            if (!gameObject.IsDestroyed)
                gameObject.Update(dt);
        }

        CheckCollisions();
        ApplySpawnsAndRemovals();

        base.Update(gameTime);
    }

    /// <summary>Prüft jedes Paar kollidierbarer Objekte genau einmal.</summary>
    private void CheckCollisions()
    {
        var collidables = _objects.Where(o => o is ICollidable && !o.IsDestroyed).ToList();

        for (int i = 0; i < collidables.Count; i++)
        {
            for (int j = i + 1; j < collidables.Count; j++)
            {
                GameObject a = collidables[i];
                GameObject b = collidables[j];

                if (Collision.Overlaps(a, b))
                {
                    ((ICollidable)a).OnCollision(b);
                    ((ICollidable)b).OnCollision(a);
                }
            }
        }
    }

    /// <summary>
    /// Neue Objekte hinzufügen und zerstörte entfernen. Das passiert erst nach
    /// der Update-Schleife, damit die Liste nicht während der Schleife wechselt.
    /// </summary>
    private void ApplySpawnsAndRemovals()
    {
        _objects.RemoveAll(o => o.IsDestroyed);
        _objects.AddRange(_spawnQueue);
        _spawnQueue.Clear();
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.DarkGreen);

        // PointClamp: Pixel bleiben scharf, die Bilder haben schon die richtige Grösse.
        _spriteBatch.Begin(samplerState: SamplerState.PointClamp);
        foreach (GameObject gameObject in _objects)
            gameObject.Draw(_spriteBatch);
        DrawHud();
        _spriteBatch.End();

        base.Draw(gameTime);
    }

    /// <summary>Punktestand oben links (Spieler) und oben rechts (Bot).</summary>
    private void DrawHud()
    {
        const int scale = 3;
        const int margin = 8;

        string playerText = $"COINS: {_player?.Coins ?? 0}";
        string botText = $"BOT: {_bot?.Coins ?? 0}";
        int botX = Width - margin - PixelFont.MeasureWidth(botText, scale);

        DrawTextWithShadow(playerText, new Vector2(margin, margin), scale);
        DrawTextWithShadow(botText, new Vector2(botX, margin), scale);
    }

    private void DrawTextWithShadow(string text, Vector2 position, int scale)
    {
        _font.Draw(_spriteBatch, text, position + new Vector2(scale), scale, Color.Black * 0.6f);
        _font.Draw(_spriteBatch, text, position, scale, Color.White);
    }

    private void OnWindowResized(object? sender, EventArgs e)
    {
        Rectangle client = Window.ClientBounds;
        if (client.Width <= 0 || client.Height <= 0)
            return; // minimiert

        if (_graphics.PreferredBackBufferWidth != client.Width ||
            _graphics.PreferredBackBufferHeight != client.Height)
        {
            _graphics.PreferredBackBufferWidth = client.Width;
            _graphics.PreferredBackBufferHeight = client.Height;
            _graphics.ApplyChanges();
        }
    }

    protected override void UnloadContent()
    {
        _assets?.Dispose();
        _font?.Dispose();
        _spriteBatch?.Dispose();
        base.UnloadContent();
    }
}
