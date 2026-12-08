# Case No. 473

**Unity 2022.3 · C# · 3D/2D Perspective Switching · Puzzle Systems · Localization**

**Case No. 473** (`CaseN473`) is a first-person puzzle and investigation game made in Unity. Its main engineering challenge is a custom mechanic that lets the player **switch between 3D exploration and side-dependent 2D movement**, changing how the environment can be traversed. The project combines this mechanic with reusable puzzle interactions, an inventory, serialized save data, and a bilingual narrative system. Created in 2023

## Technical highlights

- **Dimension-switching mechanic:** choose a 2D viewing direction by targeting designated surfaces, then transition between a 3D camera and a side-specific 2D camera.
- **Dimension-dependent movement and collisions:** player movement is constrained according to the selected 2D side; particular surfaces behave differently in 2D and 3D.
- **Modular environmental puzzles:** doors controlled by buttons, pressure plates, levers, movable platforms, fuse/capsule slots, and collectible access items.
- **Persistent game state:** JSON serialization of player state, scene progress, inventory, and interactive puzzle objects, with manual saves, autosave, and quick save/load.
- **Localized narrative and UI:** English/Ukrainian string tables, localizable item descriptions, and localized voice recordings.
- **Configurable player experience:** rebinding, sensitivity and volume settings, in-game instructions, and video walkthroughs stored using Git LFS.

## Architecture and implementation

### Switching between 3D and 2D

The central system involves several collaborating C# components:

| Component | Responsibility |
| --- | --- |
| [`Shoot`](Assets/Scripts/Shoot.cs) | Raycasts from the screen center to select an eligible wall/viewing side |
| [`CameraSwitch`](Assets/Scripts/CameraSwitch.cs) | Tracks the selected side and whether dimensional switching is allowed; switches cameras and presentation state |
| [`Controller`](Assets/Scripts/Controller.cs) | Rigidbody-based movement and camera control; constrains motion to the active 2D orientation |
| [`Camera2D`](Assets/Scripts/Camera2D.cs) | Side-specific 2D camera configuration |
| [`PlaneWallSwitch`](Assets/Scripts/PlaneWallSwitch.cs) / [`Cube2D`](Assets/Scripts/Cube2D.cs) | Rules and representations for surfaces encountered in different dimensions |

In 3D, the player selects a **designated wall** with a raycast. This determines the 2D camera and movement plane. Switching changes the active cameras; the controller then maps input to the chosen 2D orientation. Collision and traversal logic use the selected side to decide when particular obstacles should block movement or be passable. The result is a gameplay mechanic based on **spatial representation**, not just a visual camera effect.

### Reusable puzzle and interaction systems

Interactive mechanisms are separated into components under [`Assets/Scripts/Buttons/`](Assets/Scripts/Buttons/), including:

- Buttons and **door-indicator** logic for multi-step unlocking.
- **Pressure plates** activated by physical objects, detected through physics queries.
- **Levers** and moving/rotating platform controls.
- **Fuse/capsule slots** that check the type or color of an inserted inventory item.
- Special objects, access cards, and interactions that combine with dimensional traversal.

This component-based design allows individual levels to assemble puzzles from reusable scripts rather than embedding all behavior in one level controller. The game includes **10 main levels** plus a menu scene, registered in [`EditorBuildSettings.asset`](ProjectSettings/EditorBuildSettings.asset).

### Inventory and save/load implementation

[`ItemsInventory`](Assets/Scripts/Inventory/ItemsInventory.cs) uses **ScriptableObject** definitions for collectible items, including localized names, descriptions, and optional text/audio content. The inventory stores and displays collected objects, notes, and recordings; level interactions consume or inspect items where needed.

[`SaveLoad`](Assets/Scripts/Static/SaveLoad.cs) uses Unity's **`JsonUtility`** to serialize custom save data. The [`Data`](Assets/Scripts/SaveLoad/Data.cs) model tracks information such as the active scene, player state, inventory, and interactive object states (including buttons, levers, and movable objects). Loading a save restores the scene and reapplies saved state after scene initialization. The project provides multiple manual save slots, **autosave**, and **quick save/load**. Settings and key bindings are stored separately.

### Localization, UI, and presentation

The project includes **English and Ukrainian localization** for the menu, instructions, inventory text, investigative notes, and audio resources. Language selection and player settings are handled by the menu and configuration scripts. The underlying implementation uses Unity Localization assets, including localized strings and audio references.

The game's presentation is built with Unity's **Universal Render Pipeline**, with packages for TextMesh Pro, Timeline, Cinemachine, and other project dependencies declared in [`Packages/manifest.json`](Packages/manifest.json). Level-help videos are integrated through Unity's video playback system. The `.webm` assets are versioned using **Git LFS** through [`.gitattributes`](.gitattributes).

## Story (spoiler-free)

In 2034, Detective Franko investigates sabotage at the underground **Dnipro** research complex. A mysterious green **Artifact** is central to the facility's experiments. After exposure to a memory-erasing substance, the detective must navigate testing chambers and reconstruct the investigation from notes and audio logs. The story is presented through collectible evidence and culminates in a consequential decision.

## Tech stack

| Area | Technologies |
| --- | --- |
| Engine and language | Unity **2022.3.7f1**, C# |
| Graphics | Universal Render Pipeline (URP) |
| Core systems | Unity physics, cameras, scene management, ScriptableObjects |
| UI/localization | Unity UI, TextMesh Pro, Unity Localization |
| Additional packages | Cinemachine, Timeline, Input System (see package manifest) |
| Asset versioning | Git LFS for `.webm` video files |

## Open in Unity

1. Install **Git LFS** and **Unity Hub** with **Unity Editor 2022.3.7f1**.
2. Clone the repository and fetch LFS assets:

   ```bash
   git lfs install
   git clone https://github.com/napewnoVanis/CaseN473.git
   cd CaseN473
   git lfs pull
   ```

3. In Unity Hub, add the cloned project folder (the directory containing `Assets`, `Packages`, and `ProjectSettings`).
4. Let Unity import the project, then open `Assets/Scenes/Menu.unity` and press **Play**.

The project uses the scene list in Unity's Build Settings. The `.webm` video files are Git LFS objects; without `git lfs pull`, a checkout may contain only small LFS pointer files instead of playable videos.

## Default controls

`WASD` move · Mouse look · `Space` jump · `E` interact · Left click select 2D side · Right click pick up/drop object · `Left Ctrl` switch dimensions · `Tab` inventory · `F5` quick save · `F9` quick load · `Esc` pause. Bindings can be changed in the game settings.

## Code map

```text
Assets/
├── Scripts/
│   ├── Controller.cs           Physics-based player movement
│   ├── CameraSwitch.cs         3D/2D camera and state transitions
│   ├── Shoot.cs                Wall selection using raycasts
│   ├── Buttons/               Doors, plates, levers, movable platforms
│   ├── Inventory/             ScriptableObject item and UI systems
│   ├── SaveLoad/              Serialized state models and autosave
│   ├── Static/                Save/load, input bindings, settings
│   └── MainMenu/              Menu logic and options
├── Scenes/                     Menu and 10 levels
├── localization/              English and Ukrainian localization data
├── Audios/                    Voice recordings and sound effects
└── UI/Video/                  Walkthrough videos managed by Git LFS
Packages/                      Unity package dependencies
ProjectSettings/               Unity Editor and build configuration
```

Third-party packages and environment assets are included in the repository; their respective licenses and redistribution conditions apply.
