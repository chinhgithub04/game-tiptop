# Tiptop AI Context & Architecture Documentation

This document serves as the central reference for the architectural design, codebase systems, assets, and project workflows of **Tiptop**—a minimal 2D arcade-style mobile game built with the Unity Engine and C#.

---

## 1. Game Overview

**Tiptop** is a fast-paced, arcade-style 2D mobile game targeting Android and iOS. 
* **Core Loop:** The player controls a circular floating character. By tapping the screen (or clicking the mouse on PC), the player applies an upward force to keep the character hovering and avoiding obstacles.
* **Obstacles:** Rectangular blocks spawned at varying heights from both the top and bottom of the screen.
* **Goal:** Keep hovering and avoid colliding with obstacles for as long as possible. The score increases by 1 point per second.
* **Aesthetics:** Minimalist flat shapes with dynamically shifting color themes that change periodically during gameplay or upon game over.

---

## 2. Gameplay Flow & Scene Architecture

The game consists of three scenes loaded sequentially based on their build index:

```mermaid
graph TD
    A["1. First.unity (Index 0) <br/>Splash / Ad Loader"] -->|Wait 5s / Ad ready| B["2. MainMenu.unity (Index 1) <br/>Main Menu / High Score"]
    B -->|Click Play Button| C["3. Play.unity (Index 2) <br/>Active Gameplay"]
    C -->|Trigger Collision| D["Game Over Popup"]
    D -->|Click Restart| C
    D -->|Click Menu| B
```

### Scene Descriptions

1. **`First.unity` (Build Index 0):**
   * Acts as the game entry point.
   * Displays the game logo and initializes the advertising platform (Tapsell SDK).
   * Once ads are initialized or a maximum delay of 5 seconds has elapsed, it loads `MainMenu`.
2. **`MainMenu.unity` (Build Index 1):**
   * Displays the title logo, the current **Best Score**, a **Play** button, a sound toggle button, and a **Quit** button.
   * Has a simple quit confirmation overlay.
3. **`Play.unity` (Build Index 2):**
   * The core gameplay arena containing the player, obstacle generator, score tracking UI, pause overlay, and game over overlay.

---

## 3. Important Scripts & Responsibilities

The codebase is organized in C# scripts under `Assets/Scripts`. Below is an overview of each script, its path, and its responsibilities.

| Script Name | Path | Primary Responsibilities | Architectural Notes |
| :--- | :--- | :--- | :--- |
| **`FirstController.cs`** | `Assets/Scripts/SceneControllers/FirstController.cs` | Controls the Splash/Loading scene and handles the initial delay before transitioning to the `MainMenu` scene. | Monitors `TapsellStandardBanner.IsRequesting` or transitions after `MaxDelay`. |
| **`MainMenuController.cs`** | `Assets/Scripts/SceneControllers/MainMenuController.cs` | Manages the main menu UI interactions, shows the high score, and transitions to the game scene. | Loads Scene Index 2 (`Play`) and toggles the quit overlay. |
| **`MainController.cs`** | `Assets/Scripts/SceneControllers/MainController.cs` | Configures fundamental Unity application parameters like target frame rate and sleep timeouts. | Holds static constant PlayerPrefs keys. |
| **`GameController.cs`** | `Assets/Scripts/SceneControllers/GameController.cs` | Controls active gameplay state: score accumulation, game over conditions, game pausing, and UI toggling. | Case-sensitivity bug with `CancelInvoke` has been fixed (now matches `"addScore"`). |
| **`PlayerController.cs`** | `Assets/Scripts/PlayerController.cs` | Handles player inputs, applies upward force to the player's `Rigidbody2D`, and detects collisions with obstacles. | Triggers game over via tag check `"Obstacle"`. |
| **`ObstacleGenerator.cs`** | `Assets/Scripts/ObstacleGenerator.cs` | Implements an object pool for spawning rectangular obstacles and fireflies at random intervals and positions. | Uses two independent coroutines (`topRandGen`, `bottomRandGen`) for parallel spawning. |
| **`Mover.cs`** | `Assets/Scripts/Mover.cs` | Performs simple horizontal translation of obstacles and fireflies from right to left. | Translates obstacles based on global static `Speed` variable. |
| **`Boundary.cs`** | `Assets/Scripts/Boundary.cs` | Acts as an out-of-bounds detector to recycle active obstacles and fireflies back into the object pool. | Deactivates objects on exit and enqueues them back to their respective pools. |
| **`Collectible.cs`** | `Assets/Scripts/Collectible.cs` | Attached to fireflies; detects collision with the Player to award bonus score and deactivates itself for recycling. | Communicates with `GameController.cs` to add score. |
| **`ColorEffect.cs`** | `Assets/Scripts/ColorEffect.cs` | Periodically shifts the game's color scheme from an array of pre-configured dual-tone palettes. | Smoothly lerps background camera color and obstacle base colors. |
| **`ObstacleColor.cs`** | `Assets/Scripts/ObstacleColor.cs` | Simple helper that updates individual obstacle sprite renderer colors to match the dynamic active theme. | Synchronizes obstacle sprite renderer color in `Update`. |
| **`SoundButton.cs`** | `Assets/Scripts/SoundButton.cs` | Handles toggling the audio mute settings on/off and syncing visual button sprites. | Toggles `AudioSource` items and persists using PlayerPrefs. |
| **`TapsellStandardBanner.cs`** | `Assets/Scripts/Ad/TapsellStandardBanner.cs` | Manages mobile banner ad requests, presentation, and callback state from the Tapsell SDK. | Compiles conditionally (`#if UNITY_ANDROID`) and fails gracefully on other platforms. |

