# MINI GTA: REAL CITY — Unity Edition

This repository is migrating from its original Roblox prototype to Unity 3D. The Unity starter uses procedural primitive geometry and requires no paid assets.

## Requirements
- Unity 2022.3 LTS or newer
- Windows 10/11

## Open
1. Download ZIP and extract it.
2. In Unity Hub choose Add > Add project from disk and select this folder.
3. Open with Unity 2022.3 LTS or newer and press Play.
4. CityBootstrap creates the prototype world automatically when a scene loads.

## Controls
- WASD: move / drive
- Shift: sprint
- Space: jump
- E: enter or exit the nearby car
- F: complete a delivery near the glowing marker
- Escape: release cursor

## Included
Procedural city grid, third-person controller and camera, arcade car, cash HUD, delivery mission. This is a playable foundation prototype, not a finished GTA-scale game. Save/load, traffic AI, police, detailed art, audio and optimization are future milestones.

See ARCHITECTURE.md and DEVELOPMENT_LOG.md.


## ZAVRIK CITY expansion — milestone 01
New gameplay foundation scripts are available under `Assets/Game/Scripts/`:
- Survival needs: hunger, thirst and energy.
- Jobs: taxi, trucker, police, mechanic, courier, farmer and entrepreneur shift/reward API.
- Wanted system: five-star wanted level, crime escalation, quiet-time decay and fine/arrest reset.
- Vehicle catalog: editable vehicle stats and purchase-price data.
- Wildlife spawner: roaming placeholder animals for early world prototyping.

See [EXPANSION_MILESTONE_01.md](EXPANSION_MILESTONE_01.md) for setup instructions and limitations.

**Important:** this milestone is a code foundation, not a finished feature-complete game. The existing city generator is still a small prototype; the 6 × 6 km streaming world, final animal/car assets, fishing/hunting interactions, police AI, dealership integration, smartphone apps and save persistence are not implemented yet. Open and test in Unity 2022.3 LTS or newer.
