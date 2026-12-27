# Lingxu · 灵墟

A solo-developed Unity MMO RPG prototype, covering code and asset updates, account login, character creation, and a playable main-city scene.

Built with Unity and C#, the project uses HybridCLR and YooAsset for code and asset updates. The client communicates with C# backend services over TCP using Protobuf, while account, character, and skill data are stored in MySQL through SqlSugar. Luban generates shared configuration code and binary data for the client and server.

```text
Boot & Updates → Login → Server Selection → Create / Select Character → Main City
```

| Area | Current scope |
| --- | --- |
| Updates | Resource version checks, downloads, AOT metadata, and gameplay assembly loading |
| Accounts & characters | Registration, login, server selection, character creation, and entering the world |
| Character control | Movement, sprinting, jumping, sliding, attack animations, and effects |
| Skills | Database records, server delivery, and a configuration-driven skill panel |
| Main-city UI | Minimap and character preview; inventory, shop, and chat demos |

## Part 1: Hot Updates, Accounts & Networking

### Code & Asset Updates

Integrated **HybridCLR + YooAsset** to check resource versions, update manifests, and download required assets. The startup flow then loads supplemental AOT metadata and the gameplay assembly (`Violet_Game.dll`) before entering the login scene. Includes download progress, retries, primary/fallback resource URLs, and Editor tools for compiling and copying DLLs.

```text
Version Check → Manifest Update → Asset Download → AOT Metadata → Assembly Loading → Login Scene
```

![Code and asset update progress](docs/images/hot-update.png)

### Login, Server Selection & Characters

- **Registration & login:** Client input checks, server-side validation, remembered usernames, and consistent error messages.
- **Server selection:** Server names, population indicators, new-server labels, double-click confirmation, and last-used server tracking.
- **Character flow:** Opens character creation or selection based on existing character data, with nickname input and persistent character records.
- **UI separation:** Windows handle input and presentation, Views bind callbacks, and Controllers manage requests, application state, and UI transitions.

![Login and registration](docs/images/login-register.png)

<!-- Screenshot 3: The server list, showing server status and the current selection.
Save as docs/images/server-list.png, then move the following line outside this comment:
-->
![Server selection](docs/images/server-list.png)

### Networking & Backend

The client first connects to the Login Server, then reconnects to the selected server's gateway for character and world requests:

```text
Account requests:   Unity Client ⇄ Login Server ⇄ Center Server ⇄ MySQL
Character & world:  Unity Client ⇄ Gate Server ⇄ Game Server ⇄ Center Server ⇄ MySQL
                                  TCP + Protobuf                  SqlSugar
```

| Service | Local port | Responsibility |
| --- | --- | --- |
| Center Server | `10110` | Account and character operations, skill records, and database access |
| Login Server | `10120` | Login entry point, request validation, and forwarding |
| Game Server | `10130` | Character and world request forwarding |
| Gate Server | `10140` | Client connection entry point after server selection |

The network layer dispatches messages by protocol command, routes responses by session ID, and supports automatic reconnection. Client callbacks are dispatched onto Unity's main thread before updating the UI.

Registration requests are forwarded only after validation passes, preventing invalid input from reaching account creation. Business error codes are mapped to user-facing messages.

## Part 2: Main City, Character Control & Skills

### Entering the World

Selecting a character sends a start-game request. The client caches the returned character information, loads the main-city scene, creates the player, and initializes the main UI. Entering the world then requests the character's skill records.

```text
Select Character → StartGame → Cache Character Data → Load Main City
                                                            ↓
                              Create Player & UI → EnterWorld → Receive Skills
```

<!-- GIF: Show character selection, the loading transition, and the player appearing in the main city.
Save as docs/images/enter-world.gif, then move the following line outside this comment:
![Character selection and entering the main city](docs/images/enter-world.gif)
-->

### Movement, Camera & Combat Prototype

- **Character control:** Camera-relative movement with a CharacterController, sprinting, ground checks, gravity, jumping, and sliding with a ghost trail.
- **State machine:** Idle, run, fast run, jump, slide, attack, and hit states manage animation transitions.
- **Attacks:** Keyboard-triggered attack sequences and four skill animations. Animation events read ScriptableObject attack configurations to spawn effects; root motion provides action movement.
- **Camera:** Cinemachine follow, right-button orbit, scroll zoom, and a closer character view when the attribute window opens.
- **Minimap:** Tracks player position and facing, with zoom buttons.

