namespace MiniGame.Engine;

/// <summary>
/// Das, was ein GameObject über die Spielwelt wissen und mit ihr tun darf.
/// (Entspricht dem früheren IGameEngine + IForm.)
/// </summary>
public interface IGameWorld
{
    /// <summary>Breite des Spielfelds in Pixeln (folgt der Fenstergrösse).</summary>
    int Width { get; }

    /// <summary>Höhe des Spielfelds in Pixeln (folgt der Fenstergrösse).</summary>
    int Height { get; }

    Assets Assets { get; }
    Random Random { get; }

    IReadOnlyList<GameObject> Objects { get; }

    /// <summary>Fügt ein Objekt hinzu. Es ist ab dem nächsten Frame aktiv.</summary>
    void Spawn(GameObject gameObject);

    /// <summary>Alle aktiven Objekte eines Typs, z. B. All&lt;Coin&gt;().</summary>
    IEnumerable<T> All<T>() where T : GameObject;

    /// <summary>Das erste aktive Objekt eines Typs oder null.</summary>
    T? Find<T>() where T : GameObject;
}
