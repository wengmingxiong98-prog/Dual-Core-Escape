<p align="center"><strong>English</strong> · <a href="README.zh-CN.md">简体中文</a></p>

![Dual Core Escape — Nova above the factory at night](Media/Cover.png)

<p align="center">
  <a href="https://github.com/wengmingxiong98-prog/Dual-Core-Escape/releases/latest/download/DualCoreEscape-Windows-x64.zip"><img src="https://img.shields.io/badge/Download_Windows_x64-ZIP_101_MB-40e4e9?style=for-the-badge&amp;labelColor=102337" alt="Download Windows x64 ZIP (101 MB)"></a>
  <a href="https://github.com/wengmingxiong98-prog/Dual-Core-Escape/releases"><img src="https://img.shields.io/badge/Release_notes-v1.0.0-ffb743?style=for-the-badge&amp;labelColor=102337" alt="Release notes v1.0.0"></a>
</p>

# Dual Core Escape

Nova wakes up in a locked warehouse. A crate can hold the gate open, but it can also get you to the ladder above it. Which way will you go?

| **Warehouse** · Jump across stacked crates | **Rooftop** · Watch the warning lights |
| :---: | :---: |
| ![Nova jumps over the mechanic and lands on a crate](Media/Jump.gif) | ![Amber warning lights turn into red laser barriers](Media/Lasers.gif) |

## Play on Windows

[Download the game](https://github.com/wengmingxiong98-prog/Dual-Core-Escape/releases/latest/download/DualCoreEscape-Windows-x64.zip), extract the **entire ZIP** and run `DualCoreEscape.exe`. Keep its data folder and DLLs beside it. No Unity installation required. The in-game text is in English.

> **Save warning** — Confirming **New Game** erases checkpoints and records for **both levels**. Choose **Continue** to select a level and resume from its last checkpoint.

## Two routes to safety

**01 · Dual Core Escape** — Climb the maintenance shaft, jump as the boards start to tip and power the freight lift. Find three research chips and bring them to Dr. Lin on the roof for a different ending.

**02 · Energy Crisis** — Dash through lasers, pull steel crates with magnetic gloves and raise the water to ride a floating platform. Rescue all three drones before the final 30-second evacuation.

![A floating crate rises beside the pump and the updraft](Media/PumpStation.png)

**Three stars per level.** Finish the level, collect at least half its gems in one run and finish with no more than three deaths. Each goal is worth one star.

## Controls

| Key | Action |
| --- | --- |
| A / D · W / S | Move and push crates · Climb ladders and ropes |
| Space | Jump · Press again in the air after unlocking Double Jump |
| E | Talk, operate machinery, rescue drones or open doors |
| Shift | Dash after collecting the dash cell |
| Hold F | Pull steel crates or call the hidden platform |
| R | Reset mechanisms during play · Replay after finishing |
| J / Tab · H · Esc | Quest log · Controls · Pause or back |

## Open the source

1. Clone this repository and add the root folder in Unity Hub.
2. Open with **Unity 6000.3.25f1** and wait for packages to restore.
3. Open [SampleScene](Assets/Scenes/SampleScene.unity) and press **Play**. The levels are built at runtime.

Explore the [level builders](Assets/DualCore/Scripts/Level), [player movement](Assets/DualCore/Scripts/Player/PlayerController.cs) and [water and wind rendering](Assets/DualCore/Scripts/Mechanics/PumpFlow.cs). For a Windows build, install Windows Build Support and select Windows x86-64 in Build Profiles.
