# The Maze

## Specifikace

A 2D maze game written in C# with Windows Forms. Find the exit of a randomly generated maze while enemies hunt you in the dark.
If the user finds the game too easy/hard he has free will in adjusting many properties of the game such as the size of the maze, enemy spawn ratio, player strength and many other things.

## Features
 
- A new random maze for every game
- Enemies that wander and then chase you along the shortest path
- Limited vision: you only see your surroundings, and walls block your view
- Adjustable map, player and enemy settings
- Background music

#### Requirements

* ``Windows``
* ``.NET 10.0``
* ``NAudio library``

## Getting started

```bash
git clone https://github.com/Stefan-Czibor/The-Maze.git
cd The-Maze/TheMaze
dotnet run
```
 
Run the game from the `TheMaze` folder, because the music is loaded with relative paths.
 
## Documentation
 
- [User documentation](docs/user.md)
- [Programmer documentation](docs/programmer.md)

This project was created as a credit project for the programming 2 course at the Faculty of Mathematics and Physics, Charles University, Prague.