| Input | Action |
| --- | --- |
| `W A S D` | Move relative to the camera |
| Hold `Shift` / `Space` | Sprint / jump |
| `F` | Slide |
| `Q` | Basic attack sequence |
| `E`, `R`, `1`, `2` | Skill animations |
| Hold right mouse / scroll | Orbit camera / zoom |
| `L` / `B` / `C` | Open skills / inventory / character attributes |

<!-- GIF: Show movement, sprinting, jumping, sliding, and a short attack/skill sequence.
Save as docs/images/character-control.gif, then move the following line outside this comment:
-->
![Character movement and combat prototype](docs/images/character-control.gif)

### Skill Configuration & Character Data

Luban generates C# types and binary configuration from the skill tables. The server uses the character's job to initialize skill records in MySQL. When the player enters the world, it sends skill IDs, levels, and bound keys to the client; the skill panel looks up names, icons, and descriptions locally.

```mermaid
flowchart LR
    A[Skill tables] --> B[Luban generation]
    B --> C[Server configuration]
    B --> D[Client configuration]
    C --> E[Initialize skills on character creation]
    E --> F[(MySQL skill records)]
    F --> G[EnterWorld: send IDs, levels, keys]
    G --> H[Client skill panel]
    D --> H
```

The panel displays the character's job, available skill points, and skill levels. Level-zero skills show a mask. Skill upgrades and configurable combat bindings are not yet connected; the current combat keys trigger local animations directly.

<!-- Screenshot: Open the skill panel with names, icons, levels, skill points, and at least one masked level-zero skill visible.
Save as docs/images/skill-panel.png, then move the following line outside this comment:
-->
![Skill panel and level-zero skill masks](docs/images/skill-panel.png)


### Main-City UI & Current Limits

Inventory and attribute windows support dragging and a character-preview camera layout. The inventory uses sample items, the shop uses sample goods, and chat adds messages locally. These interfaces do not yet provide persistent inventory, purchases, or networked chat.

<!-- Screenshot: Show the inventory and character attributes open together, with the character preview and minimap visible.
Save as docs/images/main-city-ui.png, then move the following line outside this comment:
-->
![Main-city UI and character preview](docs/images/main-city-ui.png)


> This is an in-development prototype. Combat currently runs locally; multiplayer movement synchronization and server-side combat resolution are not implemented. The verification-code service is also pending.

## Project Layout

| Path | Contents |
| --- | --- |
| `MMO_RPG/Assets/Boot/` | Startup scene, resource updates, and assembly loading |
| `MMO_RPG/Assets/Violet_Game/` | Gameplay scripts, UI, scenes, prefabs, and client configuration |
| `MMO_RPG/Assets/Editor/` | DLL build/copy tools and HybridCLR build preparation |
| `Violet_Servers/01_Servers/` | Center, Login, Game, and Gate services |
| `Violet_Servers/02_Library/` | Shared networking, generated protocol code, and server configuration |
| `luban/MiniTemplate/` | Configuration tables and client/server generation script |
| `protoc-28.3/proto/` | Protobuf request and response definitions |
| `docs/images/` | Screenshots and gameplay GIFs |

## Local Setup

The project currently targets **Unity `6000.5.1f1`** and **.NET `10.0`** for backend services. MySQL is required; the supplied server launcher also uses Bash and `nc`.

1. Configure the local MySQL connection in `Violet_Servers/01_Servers/01_CenterServer/DB/DBMgr.cs`. Startup creates the database and tables when needed. Add a game-server record with a reachable gateway address and port (`127.0.0.1:10140` for local use); the example seed code is currently commented out.
2. Generate client and server configuration from the repository root:

   ```bash
   bash luban/MiniTemplate/gen.sh
   ```

3. Build and start the four backend services:

   ```bash
   bash Violet_Servers/start-servers.sh
   ```

   The launcher starts Center → Login → Game → Gate, prints the log directory, and stops all four services on `Ctrl+C`.

4. Open `MMO_RPG/` in the matching Unity Editor. Open `Assets/Boot/Scene_Boot.unity`, use `EditorSimulateMode` on the `Load` component for local iteration, and enter Play mode.

For a hot-update build, use `Build → BuildDll` to compile and copy the gameplay DLL and available AOT metadata. Build the YooAsset `DefaultPackage` for the target platform, host the resulting resources, and configure the primary/fallback URLs with `HostPlayMode` on the startup component. Stripped AOT metadata requires a player build for that target first.
