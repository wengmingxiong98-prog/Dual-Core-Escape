# Dual Core Escape

Guide Nova through a factory before lockdown, then escape an overheating underground reactor. This single-player Unity platformer has two levels, hidden routes and checkpoint saves.

[Download the Windows x64 build](https://github.com/wengmingxiong98-prog/Dual-Core-Escape/releases/latest)

## Play on Windows

Extract the entire ZIP, then open `DualCoreEscape.exe`. Keep the executable alongside its data folder and DLLs. Unity is only needed for development.

**New Game** clears progress for both levels after confirmation. **Continue** opens level selection with saved checkpoints. Each level tracks its best time, collected gems and highest star rating.

| Warehouse | Pump Station |
| --- | --- |
| ![Factory warehouse](Media/Warehouse.png) | ![Water lift and updraft](Media/PumpStation.png) |

## Controls

| Keys | Action |
| --- | --- |
| A / D | Move and push crates |
| W / S | Climb ropes and ladders |
| Space | Jump, then jump again after unlocking Double Jump |
| E | Talk, operate lifts or valves, rescue drones and open doors |
| Shift | Dash through lasers after collecting the dash cell |
| F | Hold to pull metal crates or call the hidden platform |
| R | Reset mechanisms or replay after finishing |
| J / Tab | Quest log |
| H / Esc | Controls / pause |

Earn one star for finishing, one for collecting at least half the gems in a single run and one for finishing with three or fewer deaths.

## Open in Unity

1. Clone the repository and add its root directory in Unity Hub.
2. Open with Unity **6000.3.25f1** and allow packages to restore.
3. Open `Assets/Scenes/SampleScene.unity` and press Play. The game builds its levels at runtime.

For a Windows build, install Windows Build Support and select Windows x86-64 in Build Profiles.
