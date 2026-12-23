using Microsoft.Xna.Framework;

namespace mini_game.GameObjects
{
    // Decoration: a tree that is only drawn. It doesn't implement ICollidable,
    // so the game never checks it for collisions.
    public class Tree : GameObject
    {
        public Tree(int x, int y, IGameEngine gameEngine) : base(gameEngine)
        {
            SetImage(Properties.Resources.PixelTree);
            Position = new Point(x, y);
        }
    }
}
