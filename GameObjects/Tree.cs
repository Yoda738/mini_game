using Microsoft.Xna.Framework;
using MiniGame.Engine;

namespace MiniGame.GameObjects;

/// <summary>Dekoration ohne Kollision.</summary>
public class Tree : GameObject
{
    public Tree(IGameWorld world, Vector2 position) : base(world)
    {
        Sprite = world.Assets.Tree;
        Position = position;
    }
}