---

## 4. Key Scenes, Prefabs & Asset Folders

* **Scenes (`Assets/Scenes/`):**
  * `First.unity` (splash setup)
  * `MainMenu.unity` (menu UI & options)
  * `Play.unity` (gameplay loop, camera effects, generators, players)
* **Prefabs (`Assets/Prefabs/`):**
  * `Obstacle.prefab`: Composed of a box trigger, containing a visual child rectangle with the sprite renderer. Used in the generator pool.
  * `Sound Button.prefab`: Pre-packaged UI button featuring on/off states and audio click listeners.
* **Audio Assets (`Assets/Audio/`):**
  * `Nemikhastam-Ringtone.wav`: Game music theme / sound.
  * `UnaMattina-Ringtone.mp3`: Alternative/Menu audio assets.
* **Textures (`Assets/Textures/`):**
  * Core sprites (`Circle.png`, `Square.png`, `TipTop-Logo.png`) and vector-style flat icons for home, restart, speaker/mute, and play buttons.

---

## 5. Architectural Assumptions & Code Observations

During analysis of the source code, several minor bugs and architectural anomalies were identified:

> [!WARNING]
> **1. GameController.cs - Case Mismatch in CancelInvoke (RESOLVED):**
> Previously, the score incrementing method was started with:
> `InvokeRepeating("addScore", 1f, 1f);` (lowercase `a`) but stopped with `CancelInvoke("AddScore");` (capital `A`).
> This was fixed by aligning the cancellation parameter to match `"addScore"` casing, ensuring the score updates correctly stop upon Game Over.

> [!NOTE]
> **2. ColorEffect.cs - Method Naming Typo:**
> On line 65, the dynamic color shift is started using:
> `InvokeRepeating("cahngeColorIndex", ChangeDelay, ChangeDelay);`
> It successfully targets the private method `cahngeColorIndex` on line 85 (both have the same spelling typo). While functional, it is worth noting to avoid confusion during refactoring.

> [!IMPORTANT]
> **3. ObstacleGenerator.cs - commented out code:**
> The `generator()`, `gen1()`, and `gen2()` methods are completely unused since the main `Start()` method only launches `topRandGen()` and `bottomRandGen()` which randomly position top and bottom obstacles independently.

---

## 6. Development Rules & Fallback Policy

### Automated vs. Manual Execution Fallback Rule

