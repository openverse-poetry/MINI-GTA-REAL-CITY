# ZAVRIK CITY — Expansion Milestone 04: Living City

## Population

- 20 named residents are spawned into the central town.
- 45 wildlife agents are spawned across the 6 × 6 km prototype world, with the first group placed near the starting area.
- Residents have one of eight roles: shopkeeper, builder, doctor, mechanic, courier, student, security or resident.
- Animals include wolves, bears, foxes, hares, deer, boars and birds.

## Daily schedule

A shared city clock advances through a 24-hour day in 24 real-time minutes. Resident schedules use the clock:

| In-game time | Resident routine |
|---|---|
| 22:00–05:30 | Sleep at home |
| 05:30–07:00 | Get ready at home |
| 07:00–08:00 | Commute to work |
| 08:00–12:00 | Work / study / duty |
| 12:00–13:00 | Lunch |
| 13:00–17:30 | Return to work |
| 17:30–20:30 | Leisure |
| 20:30–22:00 | Go home |

Animal activity depends on species and time of day. Most animals rest at night; wolves and foxes remain active. Wildlife agents alternate roaming, grazing and drinking, flee from the player when startled, and territorial species approach and warn the player rather than silently disappearing. Animals can be fed and temporarily become familiar with the player.

## Animation and interaction

- Residents use procedural limb, arm and torso motion while walking, face the player nearby and pause when spoken to.
- Animals use procedural leg motion; birds flap their wings and grazing/drinking animals dip their heads.
- `T` talks to a nearby resident. The conversation reports their role and current routine.
- `R` feeds a nearby animal for $10. Fed animals temporarily follow the player.
- `H` remains the hunting interaction.
- The HUD shows current city time and resident count; proximity prompts display nearby people and animals.
- Dynamic lighting follows the shared day/night cycle.

## Implementation notes

This milestone uses runtime-created primitive meshes and procedural transform animation. It does not require external character assets or a baked NavMesh. Steering is lightweight and uses Unity physics queries; complex navigation around all buildings, combat/health for dangerous animals, voiced dialogue, schedules for every individual business and professional animation rigs are future upgrades. This code has not been run through the Unity Editor or a player build in this environment; validate scripts and controls in Unity 2022.3 LTS or newer.
