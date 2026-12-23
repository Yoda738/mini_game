using System.Collections.Generic;

namespace mini_game
{
    // What a game object is allowed to know about and do with the game.
    // MiniGame implements this interface, so the game objects only depend on
    // IGameEngine and not on the MiniGame class itself.
    public interface IGameEngine
    {
        // Size of the window in pixels
        int Width { get; }
        int Height { get; }

        // All objects in the game. IReadOnlyList: objects can read the list but not change it.
        IReadOnlyList<GameObject> Objects { get; }

        // Adds a new object to the game
        void SpawnGameObject(GameObject gameObject);
    }
}
