# Programátorská dokumentace

# ČESKÁ VERZE

## Struktura projektu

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

## Stručný popis

The Maze je 2D hra vyvinutá v C# WinForms. Hráč musí najít únik z náhodně generovaného bludiště a zároveň bojovat s nepřáteli.
Hra má konfigurovatelné nastavení, BFS logiku pro nepřátele, viditelnost typu "fog of war" (mlha války) a hudbu na pozadí.

## Přesná specifikace

#### Map
Generuje bludiště a ukládá ho do dvourozměrného pole celých čísel (integerů). Různá celá čísla reprezentují různé typy dlaždic (tiles). Využívá algoritmus `recursive backtracking DFS` (rekurzivní vyhledávání do hloubky s návratem) kombinovaný s `random direction` (náhodným výběrem směru). Bludiště je rozděleno na velké buňky o velikosti `floorWidth * floorwidth`. Během generování algoritmus vždy skáče mezi buňkami, přesněji řečeno mezi jejich levými horními rohy. Poté vykope celou podlahovou plochu buňky a následně odstraní stěnu mezi těmito 2 buňkami. Sleduje také nejvzdálenější bod od startu, takže cíl je vždy nepředvídatelný.
* `EnsureProperMapSize()`: přidává/ubírá rozměry mapy, aby bylo zajištěno, že bludiště bude za každou cenu obklopeno stěnami.
* `IsWall()`: vrací true, pokud je pozice stěnou nebo je mimo hranice.

#### Player
Ukládá stav hráče, jako je aktuální zdraví, pozice, rychlost pohybu, ... . Rychlost pohybu je vázána na to, kolik snímků (frames) uplynulo od stisknutí "klávesy pro pohyb". Pomocí SightLogic zjišťuje, které dlaždice jsou viditelné.
* `TakeDamage()`: Snižuje zdraví a volá Die, pokud je zdraví <= 0.
* `Attack()`: způsobí poškození všem nepřátelům v dosahu útoku.
* `CanMove()`: vrací true, pokud uplynul dostatek snímků na základě rychlosti.
* `Move funkce`: posune hráče, pokud pozice není obsazená.
* `FoundExit()`: vrací true, pokud hráč stojí na dlaždici východu.

#### Enemy
Základní třída pro všechny druhy nepřátel (nyní pouze pro `Knight`). Rozhoduje o tom, jakou akci má nepřítel provést. Pokud je hráč v jeho rádiusu viditelnosti, začne ho pronásledovat. Pomocí algoritmu BFS najde nejkratší cestu a vrátí se k prvnímu kroku na nejkratší cestě směrem k hráči. To se opakuje, dokud se neocitne v dosahu útoku, tehdy začne útočit. V opačném případě se nepřítel potuluje po bludišti. Pohyb je řešen stejnou metodou jako u hráče. Předtím, než provede pohyb, zkontroluje všechny ostatní nepřátele, zda se nenacházejí na dlaždici, na kterou se chystá vstoupit.
* `DecideAction()`: na základě hráče a rádiusu viditelnosti: pronásledování nebo potulování.
* `IsInRadius()`: Kontrola eukleidovské vzdálenosti.

#### Knight
Odvozená třída od Enemy. Jedná se o konkrétní typ nepřítele. Je schopen útočit na blízko v rádiusu 1 dlaždice.

#### Game
Koordinuje hru. Rozmísťuje a řídí nepřátele, aktualizuje hráče a rozhoduje o akcích hráče na základě stisknutých kláves. Detekuje také výhru a konec hry (game over). Dále odstraňuje mrtvé nepřátele.
* `Update()`: aktualizuje hráče, nepřátele a kontroluje výhru/prohru.

#### Settings
Zde jsou uloženy výchozí parametry hry. Předává hodnoty hráči, bludišti, nepříteli a renderu.

#### MusicPlayer
Připravuje a přehrává hudbu na pozadí. Obsahuje seznam skladeb pro každou událost. Zamíchá je a přehrává je ve smyčce.
* `Restart()`: zamíchá skladby a spustí přehrávání od začátku.

#### SightLogic
Má 2D booleanovské pole o velikosti `maze.width * maze.height`. V rádiusu viditelnosti hráče vypočítá pomocí modifikovaného Bresenhamova algoritmu, které dlaždice jsou viditelné, a uloží je do pole viditelných dlaždic.

#### Render
Vykresluje vše na plátno bitmapy.
1. Dlaždice bludiště s animací útoku hráče.
2. Nepřátele s jejich malým ukazatelem zdraví nad hlavou.
3. Hráče s malým ukazatelem zdraví nad hlavou.
4. Mlhu/temnotu.
5. Velký ukazatel zdraví v levém horním rohu.

#### Form1
* Odpovídá za grafické uživatelské rozhraní a správu vstupů.
* Aplikace je rozdělena do 3 různých stavů: `GAME`, `MENU`, `SETTINGS`

**MENU** Tento stav zobrazuje tlačítka pro spuštění, nastavení a ukončení hry na plochu.

**GAME** V tomto stavu běží samotná hra.

