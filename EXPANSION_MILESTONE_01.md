# ZAVRIK CITY / MINI GTA — Expansion milestone 01

This milestone adds modular gameplay foundations to the existing Unity prototype.

## Added scripts
- `SurvivalNeeds.cs`: hunger, thirst, energy, eating, drinking and sleeping API.
- `JobSystem.cs`: seven job types, shift lifecycle and task payouts through `GameEconomy`.
- `WantedSystem.cs`: five-level wanted meter, crime escalation, quiet-time decay and fine/arrest reset.
- `VehicleCatalog.cs`: editable ScriptableObject catalog with vehicle class, speed, acceleration, handling, durability and price. Names are fictional placeholders; real manufacturer names and vehicle models require appropriate permissions/assets.
- `WildlifeSpawner.cs`: procedural placeholder wildlife agents for forest-world prototyping.

## Unity setup
1. Open the project in Unity 2022.3 LTS or newer.
2. Keep scripts under `Assets/Game/Scripts/`.
3. Add `SurvivalNeeds`, `JobSystem` and `WantedSystem` to the player or a dedicated Systems object.
4. Assign the existing `GameEconomy` component to `JobSystem.economy` and to fine-handling calls.
5. Create a Vehicle Catalog asset via **Assets → Create → Mini GTA → Vehicle Catalog**.
6. Add `WildlifeSpawner` to a scene object and use its component context menu **Spawn Wildlife** to create placeholders.

## Current limitations
The wildlife visuals are primitives, not final animal models. Job tasks are triggered through API calls and still need world interactions/UI. Wanted-level decay is a prototype abstraction, not police AI. Vehicle catalog entries are data only and are not yet wired to dealership purchases or per-vehicle physics. The current city generator is still a compact prototype city; the 6 × 6 km streaming world, forest/river biomes, traffic, police NPCs, fishing, hunting, properties, smartphone apps and persistence remain future milestones.

## Verification
These files are committed to the repository but have not been run in the Unity Editor in this environment. Validate compilation and play mode in Unity 2022.3 LTS or newer.
