using Microsoft.Xna.Framework;
using mini_game.GameObjects.Enemies;

namespace mini_game.GameObjects
{
    // Flies from the player to the clicked point. Disappears there or when it hits an enemy.
    public class FireBall : GameObject, ICollidable
    {
        private const int Speed = 10; // pixels per tick

        // READONLY: can only be set in the constructor
        private readonly Point target;

        public FireBall(Point start, Point target, IGameEngine gameEngine) : base(gameEngine)
        {
            SetImage(Properties.Resources.FireBall);
            Position = start;
            this.target = target; // "this." means the field, not the parameter with the same name
        }

        public override void GameUpdate()
        {
            bool reachedTarget = MoveTowards(target, Speed);
            if (reachedTarget)
            {
                Destroy();
            }
        }

        public override bool Intersect(ICollidable other)
        {
            // Works for every enemy type, because they all inherit from EnemyBase
            return other is EnemyBase && Touches(other);
        }
    }
}
