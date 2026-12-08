# Case No. 473

**Case No. 473** (`CaseN473`) is a **first-person, story-driven puzzle game** made with **Unity**. The central mechanic is switching between **3D and 2D perspectives** to navigate environments, rethink obstacles, and solve increasingly complex test chambers.

The game combines dimensional puzzles with exploration, collectible evidence, and a mystery set inside an underground research facility.

## Story

In **2034**, Detective **Franko** investigates **Case No. 473** at the underground **Dnipro** research complex. The facility has been studying a mysterious green, cube-shaped **Artifact** and a device known as **Prototype No. 65**, which can manipulate the way space is perceived and traversed.

When sabotage strikes the complex, communication with the surface is cut off. Franko is exposed to a substance that causes memory loss, leaving him to reconstruct his investigation while navigating the facility's testing chambers. Notes and audio recordings reveal information about the staff, the Artifact, and a criminal organization known as **“The Enemies.”**

To escape, the detective must overcome the experiments, restore contact with the surface, and determine who is responsible. **Pay attention to the evidence: the final decision matters.**

*This synopsis avoids revealing the solution to the mystery.*

## Core mechanic: 3D ↔ 2D

The environment can be approached in three dimensions or viewed from a selected two-dimensional side. A tool connected with the Artifact lets you choose a wall as the viewing direction and change perspective when the switch is available.

- **Choose a side:** in 3D, aim at a designated yellow wall and shoot to select a 2D viewpoint. The chosen wall is highlighted.
- **Shift dimensions:** switch between 3D exploration and the selected 2D view.
- **Use perspective to solve puzzles:** some surfaces become passable or solid depending on the active dimension and camera direction.
- **Combine perspectives:** movement, objects, and platform layouts create different possibilities in 2D and 3D.

This mechanic is the basis for the game's traversal and environmental challenges.

## Puzzles and exploration

Across **10 main levels**, you will encounter several interacting puzzle systems:

- Colored buttons, door indicators, and moving platforms.
- Pressure plates and movable cubes.
- Levers, including mechanisms that need replacement handles.
- Colored capsules that must be placed into the correct slots.
- Access cards and other collectible items.
- Obstacles that require maintaining momentum while changing dimensions.
- Optional notes and audio logs that reveal the story and provide clues.

The project also includes a level guide with video walkthroughs for players who become stuck.

## Controls

These are the **default bindings**. They can be changed in the game settings.

| Input | Action |
| --- | --- |
| `W` / `A` / `S` / `D` | Move |
| Mouse | Look around |
| `Space` | Jump |
| `E` | Interact / collect |
| Left mouse button | Shoot / select a viewing side |
| Right mouse button | Pick up or drop a movable object |
| `Left Ctrl` | Switch dimensions |
| `Tab` | Open inventory |
| `F5` | Quick save |
| `F9` | Quick load |
| `Esc` | Pause |

## Other features

- **Narrative investigation:** reconstruct events through collected notes and localized audio logs.
- **Evidence-based conclusion:** the story includes an end-of-game choice connected to the mystery.
- **English and Ukrainian localization:** interface text, narrative documents, and audio resources are organized by language.
- **Saving and loading:** multiple save slots, autosave, quick save, and quick load.
- **Player settings:** adjustable mouse sensitivity, audio volume, and customizable key bindings.
- **In-game help:** instructional material and level-specific video guides.

## Technology

- **Engine:** Unity **2022.3.7f1**
- **Language:** C#
- **Rendering:** Universal Render Pipeline (URP)
- **Unity systems/packages used:** Cinemachine, Input System, Localization, TextMesh Pro, Timeline, and other packages listed in [`Packages/manifest.json`](Packages/manifest.json)
- **Large media files:** Git LFS (`*.webm`)

## Opening the project

1. Install **Unity Hub** and **Unity Editor 2022.3.7f1**.
2. Install **Git LFS** before cloning so the video assets are retrieved correctly.
3. Clone the repository and download the LFS objects:

   ```bash
   git lfs install
   git clone https://github.com/napewnoVanis/CaseN473.git
   cd CaseN473
   git lfs pull
   ```

4. In Unity Hub, choose **Add project from disk** and select the cloned `CaseN473` directory (the one containing `Assets`, `Packages`, and `ProjectSettings`).
5. Allow Unity to import dependencies and assets. Open `Assets/Scenes/Menu.unity` and press **Play**.

The scenes for the menu and Levels 1–10 are listed in the project's build settings. To create a standalone build, open **File → Build Settings** in the Unity Editor, choose a supported target, and build the included scenes.

**Note:** The `.webm` files are stored through Git LFS. If only tiny text pointer files are present instead of playable videos, run `git lfs pull` inside the repository.

## Repository structure

```text
CaseN473/
├── Assets/
│   ├── Scenes/             Menu and 10 main game levels
│   ├── Scripts/            Player, dimension switching, puzzles, and UI
│   ├── Resources/Items/    Collectible item definitions
│   ├── Audios/             Sound effects and localized audio
│   ├── localization/       English and Ukrainian text tables
│   └── UI/Video/           Guide videos managed through Git LFS
├── Packages/              Unity package dependencies
├── ProjectSettings/       Unity project and build settings
├── .gitattributes         Git LFS configuration
└── .gitignore             Unity-generated file exclusions
```

## Assets and attribution

The repository includes Unity packages and third-party asset content, including a sci-fi modular environment pack. Their original licenses and attribution requirements remain applicable; review them before redistributing assets separately from this project.
