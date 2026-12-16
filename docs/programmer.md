# Programmer Documentation

## Overview

The Maze is a 2D game written in C# with Windows Forms (.NET 10). The player must find the exit of a randomly generated maze while dealing with enemies. It features configurable settings, BFS pathfinding for enemies, fog of war and background music (NAudio).

## Project structure

```
TheMaze/
├── Program.cs          entry point
├── GUI/
│   ├── Form1.cs        window, menus, input, game loop
│   ├── Render.cs       drawing
│   └── MusicPlayer.cs  audio playback
└── Logic/
    ├── Game.cs         game coordination
    ├── Map.cs          maze generation
    ├── Player.cs       player state and actions
    ├── Enemy.cs        base enemy behavior
    ├── Knight.cs       concrete enemy type
    ├── SightLogic.cs   line of sight
    ├── Settings.cs     default parameters
    └── Pos.cs          grid position
TheMazeTests/           MSTest unit tests
```

## Classes

### Map

Generates the maze and stores it in a two-dimensional integer array, where each value is a tile type. The maze is divided into cells of `FloorWidth × FloorWidth` tiles separated by walls. The exit is the cell farthest from the start along the maze paths.

- `EnsureProperMapSize()` enlarges a map dimension so that the maze is surrounded by walls.
- `IsWall()` returns true if the position is a wall or out of bounds.

### Player

Stores the player's health, position, speed and other attributes. Uses `SightLogic` to determine which tiles are visible.

- `TakeDamage()` reduces health and calls `Die()` when health drops to 0 or below.
- `Attack()` damages all enemies within the attack radius.
- `CanMove()` returns true once enough game ticks have passed, based on slowness.
- `Move()` and its direction helpers move the player if the target is not a wall or an enemy.
- `FoundExit()` returns true if the player is standing on an exit tile.

### Enemy

Abstract base class for enemies. If the player is within its vision radius, the enemy chases: it finds the shortest path with BFS and takes the first step. Within attack radius, it attacks. Otherwise it wanders randomly. It never moves into a wall or another enemy.

- `DecideAction()` chooses between chasing and wandering.
- `IsInRadius()` checks the Euclidean distance.

### Knight

The only concrete enemy type. It attacks in melee, with a radius of 1 tile.

### Game

Spawns and updates enemies, updates the player, handles movement keys, removes dead enemies and detects winning and losing.

### Settings

Holds the default game parameters, which are used by the map, player, enemies and renderer.

### SightLogic

Keeps a boolean array of the map's size. Within the player's vision radius, it uses a modified Bresenham's line algorithm to mark visible tiles.

### Render

Draws onto a bitmap in this order:

1. Maze tiles, including the attack effect
2. Enemies with their health bars
3. Player with a health bar
4. Fog
5. Large health bar in the top-left corner

### MusicPlayer

Plays a single file in a loop or a folder of tracks in shuffled order. `Restart()` reshuffles and starts from the beginning.

### Form1

Handles the graphical interface and input. The application has three states:

- `MENU`: start, settings and exit buttons
- `GAME`: the running game
- `SETTINGS`: the `MAP`, `PLAYER` and `ENEMY` panels

It also initializes the main components, lays out controls according to the window size, handles resizing and manages music. `GameLoop()` runs about every 30 ms: it handles movement, updates the game, draws the frame and checks for a win or loss.

## Algorithms

### Maze generation: randomized depth-first search

Generation starts in the top-left cell. The directions are shuffled, and the algorithm tries to jump `JumpSize` tiles (floor width plus wall thickness) in each one. If the target cell has not been carved yet, it removes the wall between the two cells and continues recursively from there. When no direction is left, it backtracks. Each new cell is connected to the one it was reached from, so the maze is always solvable.

### Enemy pathfinding: BFS

The maze is an unweighted graph and we need the shortest path, so BFS is a good fit. It records each tile's predecessor and then backtracks from the player to find the enemy's first step.

### Player vision: Bresenham's line algorithm

A line is traced from the player to every tile within the sight radius. If it hits a wall before reaching the tile, the tile is not visible.

## Design decisions

- Movement could have been pixel-based, but on such a small grid the player would have moved between tiles too quickly.
- A much finer grid would have allowed diagonal movement, but the corridors are narrow enough that it is not needed, and the small grid is easier to maintain.
- Moving directly in `OnKeyDown` caused a delay. Instead, pressed keys are stored in a `HashSet`, processed by `Game.HandleKeyPress()` and removed on key release.
- The maze must start as all walls. C# initializes integer arrays to 0, so `WALL = 0` achieves this without an extra loop.
- Near the deadline, I stopped keeping `Knight` and `Enemy` cleanly separated. This should be resolved before adding more enemy types.

## Known bugs

- An enemy can spawn right next to the starting position.
- The generator sometimes skips cells and leaves large blocks of wall, especially near the edges.
- Victory and defeat music loops until the message box is closed.

## Possible improvements

These features were planned but not finished due to lack of time:

- A second, ranged enemy type
- Two-player mode
- Better graphics
- Kruskal's or Prim's algorithm for maze generation
- Collectible coins and potions
- Enemy kill counter and escape timer
- More sound effects
