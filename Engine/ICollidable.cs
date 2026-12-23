namespace MiniGame.Engine;

/// <summary>
/// Objekte mit diesem Interface nehmen an der Kollisionsprüfung teil.
/// Die Spielwelt prüft jedes Paar genau einmal und ruft bei einer
/// Berührung OnCollision auf beiden Objekten auf.
/// </summary>
public interface ICollidable
{
    void OnCollision(GameObject other);
}
