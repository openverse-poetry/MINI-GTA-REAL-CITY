# ZAVRIK CITY — Expansion milestone 02

## Added
- `WorldChunkStreamer.cs`: 6,000 × 6,000 m coordinate space, 250 m terrain tiles and local chunk loading/unloading around the player.
- `HuntingFishingSystem.cs`: hunt a nearby wildlife placeholder and fish near generated river colliders.
- `PropertyBusinessSystem.cs`: purchase house, garage, shop, gas station and factory listings; owned businesses generate periodic income.
- `ZavrikPhone.cs`: ZAVRIK OS status overlay with cash, wanted level and survival stats.
- `PolicePursuitAI.cs`: simple pursuer connected to the wanted system.
- `SaveGameSystem.cs`: local PlayerPrefs JSON save/load for cash, survival stats, wanted level, job progress and player position.
- Bootstrap wiring for survival, jobs, properties, phone, save system, chunk streaming, wildlife and a police patrol.
- Job shift controls and early wildlife placed close to the starting area.

## Controls
| Key | Action |
|---|---|
| WASD | Walk / drive |
| Shift | Sprint |
| Space | Jump |
| E | Enter / exit nearby car |
| F | Complete delivery at yellow marker |
| H | Hunt nearby animal |
| G | Fish near a river |
| F1 | Start / end job shift |
| F2 | Complete current job task |
| K | Simulate a minor crime |
| P | Open / close ZAVRIK OS |
| F5 | Save |
| F9 | Load |

## Setup
Open with Unity 2022.3 LTS or newer. The existing project uses Unity's legacy Input Manager. Open a scene and press Play; the bootstrap creates a test scene automatically.

## Honest scope / known limitations
This is a playable-code prototype foundation, not a finished open-world game. The 6 × 6 km map is a coordinate space with simple streamed primitive terrain tiles, not a detailed hand-built city. The central city generator is still a compact block layout. Trees, animals, cars and police are primitive placeholders. Vehicle catalog data is not yet connected to a dealership or unique vehicle physics. Property purchases and passive income are exposed through code but do not yet have a complete shop UI. Fishing/hunting are simple proximity interactions. Police AI is a basic direct-chase prototype, not a full traffic/pursuit/arrest system. Phone apps are currently a status screen. Save data is local to the same device and is not cloud-synced.

## Validation
The GitHub files were committed, but this environment does not run Unity Editor. Open the project in Unity and check Console/Play Mode before treating the milestone as runtime-verified.
