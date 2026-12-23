using Microsoft.Xna.Framework;

namespace mini_game.GameObjects
{
    // An invisible object that plants a tree on every right click.
    // Like FireballSpawner, it implements IClickable. The game doesn't know the difference:
    // it just calls OnClick on every IClickable, and each class decides what to do.
    public class TreePlanter : GameObject, IClickable
    {
        public TreePlanter(IGameEngine gameEngine) : base(gameEngine)
        {
        }

        public void OnClick(MouseButtons button, int x, int y)
        {
            if (button != MouseButtons.Right)
            {
                return;
            }

            // Place the tree so that its middle is where the mouse was clicked
            Tree tree = new Tree(x, y, GameEngine);
            tree.Position = new Point(x - tree.Image.Width / 2, y - tree.Image.Height / 2);
            GameEngine.SpawnGameObject(tree);
        }
    }
}
