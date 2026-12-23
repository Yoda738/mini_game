using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace mini_game
{
    // BASE CLASS: every object in the game (Player, Coin, FireBall, ...) inherits from GameObject.
    // That is why the game can keep them all in one List<GameObject>.
    // Code that all objects need (drawing, moving, collision) is written here only once.
    public class GameObject
    {
        // Property with only "get": can only be set in the constructor.
        public IGameEngine GameEngine { get; }

        // Top-left corner of the object in pixels
        public Point Position { get; set; }

        // "protected set": child classes can change it, everyone else can only read it.
        public Texture2D Image { get; protected set; }
        public bool[,] Hitbox { get; protected set; }

        // true = the object will be removed at the end of the tick
        public bool IsDestroyed { get; private set; }

        // CONSTRUCTOR: runs when an object is created with "new".
        public GameObject(IGameEngine gameEngine)
        {
            GameEngine = gameEngine;
        }

        // Sets the image and creates the matching pixel hitbox
        protected void SetImage(Texture2D image)
        {
            Image = image;
            Hitbox = HitBoxGenerator.GeneratePixelMask(image);
        }

        // Marks the object for removal
        public void Destroy()
        {
            IsDestroyed = true;
        }

        // VIRTUAL: child classes may replace these methods with "override".
        // If they don't, this version is used.

        // Called every tick: movement and logic go here
        public virtual void GameUpdate()
        {
        }

        // Called every tick: create new objects here
        public virtual void Spawn()
        {
        }

        // Called every frame: draws the image (if the object has one)
        public virtual void Draw(SpriteBatch spriteBatch)
        {
            if (Image != null)
            {
                spriteBatch.Draw(Image, Position.ToVector2(), Color.White);
            }
        }

        // Returns true if this object should be removed because it touched "other"
        public virtual bool Intersect(ICollidable other)
        {
            return false;
        }

        // true if a visible pixel of this object overlaps a visible pixel of "other"
        protected bool Touches(ICollidable other)
        {
            return HitBoxGenerator.PixelHitTest(Hitbox, Position, other.Hitbox, other.Position);
        }

        // Moves the object up to "speed" pixels in a straight line towards "target".
        // Returns true when the target is reached.
        protected bool MoveTowards(Point target, float speed)
        {
            float dx = target.X - Position.X;
            float dy = target.Y - Position.Y;
            float distance = (float)Math.Sqrt(dx * dx + dy * dy); // Pythagoras

            if (distance <= speed)
            {
                Position = target;
                return true;
            }

            int x = (int)(Position.X + speed * dx / distance);
            int y = (int)(Position.Y + speed * dy / distance);
            Position = new Point(x, y);
            return false;
        }
    }
}
