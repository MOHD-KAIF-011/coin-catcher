# Coin Catcher (Unity 6)

A simple, clean 2D **Coin Catcher** game built with **Unity 6 (`6000.6.7f1`)**.

## How to Play
- **Move**: `A` / `D`, Left / Right Arrow keys, or left-mouse / touch drag
- **Goal**: Catch falling gold coins (`+1` score per coin). Missing a coin costs `1` life (starts with `3` lives).
- **Restart**: Click **Play Again** or press `R` on the Game Over screen.

## Project Structure
- `Assets/Scenes/MainScene.unity` — Playable game scene
- `Assets/Scripts/` — `CatcherController.cs`, `Coin.cs`, `CoinSpawner.cs`, `GameManager.cs`
- `Assets/Editor/CoinCatcherSetup.cs` — Editor menu helpers (`Tools > Coin Catcher > Rebuild Scene`, `Build WebGL`, `Build macOS App`)
- `Assets/Prefabs/Coin.prefab` — Falling coin prefab
- `Assets/Sprites/` — `Coin.png`, `Catcher.png`, `Panel.png`
- `Packages/` & `ProjectSettings/` — Unity package manifest and project configuration
- `Builds/macOS/CoinCatcher.app` — Standalone macOS desktop build
- `Builds/WebGL/` — Browser WebGL build

## Running the Game
- **macOS Desktop**: Open `Builds/macOS/CoinCatcher.app`
- **Unity Editor**: Open this folder in Unity Hub using Unity `6000.6.7f1`, open `Assets/Scenes/MainScene.unity`, and press **Play**
- **WebGL (Browser)**: Serve `Builds/WebGL/` with any static HTTP server (for example, `python3 -m http.server 8080 --directory Builds/WebGL`) and open `http://localhost:8080`