> [!IMPORTANT]
> **If a requested task is partially or fully impossible because of missing tools, engine limitations, unavailable editor access, or restricted automation capabilities, perform every part that is possible automatically. Then clearly explain what remains and provide step-by-step instructions for the user to complete the remaining work manually inside Unity or the editor.**

### Guidelines for Changes
1. **Explain the Plan first:** Briefly explain your approach, the files impacted, and the rationale before applying edits.
2. **Preserve Integrity:** Maintain existing namespaces, comments, and structure unless refactoring is explicitly asked.
3. **Compatibility:** Keep changes lightweight and compatible with Unity's component-oriented workflow.

---

## 7. Running Log of Modifications

* **2026-05-20**: Completed initial codebase and assets structural analysis. Created `AI_CONTEXT.md` to document the game's architecture, flow, systems, and guidelines.
* **2026-05-20**: Upgraded player character visual representation. Generated custom round 2D robot sprite (`player_sprite.png` and `player_sprite.png.meta`) inside `src/Assets/Textures` and updated the player's Visual SpriteRenderer in `Play.unity` to render the sprite in its full color.
* **2026-05-20**: Swapped player character to an animated bat using `Bat_Fly.png` sprites copied to the main project texture folder, created a custom looping `Bat_Player_Fly.anim` clip, wrote a dedicated `Player_Bat_Controller.controller` animator controller, and updated the player's scene object to dynamically play the flying animation.
* **2026-05-20**: Resolved the issue where obstacles did not appear on screen. Identified that the obstacle sprite (`Square.png` and its `.meta` file) had been deleted during the previous session's placeholder cleanup. Restored `Square.png` and `Square.png.meta` via git, restoring the obstacle visual sprite perfectly.
* **2026-05-20**: Adjusted the player visual child's (`Circle`) scale in `Play.unity` from `{x: 1, y: 1, z: 1}` to `{x: 2, y: 2, z: 1}` to compensate for transparent margins in the pixel art, aligning the bat's physical representation perfectly with the invisible 0.5-unit circular hitbox.

* **2026-06-03**: Investigated and fixed the true root causes of the persistent gameplay stutters:
  1. **Physics2D Tree Rebuild Spikes**: Discovered that `Obstacle.prefab` had a `BoxCollider2D` but no `Rigidbody2D`, meaning it was treated as a Static Collider. Moving it every frame via `Mover.cs` forced Unity to rebuild the internal physics spatial tree repeatedly each frame, causing massive CPU spikes. Added a Kinematic `Rigidbody2D` to `Obstacle.prefab` to fix this.
  2. **Camera Frame Skipping**: `CameraEffects.cs` was yielding `WaitForSeconds(Time.fixedDeltaTime)` in a coroutine, which resumed in the `Update` loop but forced the camera to update out of sync with the actual rendering framerate (effectively updating every 2 frames at 60 FPS). Rewrote it to `yield return null` and use `Time.deltaTime`.
  3. **Costly `Camera.main` Lookups**: `ColorEffect.cs` was querying `Camera.main` in `LateUpdate()` every frame. Cached it in `Awake()` to avoid internal `FindGameObjectsWithTag` CPU overhead.
  4. **GC Allocations**: Maintained previous GC fixes (`YieldCache.cs` and `SpriteRenderer` caching) to prevent memory allocation spikes. Verified that gameplay operates with 0 B allocations and any minor stutters are purely Unity Editor UI overhead (standalone build runs perfectly smoothly).
* **2026-06-03**: Added the **Collectible Firefly Gameplay System**:
  1. Created `Collectible.cs` script to handle firefly collection and recycling.
  2. Registered the new `Collectible` tag in `TagManager.asset`.
  3. Created a gold-colored Firefly prefab using `Circle.png` and configured it with `CircleCollider2D`, `Mover.cs`, `Collectible.cs`, and a kinematic `Rigidbody2D` for optimal movement.
  4. Linked `Firefly.prefab` inside `Play.unity`'s `ObstacleGenerator` component.
  5. Implemented pooling and randomized spawning inside `ObstacleGenerator.cs` (40% chance of spawning a firefly inside the play region when an obstacle pair is generated).
  6. Fixed the case-sensitivity issue in `GameController.cs`'s score cancellation loop.
  7. Added recycling support for collectibles exiting the `Boundary` in `Boundary.cs`.
  8. Created `Assets/Resources` and copied `Firefly.prefab` there. Modified `ObstacleGenerator.cs` to dynamically load the prefab from `Resources.Load<GameObject>("Firefly")` if the inspector reference is null. This bypasses Unity Editor serialization sync bugs.
  9. Fixed the firefly spawning position logic in `ObstacleGenerator.cs` to dynamically calculate safe boundaries (`yMin` and `yMax`) using obstacle heights (`bottomHeight` and `topHeight`), preventing fireflies from spawning inside walls.
