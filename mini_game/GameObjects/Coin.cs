using Microsoft.Xna.Framework;

namespace mini_game.GameObjects
{
    // A mushroom to collect. Disappears when the player or the bot touches it.
    public class Coin : GameObject, ICollidable
    {
        public Coin(int x, int y, IGameEngine gameEngine) : base(gameEngine)
        {
            SetImage(Properties.Resources.CollectableShrooms);
            Position = new Point(x, y);
        }

        public override void GameUpdate()
        {
            // Remove the coin if it is outside the window (after the window got smaller)
            if (Position.X > GameEngine.Width || Position.Y > GameEngine.Height)
            {
                Destroy();
            }
        }

        public override bool Intersect(ICollidable other)
        {
            // "is" checks the type of the other object. No strings needed:
            // a typo in a type name is a compiler error, a typo in a string is a hidden bug.
            return (other is Player || other is BotGatherer) && Touches(other);
        }
    }
}
