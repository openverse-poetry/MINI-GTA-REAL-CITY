# MINI GTA: REAL CITY

Starter Roblox Studio project for a large, realistic-style city prototype.

## Included
- `src/CityGenerator.server.lua` — roads, sidewalks, buildings, and streetlights.
- `src/VehicleSystem.server.lua` — placeholder vehicle model (not yet physics-drivable).
- `src/MoneySystem.server.lua` — server-owned Cash leaderstat and reward event.
- `src/MissionSystem.server.lua` — simple proximity mission and reward.
- `INSTALL_AND_RUN.bat` — downloads the repository and opens Roblox Studio.

## Setup
1. Run `INSTALL_AND_RUN.bat` on Windows.
2. In Roblox Studio, create four Scripts under **ServerScriptService**: CityGenerator, VehicleSystem, MoneySystem, MissionSystem.
3. Copy each matching file from `src` into its Script.
4. Press **Play** and check **View → Output**.

**Important:** a normal .bat file cannot securely inject scripts into an already-open Roblox Studio session. The BAT downloads the project and launches Studio; the one-time script placement is described in `INSTALL_GUIDE.md`.

This is a prototype foundation, not a finished GTA-scale game.