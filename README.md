# MINI GTA: REAL CITY — Unity Edition

This repository is migrating from its original Roblox prototype to Unity 3D. The Unity starter uses procedural primitive geometry and requires no paid assets.

## Requirements
- Unity 2022.3 LTS or newer
- Windows 10/11

## Open
1. Download ZIP and extract it.
2. In Unity Hub choose Add > Add project from disk and select this folder.
3. Open with Unity 2022.3 LTS or newer and press Play.
4. The Editor setup script creates the startup scene and build settings. Press Play to open the ZAVRIK CITY desktop-style main menu.

## Build a Windows application
- Install Unity 2022.3.20f1 with Windows Build Support (Mono).
- Open this folder in Unity Hub and wait for import; the startup scene is generated automatically.
- Build with `BUILD_WINDOWS_EXE.bat` or Unity menu `ZAVRIK CITY → 2. Build Windows x64`.
- The EXE and its required data folder are written to `Build/Windows/`. See `FIRST_BUILD_RU.md`.

## Controls
- WASD: move / drive
- Shift: sprint
- Space: jump
- E: enter or exit the nearby car
- F: complete a delivery near the glowing marker
- B: properties, jobs and survival services
- V: vehicle dealership
- T: talk to a nearby citizen
- R: feed a nearby animal ($10)
- P: ZAVRIK OS phone
- F1/F2: start/end job shift / complete job task
- F5/F9: save / load
- Escape: pause / resume or close an open panel

## Included
Procedural city grid, third-person controller and camera, arcade car, cash HUD, delivery mission, local save/load, wanted system, prototype police pursuit, wildlife, property/business menu and vehicle dealership. This remains a foundation prototype, not a finished GTA-scale game; detailed art, audio, traffic simulation and optimization remain future work.

See ARCHITECTURE.md and DEVELOPMENT_LOG.md.


## ZAVRIK CITY expansion — milestone 01
New gameplay foundation scripts are available under `Assets/Game/Scripts/`:
- Survival needs: hunger, thirst and energy.
- Jobs: taxi, trucker, police, mechanic, courier, farmer and entrepreneur shift/reward API.
- Wanted system: five-star wanted level, crime escalation, quiet-time decay and fine/arrest reset.
- Vehicle catalog: editable vehicle stats and purchase-price data.
- Wildlife spawner: roaming placeholder animals for early world prototyping.

See [EXPANSION_MILESTONE_01.md](EXPANSION_MILESTONE_01.md) for setup instructions and limitations.

**Important:** this is an evolving foundation prototype, not a finished feature-complete game. The city still uses procedural placeholder geometry; see the later milestones for streaming, police, vehicle, save, resident and wildlife systems. Open and validate in Unity 2022.3 LTS or newer.


## Expansion milestone 02 — ZAVRIK CITY systems

The prototype bootstrap now wires the new systems into the play scene:
- 6 × 6 km chunk-streamed terrain prototype (250 m tiles, local loading radius).
- Forest tree placeholders, road strips and river sections outside the central city.
- Survival stats, job shifts, wanted level and a simple police pursuer.
- ZAVRIK OS phone overlay (press `P`).
- Hunting and fishing interaction scripts.
- Property/business purchase and passive-income API.
- Local save/load (F5 save, F9 load).
- Starter wildlife spawned near the player and across the world.

### Current controls
- `WASD`: move / drive; `Shift`: sprint; `Space`: jump.
- `E`: enter/exit nearby vehicle.
- `F`: complete delivery when standing at the yellow marker.
- `H`: hunt a nearby animal; `G`: fish near a generated river.
- `F1`: start/end a job shift; `F2`: complete a job task and collect pay.
- `K`: simulate a minor crime for wanted-system testing.
- `P`: open/close ZAVRIK OS.
- `F5`: save; `F9`: load.

See [EXPANSION_MILESTONE_02.md](EXPANSION_MILESTONE_02.md) for setup notes and known limitations.


## Expansion milestone 03 — connected gameplay loop

New integrated systems in this milestone:
- Vehicle entry/exit now switches the third-person camera, police target and world-streaming follow target to the active car, then restores them on exit.
- Runtime property menu (B) with five purchasable businesses and passive income.
- Runtime dealership (V) connected to the vehicle catalog; purchased vehicles spawn in the world with catalog performance values.
- Survival needs now affect walking/sprinting and low energy limits jumping. Buy food (Meal) and water (Water) or rest from the property/services panel.
- Jobs can be selected and shifts started from the B panel; F1 toggles a shift and F2 collects a task payout.
- HUD now displays balance, wanted stars, survival stats, current job and core controls.
- Save data now includes needs, wanted level, job selection/progress, property ownership, fishing/hunting counters and player position.
- Economy purchases use a balance transaction method and notify balance listeners.

### Controls
- B: properties, jobs and survival services.
- V: vehicle dealership.
- E: enter/exit a nearby car.
- P: ZAVRIK OS phone.
- F1 / F2: start/end shift / complete job task.
- H / G: hunt / fish.
- F5 / F9: save / load.

The world, cars, police and wildlife still use prototype geometry and simple arcade logic. This repository has not been run through the Unity Editor or a player build in this environment; open it in Unity 2022.3 LTS or newer and check the Console before packaging.


## Expansion milestone 04 — living city

The city now creates a local population of 20 autonomous residents and 45 wildlife agents at runtime.

- Shared 24-hour city clock; one full in-game day takes 24 real minutes.
- Dynamic day/night directional lighting.
- Residents have names, roles, home/work/leisure points and a daily schedule: morning preparation, commute, work, lunch, afternoon work, leisure and sleep.
- Residents use simple obstacle-aware steering, turn toward nearby players and pause for conversations.
- Procedural character motion animates arms, legs and body while walking; no external animation packs are required.
- Wildlife species include wolves, bears, foxes, hares, deer, boars and birds.
- Animals roam, graze, drink, rest at night, flee from the player or defend territory depending on species.
- Procedural quadruped and bird motion is included; feeding a nearby animal builds temporary trust and it follows the player.
- Press T to talk to a nearby resident; press R to feed a nearby animal for $10. H remains hunting.

These are lightweight prototype AI and procedural animations built from primitive meshes. They are not motion-captured characters, full NavMesh pathfinding or advanced animal simulation. See [EXPANSION_MILESTONE_04.md](EXPANSION_MILESTONE_04.md).