* **2026-06-03**: Implemented the **Shield Power-Up Gameplay Mechanic**:
  1. Created `ShieldPowerUp.cs` script to handle shield collection and pool recycling.
  2. Extended `PlayerController.cs` to handle shield state, bubble activation, and 1.5s invulnerability window with a visual blinking effect.
  3. Updated `Boundary.cs` to dynamically route collectible items (`Collectible` vs `ShieldPowerUp`) back to their respective pools.
  4. Updated `ObstacleGenerator.cs` to pre-instantiate a pool of 5 shields (using a `Resources.Load` fallback for editor stability) and spawn them occasionally (15% chance per collectible spawn) in the safe Y corridor.
  5. Created `ShieldPowerUp.prefab` in `Assets/Resources` utilizing a blue-tinted circle sprite.
  6. Configured the player in `Play.unity` with a child `ShieldVisual` object (using `Circle.png` tinted transparent blue) and linked it to the `PlayerController`.
  7. Investigated and fixed the shield collision bug by refactoring `PlayerController.cs` to use Update-based delta-time timers instead of coroutines (preventing lifecycle/interruption issues). Added a 10s maximum shield duration with visual blinking warning in the last 3 seconds. Scaled `ShieldVisual` down to `3.3` to closely wrap the player. Added a programmatic overlap collision check when invulnerability ends to prevent the player from permanently getting stuck in/passing through walls.
  8. Refactored the shield system to strictly preserve native physics. Changed Player and Obstacle colliders from triggers to non-triggers in `Play.unity` and `Obstacle.prefab`. Updated `PlayerController.cs` to handle both `OnTriggerEnter2D` and `OnCollisionEnter2D` using a unified `HandleObstacleCollision` check. This allows the physics engine to block the player from clipping through walls while the script only manages Game Over decisions.
  9. Added visual blinking feedback during the player's temporary invulnerability window by caching the player's main bat `SpriteRenderer` component (from the `Circle` child) and toggling its `enabled` property inside the Update-based timer, restoring it to `true` when the window ends.
* **2026-06-03**: Updated the **Audio System**:
  1. Copied `gameover.wav`, `highscore.wav`, and `swoosh-sound-effects.wav` from `Assets/Audio` to `Assets/Resources` to support dynamic loading.
  2. Deleted `Nemikhastam-Ringtone.wav` and its meta file.
  3. Modified `Play.unity` to remove the background music clip and disable `Loop` and `PlayOnAwake` on the Controller's `AudioSource`.
  4. Modified `PlayerController.cs` to dynamically add/cache an `AudioSource`, load `swoosh-sound-effects.wav` from resources, and play it on `Flap()` with a 0.1s overlap limiter.
  5. Modified `GameController.cs` to load `gameover.wav` and `highscore.wav` from resources, play the high score sound exactly once per session when the score surpasses the saved best score, and play the game over sound once upon losing. Cleaned up all old background music variables and code.
  6. Copied `coin.wav` and `shield.wav` from `Assets/Audio` to `Assets/Resources` to support dynamic loading.
  7. Modified `PlayerController.cs` to load `coin` and `shield` audio clips from Resources, and added a unified `PlaySoundEffect` helper method to play them through the player's runtime-attached `AudioSource`.
  8. Modified `Collectible.cs` to call `player.PlayCoinSound()` upon pickup, ensuring the sound plays fully even after the coin GameObject is deactivated and returned to the pool.
---





