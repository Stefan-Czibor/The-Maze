# Uživatelská dokumentace

## Start the game
1.  Run the program.
2.  In  case you are not satisfied with the default game parameters 
adjust them in the `SETTINGS`. 
3.  Press the `START` button.

## SETTINGS

Click the `SETTINGS` button to access three different fields:
1.  `PLAYER`
2.  `MAP`
3.  `ENEMY`

**PLAYER**
- Attack Radius: how far can the player deal damage
- Attack Damage: how many health does the enemy lose upon a 
succesful Attack
- Movement Slowness: how many frames has to pass for the player to move.
The higher the value the slower the player.
- Max Player health: How much health does the player have at the beggining
of the game.
- Strong Vision Radius: The radius around the player where he sees really well.
- Weak Vision Radius: The radius around the player where the darkness starts 
to overtake.

**MAP**
- Map Width: the width of the map measured in frames.
- Map Height: the height of the map measured in frames.
- Floor Width: how many frames are between two walls, in other words
how wide is the floor/corridor.
- Wall Thickness: The width of walls measured in frames.
- Dark Fog Intensity: The darkness of that part of the maze that falls out of
the player's vision radius.
- Light Fog Intensity: The darkness of the part of the maze that falls between 
the player's strong vision radius and the part which falls out from it's 
weak vision radius.

**ENEMY**
- Enemy Slowness: How many frames must pass until the enemy can move.
The higher the value the slower the enemy.
- Enemy Damage: The amount of by the player's 
health is decreased upon a succesful attack.
- Enemy Vision Radius: If the enemy gets this close to the player
it starts chasing it.
- Enemy Density Ratio: The ratio on how many enemies should spawn compared to 
the size of the maze. Grows linearly.

## Movement
Classic game movement.
- W or ↑: move up
- A or ←: move left
- S or ↓: move down
- D or →: move left
- SPACE:  attack
- ESC:    escape to main menu

## Gameplay
- You spawn at the top-left corner of the maze.
- Your goal is to get out from the maze alive.
- The end is painted green.
- Avoid the pink rectangles, they are enemies and they are capable
of damaging you.
- Once you are spotted by the enemies they start chasing you, but
you can escape them by running out of their vision.
- Talking of vision yours also isn't the best. You see only around yourself.
- Your health bar is located above your character and on the top left corner.
Once you run out of help the game is over.

## Music
There is music playing at all time while your window is open. If it 
bothers you I recommend decreasing the volume on your computer.