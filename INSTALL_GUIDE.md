# Roblox Studio installation

1. Open Roblox Studio and your place.
2. In Explorer, right-click **ServerScriptService** → Insert Object → **Script**.
3. Create four Scripts named exactly: CityGenerator, MoneySystem, MissionSystem, VehicleSystem.
4. Copy the complete contents of the matching `src/*.lua` files into those Scripts.
5. Press **Play** and inspect **View → Output**.

The city is generated at runtime under Workspace/GeneratedCity. If you see duplicate maps, make sure only one CityGenerator Script exists.

The vehicle is currently a visual placeholder, not a fully drivable car. The map uses many anchored Parts; reduce BLOCKS in CityGenerator if Studio runs slowly.