**SETTINGS** Tento stav zobrazuje novou položku menu s tlačítky: `MAP`, `PLAYER` a `ENEMY`. Po stisknutí každého tlačítka se objeví nový panel s možností manipulovat s herními proměnnými.

* Zarovnání všech tlačítek a panelů je prováděno samostatnými funkcemi. Pro každou z nich platí, že bere v úvahu velikost okna a množství zobrazovaných objektů.
* Metoda `GameLoop`: každých 30 ms zpracovává pohyb hráče, aktualizuje hráče a nepřátele, kontroluje situaci výhry/prohry a vykresluje hru.
* Inicializuje všechny hlavní komponenty hry.
* Zajišťuje změnu velikosti herního okna.
* Spravuje hudbu na pozadí.

## Zvolené algoritmy

#### Pronásledování pro nepřítele - BFS
Bludiště je neohodnocený graf a my potřebujeme nejkratší cestu => BFS je nejlepší volba. Uloží každý jednotlivý krok do pole a na konci se vrátí k nejlepšímu prvnímu kroku směrem k hráči.

#### Backtrack pro generování bludiště - DFS
Začínáme v levém horním rohu bludiště. Poté zvolíme náhodný směr a posuneme se v tomto směru o množství dlaždic dané hodnotou `jumpSize`. Pokud je nová dlaždice již vykopaná (není to stěna), vrátíme se. V opačném případě vyvrtáme potřebné stěny a pokračujeme výběrem nové buňky, do které skočíme. `Backtracking algoritmus` zajišťuje, že bludiště je vždy řešitelné, protože spojuje novou buňku se starou, ze které jsme přišli.

#### Viditelnost hráče - Bresenhamův algoritmus vykreslování úsečky
Ke každé dlaždici v rádiusu dohledu hráče "vykreslí" čáru. Pokud čára narazí na stěnu před dosažením dlaždice, pak je tato dlaždice neviditelná.

## Diskuse (Discussion)
* Pro pohyb spritů jsem mohl použít jiný přístup, kde by rychlost pohybu představovala počet pixelů posunutých v každém snímku. Protože se však hra hraje na relativně malé mřížce, hráč by se kvůli tomu pohyboval z jedné dlaždice na druhou příliš rychle.
* Mohl jsem mřížku zvětšit stonásobně a hráče i nepřátele racionálně zvětšit, přičemž v takovém případě by se hráč mohl pohybovat i diagonálně. Protože jsou však chodby mezi stěnami tak tenké, není diagonální pohyb potřeba a tato malá mřížka se snadněji udržuje.
* Funkce OnKeyDown měla zpoždění, když jsem ji chtěl použít přímo k pohybu postavy. Vyřešil jsem to následujícím způsobem: při stisku klávesy jsem klávesu přidal do hashsetu a poté v metodě game.HandleKeyPress() zkontroloval všechny prvky hashsetu a na jejich základě pohnul postavou. Při uvolnění klávesy jsem klávesy z hashsetu smazal.
* Během generování bludiště musí být na začátku všechno STĚNA (WALL), abychom to mohli vykopat. Na začátku jsem měl funkci, která mřížku zaplnila hodnotou WALL. Vzhledem k tomu, že v C# je int pole standardně inicializováno s nulovými hodnotami, stačilo mi nastavit int WALL = 0.
* Jak se blížil termín odevzdání, přestal jsem oddělovat třídy Knight a Enemy. Teď je to v pořádku, ale v budoucnu, pokud budu chtít přidat další druhy nepřátel, to budu muset vyřešit.

## Známé chyby (Known bugs)
- Nepřítel se může zrodit (spawnout) hned vedle startovní pozice.
- Backtracking algoritmus vynechává některé buňky a někdy kolem okrajů zanechává obrovské kusy stěn.
- Hudba vítězství a porážky hraje ve smyčce, dokud nezavřeme MessageBox.

## Co nebylo dokončeno
Z důvodu nedostatku času se mi nepodařilo přidat následující funkce:
- 2. typ nepřítele, který střílí na dálku.
- Režim pro dva hráče.
- Lepší grafiku.
- Kruskalův nebo Primův algoritmus pro generování bludiště.
- Mince ke sbírání.
- Lektvary (Potions).
- Počítadlo zabitých nepřátel.
- Sledování času stráveného únikem z bludiště.
- Více audio prvků (zvuků).




# ORIGINAL ENGLISH VERSION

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

#### Map
Generates the maze and stores it in a two dimensional integer array. Different integers represent different tyle types. It uses a `recursive backtracking DFS` algorithm combined with `random direction` selection. The maze is divided into `floorWidth * floorwidth` large cells. During generation the algorithm always jumps between cells, more specifically their top-left corners. After that it drills out the entire floor area of the cell and then removes their wall between the 2 cells. It also tracks the furthest point from the start so the goal is always unpredictable.
* `EnsureProperMapSize()`: adds/substracts to the map dimension to ensure that the maze is surrounded by walls at all cost.
* `IsWall()`: returns true if the position is a wall or is out of bounds

