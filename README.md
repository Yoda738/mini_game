# Mini Game

Kleines 2D-Spiel in C# mit [MonoGame](https://monogame.net). Läuft unter Linux, Windows und macOS.
Portiert von der ursprünglichen Windows-Forms-Version (siehe Git-Historie bis Commit `dcb0a16`).

## Steuerung

| Taste | Aktion |
|---|---|
| WASD / Pfeiltasten | Bewegen |
| Linksklick | Feuerball zur Maus schiessen |
| R | Neues Spiel |
| Esc | Beenden |

Sammle die Pilze schneller als der rote Bot-Zauberer und schiesse die Skelette ab.

## Starten

Benötigt das .NET SDK (Version 10).

```
dotnet run
```

Eigenständige Linux-Version bauen (läuft ohne installiertes .NET):

```
dotnet publish -c Release -r linux-x64 --self-contained
```

## Aufbau

```
Program.cs            Einstiegspunkt
MiniGameApp.cs        Fenster, Game-Loop (Update → Kollision → Draw), Spielwelt
Engine/
  GameObject.cs       Basisklasse für alle Objekte (Position, Sprite, Update, Draw)
  IGameWorld.cs       Was Objekte von der Welt wissen dürfen (Spawn, Find, Grösse)
  ICollidable.cs      Interface für Objekte mit Kollision
  Collision.cs        Pixelgenaue Kollision mit Rechteck-Vorprüfung
  Sprite.cs           Bild laden, einmal verkleinern, Hitbox erzeugen
  Assets.cs           Alle Bilder, einmal geladen und geteilt
  Input.cs            Tastatur und Maus
  PixelFont.cs        Eingebaute Mini-Schrift für die Punkteanzeige
GameObjects/
  Player, BotGatherer, Coin, FireBall, Tree, Spawners
  Enemies/EnemyBase   Abstrakte Gegner-Basis mit Skeleton1 und Skeleton2
Content/              PNG-Bilder
```

### Neuen Gegner hinzufügen

1. Bild nach `Content/` kopieren und in `Assets.cs` laden.
2. Klasse anlegen:
   ```csharp
   public class Zombie : EnemyBase
   {
       public Zombie(IGameWorld world, Vector2 position)
           : base(world, position, world.Assets.Zombie, speed: 80f) { }
   }
   ```
3. In `SkeletonSpawner` mit spawnen lassen.
