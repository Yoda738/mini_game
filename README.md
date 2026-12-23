# mini_game

A small 2D game in C#, written as a learning project during my apprenticeship.
It is meant as **OOP beginner code**: the basic ideas of object-oriented programming
are easy to see and every file has comments that explain them.

It uses [MonoGame](https://monogame.net) and runs on Linux, Windows and macOS.

## Controls

| Key | Action |
|---|---|
| W A S D | Move |
| Left click | Shoot a fireball towards the mouse |

## Where to find the OOP concepts

| Concept | File |
|---|---|
| Classes, objects, constructors | `mini_game/GameObjects/Player.cs` |
| Inheritance and `base(...)` | `mini_game/GameObjects/Player.cs`, `mini_game/GameObjects/Coin.cs` |
| Base class with shared code | `mini_game/GameObject.cs` (`MoveTowards`, `Draw`, `SetImage`) |
| `virtual` / `override` | `mini_game/GameObject.cs` and every class in `GameObjects/` |
| Abstract classes, `protected` | `mini_game/GameObjects/Enemies/EnemyBase.cs` |
| Interfaces | `mini_game/IClickable.cs`, `mini_game/IKeyboardUser.cs`, `mini_game/ICollidable.cs`, `mini_game/IGameEngine.cs` |
| Polymorphism with `is` | `mini_game/MiniGame.cs` (`CheckCollisions`, `SendKeyDown`), `mini_game/GameObjects/Coin.cs` |
| Encapsulation (`private`, `protected set`, `readonly`) | `mini_game/GameObject.cs`, `mini_game/GameObjects/FireBall.cs` |
| `static`, `const` | `mini_game/HitBoxGenerator.cs`, `mini_game/GameObjects/CoinSpawner.cs` |
| Enums | `mini_game/MouseButtons.cs` |
| Lists, loops, LINQ, lambdas | `mini_game/MiniGame.cs` (`GameTick`) |

## Ideas to practise

1. Add a new enemy: copy `Skeleton2.cs`, give it a new image and speed, and spawn it in `SkeletonSpawner`.
2. Count the coins the player collects and show the number instead of "0 Coins".
3. Give the player lives: when a skeleton touches the player, lose a life.
4. Keep the player inside the window.

## Run

Needs the .NET SDK (version 10).

```
dotnet run --project mini_game
```

Build a standalone Linux version (runs without .NET installed):

```
dotnet publish mini_game -c Release -r linux-x64 --self-contained
```
