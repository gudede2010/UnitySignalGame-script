# Signal Tower Puzzle

## Game Overview
**Signal Tower Puzzle** is a strategy puzzle game developed in Unity 2D. Players need to route a standard signal from a starting point to cover all targets by strategically planning and placing signal towers with varying ranges on a 15x10 grid. During this process, players must utilize terrain mechanics, avoid dangerous hackers, and cleverly use signal encryption and decryption to achieve the goal.

---

## I. Game Rules

### 1. Core Objectives
*   **Victory Condition**: Successfully cover all **Targets** on the map using the standard signal (Yellow).
*   **Defeat Conditions**:
    *   The standard signal (Yellow) accidentally covers any **Hacker**.
    *   The tower inventory is depleted, but there are still targets not covered by the standard signal.

### 2. Signal Propagation & Types
Signals propagate outwards from the tower in four directions (up, down, left, right) based on **Manhattan distance**, with intensity decaying per tile (base range 1~5 tiles).
*   **Standard Signal (Yellow)**: The core signal of the game. It can activate targets, but touching a hacker will cause a game over. It has the highest coverage priority.
*   **Encrypted Signal (Green)**: A safe, stealthy signal. **Covering a target with it does not count as a victory, but covering a hacker does not cause a defeat.** It can be used to safely pass through dangerous areas dense with hackers.

### 3. Tower Placement Mechanics
*   **Placement Conditions**: Towers can only be placed on empty tiles (0, 6, 7, 8, 9) that are **already covered by a signal (either standard or encrypted)**. They cannot be placed on walls, targets, or hackers.
*   **Relay Inheritance**: A tower's output signal type defaults to the type of signal received by the tile it is placed on (i.e., "output what you receive").
*   **Range Modification**: The actual coverage range of a tower is affected by the terrain it is placed on (e.g., Amplifier or Shrinker tiles).

### 4. Terrain Mechanics Breakdown
Each tile in the grid corresponds to a specific integer code and mechanic:
*   **` 0` Empty Ground**: Basic terrain, towers can be placed freely.
*   **`-1` Normal Wall**: Towers **cannot** be placed, but it **does not block signals** (signals can pass through with normal decay).
*   **`-2` Blocking Wall**: Towers **cannot** be placed, and it **completely blocks** signal propagation.
*   **` 4` Target**: Must be covered by a standard signal to win.
*   **` 5` Hacker**: The main threat in the game; game over if covered by a standard signal.
*   **` 6` Amplifier Tile**: Towers placed here gain **+1** to their signal propagation range.
*   **` 7` Shrinker Tile**: Towers placed here suffer **-1** to their signal propagation range (minimum of 1).
*   **` 8` Encryption Tile**: Regardless of the input signal, towers placed here force-output an **Encrypted Signal (Green)**.
*   **` 9` Decryption Tile**: Towers placed here force-output a standard signal; additionally, when an encrypted signal passes through this tile, it is instantly converted back to a **Standard Signal (Yellow)**.

---

## II. User Interface (UI) Introduction

To ensure players maintain a clear understanding within the complex signal network, the game's UI system features an intuitive modular design.

### 1. Main Menu
The entry point of the game, containing the following core navigation buttons:
*   **Start**: Enter the built-in level selection interface.
*   **Editor**: Enter the custom level creation mode.
*   **Load Level**: Prompts an input box; enter a Base64 level code to directly load that level.
*   **Exit**: Close the game application.

### 2. Level Selection Interface
*   **Paginated Grid Layout**: Built-in levels are arranged in a 2-row by 5-column button grid, supporting page navigation.
*   **Level Entry**: Each button displays the corresponding level number. Clicking it reads the backend code and automatically loads the game scene.

### 3. Game Scene UI
This is the core operational area for players to solve puzzles:
*   **Top Status Bar**:
    *   The top-left corner features a **Pause** button (can also be invoked via the ESC key), containing Resume, Restart, and Menu options.
    *   The center displays current level information and temporary system prompts (UIMessageManager).
*   **Central Grid Area (15x10)**:
    *   The main view is locked to an orthographic camera. Players can intuitively see the dark base terrain, yellow/green highlighted signal overlays, and dynamically updated entity states (e.g., highlighted activated targets, flashing alarmed hackers).
*   **Bottom Operation Bar (Tower Inventory)**:
    *   Horizontally arranged tower slot buttons. Each button displays the tower's icon, range value, and remaining inventory quantity.
    *   **Interaction**: Upon selection, the mouse cursor turns into a phantom with a semi-transparent preview image. Left-click on the grid to place the tower (drag-and-drop interaction is supported).
*   **Settlement Panel (Win/Lose Panel)**:
    *   A pop-up window appearing at the end of the game, clearly displaying the result and reason (e.g., "Intercepted by Hacker" or "Insufficient Towers"). Provides Restart and Menu buttons (if it's a victorious custom level playtest, it also provides a Share/Save button).

### 4. Level Editor UI
A fully functional custom-built interface designed for UGC (User-Generated Content):
*   **Left Panel (Tower Configuration)**: Provides input boxes for the initial quantities of towers for each range (1~5) to set the level's difficulty.
*   **Right Panel (Terrain Brush)**: Terrain selection toolbox (button grid). Contains all terrains from 0~9 and a unique "Start Point" configuration button (with an input box for the start point's range).
*   **Central Drawing Area**: A 15x10 interactive canvas that responds to the right-side brush in real-time.
*   **Bottom Function Bar**:
    *   **Test Play**: Saves current data and jumps directly to the game scene for playtesting.
    *   **Back**: Returns to the Main Menu.
    *   **Share Code**: Unlocks after the player successfully clears the map in Test Play. Clicking it generates the JSON Base64 code for the current map, making it easy to copy and share with other players.
