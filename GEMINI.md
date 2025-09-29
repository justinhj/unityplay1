# Project Overview

This is a 2D Unity game project. From the scripts, it appears to be a simple game where the player can move left and right and pick up items. The inventory system is managed by the `ElasticInventory` asset.

## Building and Running

This is a Unity project, so it needs to be opened in the Unity Editor to be built and run.

1.  Open the Unity Hub.
2.  Click "Open" or "Add project from disk".
3.  Navigate to the root directory of this project (`/Users/justinhj/projects/inventory_game/inventory_game`) and select it.
4.  Once the project is open in the Unity Editor, you can run the game by pressing the "Play" button in the editor.

To build the project, go to `File > Build Settings` and choose your target platform.

## Development Conventions

*   **Scripts:** C# scripts are located in `Assets/_Game/Scripts`.
*   **Input:** The new Unity Input System is used for player controls. The controls are defined in `Assets/_Game/Input/PlayerControls.inputactions`.
*   **Inventory:** The `ElasticInventory` asset is used for managing the player's inventory.
*   **Items:** Item definitions are created as ScriptableObjects in `Assets/_Game/Items`.
*   **Pickups:** Game objects with the "Pickup" tag are used for items that can be picked up by the player.