#### Player
Stores the player's state such as current health, position, movement speed, ... . The movement speed is tied to how many frames has passed since a "movement key" is pressed. Using the SightLogic it figures out which tiles are visible.
* `TakeDamage()`: Reduces health and calls Die if health <= 0.
* `Attack()`: damages all enemies within attack radius.
* `CanMove()`: returns true if enough frames has passed based on the speed.
* `Move functions`: moves the player if the pos isn't occupied.
* `FoundExit()`: returns true if player is standing on an exit tile.


#### Enemy
Base class for all kinds of enemies (now only for the `Knight`). Decides what action should the enemy do. If the player is in it's vision radius it starts chasing. Using the BFS algorithm it finds the shortest path and backtracks the first step in the shortest path towards the player.This repeats until it's in the attack radius, then it starts attacking. Otherwise the enemy wanders around the maze. The movement is solved with the same method just like at the player. Before it would make a move it checks all other enemies if they are on the tile it is about to move onto.
* `DecideAction()`: based on player and sight radius: chase or wander.
* `IsInRadius()`: Eucledian distance check.

#### Knight
Derived class of the Enemy. It is a concrete type of enemy. It is capable of melee attack within the radius of 1 tyle.

#### Game
Coordinates the game. Places and directs the enemies, updates the player and decides the player's action based on the pressed keys. Also detects the game win and game over. Furthermore, it removes the dead enemies.
* `Update()`: updates player, enemies and checks win/lose.

#### Settings
The default parameters for the game are stored here. Passes the values to the player, maze, enemy and render.

#### MusicPlayer
Prepares and plays background music. Has a list containing the musics for each event. Shuffles and plays them on loop.
* `Restart()`: shuffles tracks and starts from the beggining

#### SightLogic
Has a 2D boolean array with the size of `maze.width * maze.height`. In the player's vision radius it calculates which tiles are visible using a modified Bresenham's algorithm and stores them into the visible array.

#### Render
Draws everything onto the bitmap canvas.
1. The tiles of the maze with the players attack animation
2. The enemies with their small healthbar over their head
3. The player with the little health bar over his head
4. The fog/darkness
5. The big healthbar in the top-left corner.

#### Form1
* This is responsible for the graphical user interface and input management.
* The application is divided into 3 different states: `GAME`, `MENU`, `SETTINGS`

**MENU** This state shows the start, settings and exit to desktop buttons

**GAME** In this state the actual game is running

**SETTINGS** This state shows a new menu point with the buttons: `MAP`, `PLAYER` and `ENEMY`. After pressing each button a new panel appears with the option to manipulate the game variables.

* The alignment of all buttons and panels are done by individual functions. For each of them it's true that they account for the window size and the quantity of objects to display.
* `GameLoop` method: every 30 ms handles the player movement, updates the player and the enemies, checks for win/lose situation and draws the game. 
* Initializes all major components of the game
* Handles the resizing of the game window
* Manages the background music

## Choosen Algorithms

#### Chaseing for Enemy - BFS
The maze is an unweighted-graph and we need the shortest path => BFS is the best choice. Saves every single step into an array and in the end we backtrack the best first step towards the player.

#### Backtrack for maze generation - DFS
We start from the top left corner of the maze. Then choose a random direction and move in that direction `jumpSize` amount of tiles. If the new tile is already carved out (not a wall) we return. Else we drill out the necessary walls and continue choosing a new cell to jump to. The `backtracking algorithm` ensures that the maze is always solvable because it connects the new cell with the old one where we came from.

#### Player Vision - Bresenham's line algorithm
To every tile in the player's sight radius "draws" a line. If the line hits a wall before reaching the tile, then it's unvisible.


## Discussion
* For sprite movement I could have used a different approach where the movement speed represents the number of pixels moved every frame. However, because the game is played on a relatively small grid this would have made the player move too quickly from one tile to another.
* I could have made the grid 100 times bigger and add and make the players and enemies rationally greater and in that case the player could move diagonally. However, because the corridors between the walls are so thin there is no need for diagonal movement and this small grid is easier to maintain.
* The function OnKeyDown had a delay when I wanted to use that directly to move my character. I solved it the following way: on the key press I added the key to a hashset then in the game.HandleKeyPress() method I checked all the elements of the hashset and made my character move based on them. On the key release I deleted the keys from the hashset.
* During the maze generation in the beggining everything has to be WALL so we can drill it out. In the beggining I had a function that fills up the grid with WALL. However, since in C# by default an int array is initialised with 0 values I just added int WALL = 0.
* As the deadline was getting closer I stopped separating the Knight and Enemy classes. Now it's okay but in the future if I wan't to add more kinds of enemies I have to sort that out.

## Known bugs
- Enemy can spawn right next to the starting position.
- The backtracking algorithm skips some cells and sometimes around the edges.leaves huge chunks of walls.
- Victory and defeat music is on loop until we close the MessageBox.

## What wasn't finished
I couldn't add the following features due to the lack of time:
- A 2nd type of enemy that shoots from a range.
- Two player mode.
- Better graphics.
- Kruskal or Prim algorithm to generate the maze.
- Coins, to collect.
- Potions.
- Enemy kill count.
- Track time spent to get out of the maze.
- More audio.
