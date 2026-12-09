# Tank Battle

A 2D top-down tank battle game developed with Unity.

## Overview

The player controls a tank in a rectangular arena and fights against AI-controlled enemy tanks. The objective is to destroy as many enemies as possible while avoiding collisions and preserving lives.

## Controls

| Input | Action |
|---|---|
| W / S | Move forward / backward |
| A / D | Rotate left / right while moving |
| Left Mouse Button | Fire |

## Gameplay Features

- Player-controlled tank movement and shooting.
- AI-controlled enemy tanks with continuously changing movement directions.
- Projectile-based combat and collision detection.
- Enemy respawning after destruction.
- Player respawning after losing a life.
- Spawn position validation to prevent units from overlapping.
- Score and lives tracking.
- Main menu, gameplay HUD, and Game Over screen.
- New Game, Continue, Restart, and Main Menu options.

## Save System

The game supports local JSON-based save/load functionality.

The save data includes:
- Remaining player lives.
- Current score.
- Player position and rotation.
- Positions and rotations of active enemy tanks.

Additional save system features:
- Automatic saving every 30 seconds during gameplay.
- Saving when the application loses focus or exits normally.
- Continue option when a valid save is available.
- Save deletion after Game Over or when starting a new game.

Save files are stored in Unity's `Application.persistentDataPath`.

## Technical Details

- **Engine:** Unity 2022.3 LTS
- **Platform:** Windows x86_64
- **Language:** C#
- **Physics:** Unity 2D Physics
- **Dependency Injection:** Zenject
- **Tweening:** DOTween

The project uses a modular architecture separating unit control, movement, weapons, AI behavior, spawning, and game state management.

AI behavior is implemented using a finite state machine, with movement logic separated into its own strategy module.

## Build Instructions

1. Open the project using Unity 2022.3 LTS.
2. Open `File → Build Settings`.
3. Select **PC, Mac & Linux Standalone**.
4. Set the target platform to **Windows**.
5. Set the architecture to **x86_64**.
6. Make sure the Main Menu and Gameplay scenes are included in the build, with Main Menu first.
7. Build the project.

The resulting Windows build includes the executable and its accompanying data files. Keep the entire build output together when distributing the game.
