using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace mini_game.GameObjects.Enemies
{
    // ABSTRACT CLASS: you can't create an EnemyBase with "new" directly.
    // It holds what all enemies have in common; Skeleton1 and Skeleton2 inherit from it.
    // To add a new enemy, you only write a small class like Skeleton1.
    public abstract class EnemyBase : GameObject, ICollidable
    {
        // PROTECTED: child classes can read it, everyone else can't
        protected int Speed { get; }

        // PROTECTED constructor: only child classes can call it (with ": base(...)")
        protected EnemyBase(int x, int y, Texture2D image, int speed, IGameEngine gameEngine)
            : base(gameEngine)
        {
            SetImage(image);
            Position = new Point(x, y);
            Speed = speed;
        }

        // ABSTRACT METHOD: has no code here. Every class that inherits from EnemyBase
        // MUST write its own version with "override", otherwise it doesn't compile.
        protected abstract void MoveTowardsPlayer(Player player);

        // Every enemy walks towards the player
        public override void GameUpdate()
        {
            Player player = GameEngine.Objects.OfType<Player>().FirstOrDefault();
            if (player != null)
            {
                MoveTowardsPlayer(player);
            }
        }

        // An enemy is destroyed when a fireball hits it
        public override bool Intersect(ICollidable other)
        {
            return other is FireBall && Touches(other);
        }
    }
}
