# 🐭 RunnerMouse

A fast-paced 3D endless runner game developed with **Unity** and **C#**. Dodge incoming traffic, perform near-miss maneuvers for bonus points, and collect power-ups like magnets to maximize your score.

## 🎮 Gameplay & Features
- **Character Control:** Responsive lane-based movement and state management powered by `CharacterController`.
- **Dynamic Traffic System:** Procedural car spawning (`carspawner.cs`) and smooth movement mechanics (`Carmover.cs`).
- **Near-Miss Mechanic:** Cooldown-based proximity detection (`NearMissDetector.cs`) that rewards risky dodges.
- **Power-Ups:** Type-safe magnet pickup system (`MagnetPickup.cs`) implemented using `TryGetComponent`.
- **Audio Management:** Event-driven sound effects played via `effectSource.PlayOneShot`.
- **Scene Flow:** Structured scene setup with a dedicated Main Menu (`Scenes/Menu` - Index 0) and Gameplay scene (`Scenes/Game` - Index 1).

## 🛠️ Tech Stack
- **Engine:** Unity
- **Language:** C#
- **UI:** TextMeshPro

## ▶️ How to Play (Build)
1. Go to the **Releases** section on the right side of this repository.
2. Download the latest Windows build (`.zip` file).
3. Extract the archive and run **`RunnerMouse.exe`**.

## 📂 Repository Structure
- `Assets/` – Scripts, scenes, audio, prefabs, and game assets.
- `Packages/` – Unity package dependencies.
- `ProjectSettings/` – Project configuration and build settings.
