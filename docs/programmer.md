# Programátorská dokumentace

*Tady vysvětlete hlavní koncepty a strukturu vašeho programu. Pokud je váš program rozdělen do několika souborů, napište, k čemu každý soubor slouží a jakou funkcionalitu (třídy nebo funkce) v něm najdu. Pokud v programu používáte třídy, stručně popište význam těch nejdůležitějších (co mají za úkol).*

## Project Structure

- **GUI** - Form1.cs
    - Render.cs
    - MusicPlayer.cs
- **Logic** - Enemy.cs
    - Game.cs
    - Knight.cs
    - Map.cs
    - Player.cs
    - Pos.cs
    - Settings.cs
    - SightLogic.cs
- Program.cs

## Short Description

The Maze is a 2D game developed in C# WinForms. The player must find the exit in the randomly generated maze while fighting enemies.
The game has configurable seettings, BFS logic for enemies fog of war visibility and background music.

## Exact Specification

### Map
Generates the maze and stores it in a two dimensional array of type integer. Different integers represent different tyle types. It uses a `backtracking DFS` algorithm combined with `random direction` selection. Divides the matrix into `floorWidth * floorwidth` large cells. When jumping between cells first always goes to the top left corner and then drills out the rest of the cell. After that it drills out the wall between the 2 cells. The `EnsureProperMapSize` adds/substracts to the width/height to ensure that the maze is surrounded by walls at all cost. It also tracks the furthest point from the start so the goal is always unpredictable.

### Player
Holds the  states of the player such as current health, current position, velocity, ... . The movement speed is tied to how many frames has passed since a "movement key" is pressed. Using the SightLogic it figures out which tiles are visible.


### Enemy
Base class for all kinds of enemies (now only for the Knight). Decides what action should the enemy do. If the player is in it's vision radius it starts chasin. Using the BFS algorithm finds the shortest path and backtracks the first move in the shortest path towards the player.This repeats until it's in the attack radius, then starts attacking. Otherwise the enemy wanders around the maze. The movement is solved with the same method just like at the player. Before it would make a move it checks all other enemies if they are on the tile it is about to move onto.

### Knight
Derived class of the Enemy. It is a concrete type of enemy. It is capable of melee attack within the radius of 1 tyle.

### Game
Coordinates the game. Places and directs the enemies, updates the player and decides the player's action based on the pressed keys. Also detects the game win and game over.

### Settings
The default parameters for the game are stored here. Passes the values to the player, maze, enemy and render.

### MusicPlayer
Prepares and plays background music. Has a list containing the musics for each event. Shuffles and plays them on loop.

### SightLogic
Has a 2D boolean array with the size of `maze.width * maze.height`. In the player's vision radius it calculates which tiles are visible using a modified Bresenham's algorithm and stores them into the visible array.

### Render
Draws everything onto the bitmap canvas.
1. The tiles of the maze with the players attack animation
2. The enemies with their small healthbar over their head
3. The player with the little health bar over his head
4. The fog/darkness
5. The big healthbar in the top-left corner.

### Form1
* This is responsible for the graphical user interface and input management.
* The application is divided into 3 different states:
`GAME`, `MENU`, `SETTINGS`
**MENU**
This state shows the the start, settings and exit to desktop buttons
**GAME**
In this state the actual game is running
**SETTINGS**
This state shows a new menu point with the buttons: `MAP`, `PLAYER` and `ENEMY`.
After pressing each button a new panel appears with the option to manipulate the game variables.
* The alignement off all buttons and panels are done by individual functions. For each of them it's true that they account for the window size and the quantity of objects to display.
* Initializes all major components of the game
* Handles the keyboard input
* Runs the main game loop
* Hanldes the resizing of the game window
* Manages the background music
* Displays win and lose messages for the player.







