using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using mini_game.GameObjects;

namespace mini_game
{
    // The game itself. It inherits from MonoGame's Game class and implements IGameEngine.
    // (A class can have only one base class, but as many interfaces as it wants.)
    public class MiniGame : Game, IGameEngine
    {
        // CONST: a value that never changes. A name is clearer than a "magic number" like 33.
        private const int TickMilliseconds = 33;
        private const int StartWidth = 800;
        private const int StartHeight = 450;

        // All objects in the game live in this one list.
        private readonly List<GameObject> gameObjects = new List<GameObject>();

        private readonly GraphicsDeviceManager graphics;
        private SpriteBatch spriteBatch;
        private PixelFont font;
        private KeyboardState lastKeys;
        private MouseState lastMouse;

        // IGameEngine: "=>" is a short way to write a property that only returns a value.
        public int Width => GraphicsDevice.Viewport.Width;
        public int Height => GraphicsDevice.Viewport.Height;
        public IReadOnlyList<GameObject> Objects => gameObjects;

        public MiniGame()
        {
            graphics = new GraphicsDeviceManager(this);
            graphics.PreferredBackBufferWidth = StartWidth;
            graphics.PreferredBackBufferHeight = StartHeight;
            Window.Title = "mini_game";
            Window.AllowUserResizing = true;
            IsMouseVisible = true;

            // Update() runs every 33 ms
            IsFixedTimeStep = true;
            TargetElapsedTime = TimeSpan.FromMilliseconds(TickMilliseconds);

            // EVENT: "+=" registers OnWindowResized to be called when the window size changes.
            Window.ClientSizeChanged += OnWindowResized;
        }

        // Called once at the start, after the window is ready: load images and create objects.
        protected override void LoadContent()
        {
            spriteBatch = new SpriteBatch(GraphicsDevice);
            font = new PixelFont(GraphicsDevice);
            Properties.Resources.Load(GraphicsDevice);

            // "this" passes the game itself. The objects only see it as IGameEngine.
            SpawnGameObject(new CoinSpawner(this));
            SpawnGameObject(new Player(this));
            SpawnGameObject(new BotGatherer(this));
            SpawnGameObject(new SkeletonSpawner(this));
            SpawnGameObject(new FireballSpawner(this));
            SpawnGameObject(new TreePlanter(this));
            SpawnGameObject(new Tree(200, 200, this));
        }

        public void SpawnGameObject(GameObject gameObject)
        {
            gameObjects.Add(gameObject);
        }

        // MonoGame calls Update every tick.
        protected override void Update(GameTime gameTime)
        {
            ReadInput();
            GameTick();
            base.Update(gameTime); // "base" calls the same method in the parent class (Game)
        }

        // One game tick: move everything, spawn new objects, check collisions, remove objects.
        private void GameTick()
        {
            // Backwards loop: objects spawned during the loop are added at the end
            // and are not updated until the next tick.
            for (int i = gameObjects.Count - 1; i >= 0; i--)
            {
                gameObjects[i].GameUpdate();
                gameObjects[i].Spawn();
            }

            CheckCollisions();

            // Remove all destroyed objects. "go => go.IsDestroyed" is a LAMBDA:
            // a small inline function that answers "should this object be removed?"
            gameObjects.RemoveAll(go => go.IsDestroyed);
        }

        // Compares every collidable object with every other one.
        // Each object decides for itself in Intersect() whether it gets destroyed.
        private void CheckCollisions()
        {
            foreach (GameObject a in gameObjects)
            {
                foreach (GameObject b in gameObjects)
                {
                    if (a == b)
                    {
                        continue; // don't compare an object with itself
                    }

                    // POLYMORPHISM: "is" checks the type. If b is ICollidable,
                    // it is stored in the variable "other" and can be used.
                    if (a is ICollidable && b is ICollidable other && a.Intersect(other))
                    {
                        a.Destroy();
                    }
                }
            }
        }

        // Keyboard and mouse are read every tick and compared with the last tick.
        private void ReadInput()
        {
            KeyboardState keys = Keyboard.GetState();
            MouseState mouse = Mouse.GetState();

            foreach (Keys key in keys.GetPressedKeys())
            {
                if (lastKeys.IsKeyUp(key))
                {
                    SendKeyDown(key);
                }
            }
            foreach (Keys key in lastKeys.GetPressedKeys())
            {
                if (keys.IsKeyUp(key))
                {
                    SendKeyUp(key);
                }
            }

            bool mouseInWindow = IsActive && mouse.X >= 0 && mouse.Y >= 0 && mouse.X < Width && mouse.Y < Height;
            if (mouseInWindow)
            {
                // A click counts when the button is released
                if (lastMouse.LeftButton == ButtonState.Pressed && mouse.LeftButton == ButtonState.Released)
                {
                    SendClick(MouseButtons.Left, mouse.X, mouse.Y);
                }
                if (lastMouse.RightButton == ButtonState.Pressed && mouse.RightButton == ButtonState.Released)
                {
                    SendClick(MouseButtons.Right, mouse.X, mouse.Y);
                }
            }

            lastKeys = keys;
            lastMouse = mouse;
        }

        // Tells every IKeyboardUser that a key was pressed
        private void SendKeyDown(Keys key)
        {
            foreach (GameObject go in gameObjects)
            {
                if (go is IKeyboardUser keyboardUser)
                {
                    keyboardUser.OnKeyDown(key);
                }
            }
        }

        private void SendKeyUp(Keys key)
        {
            foreach (GameObject go in gameObjects)
            {
                if (go is IKeyboardUser keyboardUser)
                {
                    keyboardUser.OnKeyUp(key);
                }
            }
        }

        private void SendClick(MouseButtons button, int x, int y)
        {
            // Backwards "for" instead of "foreach": a click can spawn a fireball,
            // and a foreach loop would crash if the list changes during the loop.
            for (int i = gameObjects.Count - 1; i >= 0; i--)
            {
                if (gameObjects[i] is IClickable clickable)
                {
                    clickable.OnClick(button, x, y);
                }
            }
        }

        // MonoGame calls Draw after every Update.
        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.DarkGreen); // background

            spriteBatch.Begin(samplerState: SamplerState.PointClamp);
            foreach (GameObject go in gameObjects)
            {
                go.Draw(spriteBatch);
            }

            font.Draw(spriteBatch, "0 Coins", new Vector2(2, 2), 2, Color.Black);
            string left = "0 Left";
            font.Draw(spriteBatch, left, new Vector2(Width - PixelFont.MeasureWidth(left, 2) - 2, 2), 2, Color.Black);
            spriteBatch.End();

            base.Draw(gameTime);
        }

        private void OnWindowResized(object sender, EventArgs e)
        {
            Rectangle window = Window.ClientBounds;
            if (window.Width <= 0 || window.Height <= 0)
            {
                return; // minimized
            }

            if (graphics.PreferredBackBufferWidth != window.Width || graphics.PreferredBackBufferHeight != window.Height)
            {
                graphics.PreferredBackBufferWidth = window.Width;
                graphics.PreferredBackBufferHeight = window.Height;
                graphics.ApplyChanges();
            }
        }
    }
}
