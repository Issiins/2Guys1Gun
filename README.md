<div align="center">

# 2 Guys 1 Gun

![Unity](https://img.shields.io/badge/Unity_6.3-gray?style=for-the-badge&logo=unity&logoColor=white)
![C#](https://img.shields.io/badge/C%23-purple?style=for-the-badge&logo=csharp&logoColor=white)

<br>
<img width="480" height="270" alt="GameGif" src="https://github.com/user-attachments/assets/01486938-bac3-46f4-b251-51ef77b46db9" />
<br>

[Quick Start](#quick-start) · [Controls](#controls) · [Project structure](#project-structure)

</div>

## About

2Guys1Gun is a 2D two-player co-op game in which both players share a single weapon. The weapon can only be used by one player at a time, so players must throw it back and forth between them while staying alive. Both players have to manage their own health and make sure the weapon reaches their partner when needed.

### How to progress

Complete each campaign level by finishing its objectives. You can also build your own levels with the built-in level editor and play them with a friend.

## Features

- Online co-op multiplayer, where one player hosts a lobby and the other joins with a code through an Edgegap relay
- Weapon sharing, with a single weapon thrown between partners
- In-game level editor for creating and playing custom levels
- Campaign and tutorial levels to learn the mechanics and then take on the campaign
- Enemies with pathfinding that chase and attack players

### Notes

Yes, the game name is a reference to **that** video. 

## Quick Start

**Requirements:** Unity *6.3* (`6000.3`)

```bash
git clone https://github.com/Issiins/2Guys1Gun.git
```

1. Open **Unity Hub** → **Add** → **Add project from disk**.
2. Select the cloned `2Guys1Gun` folder.
3. Open it with Unity `6000.3`.
4. Open the scene `[Assets/Scenes/MainMenu.unity]`.
5. Online play uses an [Edgegap](https://edgegap.com) relay, which lets two players connect without exposing their IP addresses. The relay needs your own Edgegap token, which is not included in this repository.
6. Create a free account at [edgegap.com](https://edgegap.com) and log in to the dashboard.
7. In the left sidebar, under **Tools**, open **Relays**.
8. Click **Create Relay Profile** (top right of the **Relay Profiles** page) and create a profile.
9. Copy your **API token** from the Edgegap dashboard.
10. In Unity, select the **NetworkManager** in the scene and paste the token into the **Relay Profile Token** field. This is the `_relayProfileToken` serialized field in `NetworkManagerGame.cs`.
11. Press **Play**. One player hosts a lobby and gets a join code, and the other enters the code to connect. 

## Controls

| Control        | Input                           | State        |
|----------------|---------------------------------|--------------|
| Movement  | `AD`                             | In Game      |
| Jump| `W / Space`                           | In Game      |
| Attack      | `Mouse left click`         | In Game with a weapon      |
| Shield      | `Mouse left click`         | In Game without a weapon      |
| Interact     | `E` | In Game |
| Weapon Transfer | `Mouse right click` | In Game with a weapon |

## Project structure

```
Assets/
├── Animations/        # Animator controllers and clips for the player, enemies, projectiles and shield
├── Audio/             # Music
│   └── SFX/           # Sound effects
├── Levels/            # Level data
│   ├── Campaign/      # Campaign levels
│   └── Tutorial/      # Tutorial levels
├── Prefabs/           # Reusable game objects
│   ├── Enemies/
│   ├── Level/         # Level objects (used by the level editor?)
│   ├── Network/       # Networked prefabs (lobby, players)
│   ├── UII/           # UI prefabs
│   └── Weapons/
├── Resources/         # Assets loaded at runtime by name
├── Scenes/            # MainMenu, Room (lobby), GameplayScene
├── ScriptTemplates/   # Custom script templates for the Unity editor
├── Scripts/
│   ├── BaseScripts/   # Shared base classes
│   ├── Entity/        # Characters and enemies
│   ├── Game/          # Game flow and rules
│   ├── GameAssembly/  # Assembly definition for game code
│   ├── LevelEditor/   # In-game level editor
│   ├── Network/       # Mirror networking, lobby and Edgegap relay
│   ├── PathFinding/   # Enemy pathfinding
│   ├── PlayerScripts/ # Player controls and logic
│   └── Weapons/       # Weapons and projectiles
├── Settings/          # Unity project and render settings
├── Sprites/           # 2D art for characters, enemies, weapons, backgrounds and UI
├── Tests/             # Unity Test Framework
│   ├── EditModeTests/
│   └── PlayModeTests/
├── TextMesh Pro/      # TextMesh Pro resources (fonts, shaders)
└── ThirdParty/        # External assets
    ├── AmyElliott/    # Implementation of Priority Queue
    ├── BoldPixels/    # Bold Pixel Font
    └── Mirror/        # Mirror networking library
```
## Credits

### Third-party assets

Unfortunately, some of the original credit information was lost. If you recognize your work here, please contact me and I will add proper credit or remove the asset.

**Sprites and animations**
- Ghoul: [kadodey](https://kadodey.itch.io/zombie-sprite)
- Wolf: [williamthompsonj](https://opengameart.org/users/williamthompsonj)
- Flying robot: [CraftPix](https://opengameart.org/users/craftpixnet-2d-game-assets)
- LtAlien, Demon, Chest, Background: author unknown

**Audio**
- All sound effects in `Assets/Audio/SFX` are third-party. Authors unknown.

**Libraries and fonts**
- [Mirror](https://github.com/MirrorNetworking/Mirror): networking library (`Assets/ThirdParty/Mirror`)
- [.NET 6.0 Priority Queue](https://assetstore.unity.com/packages/tools/utilities/net-6-0-priority-queue-273788): priority queue utility, used for pathfinding (`Assets/ThirdParty/AmyElliott`)
- [Bold Pixels](https://yukipixels.itch.io/boldpixels) by Yuki Pixels: pixel font (`Assets/ThirdParty/BoldPixels`)

