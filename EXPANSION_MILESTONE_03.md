# ZAVRIK CITY — Expansion Milestone 03

## Implemented

1. **Vehicle camera and streaming handoff** — entering a car redirects the camera and world chunk streamer to the car. Police pursuit follows the active car. Exiting restores the player as the active target.
2. **Property interface** — press B to buy a house, garage, shop, gas station or factory. Owned businesses pay passive income each in-game minute.
3. **Vehicle dealership** — press V to browse the runtime vehicle catalog, purchase vehicles and spawn them beside the player. Vehicle speed and acceleration are derived from the selected catalog entry.
4. **Survival gameplay** — hunger, thirst and energy decrease over time. At critical levels they reduce movement speed; critical energy also prevents jumping. The B panel sells food and water and provides rest.
5. **Job selection and shifts** — use the B panel to select one of seven jobs and start/end shifts. F2 pays the configured reward while on shift.
6. **HUD and phone context** — the HUD displays cash, wanted stars, needs and current job. P still opens the ZAVRIK OS status screen.
7. **Police pursuit handoff** — the police AI target changes from the player to the currently driven vehicle and back on exit.
8. **Expanded save data** — F5/F9 now persist player position, cash, survival needs, wanted level, job selection/task count, owned properties and hunting/fishing counters.

## Controls

| Key | Action |
|---|---|
| WASD | Walk / drive |
| Shift | Sprint |
| Space | Jump |
| E | Enter / exit nearby vehicle |
| B | Properties, jobs and survival services |
| V | Vehicle dealership |
| P | ZAVRIK OS phone |
| F | Complete delivery near the marker |
| F1 / F2 | Start/end shift / complete job task |
| H / G | Hunt / fish |
| K | Simulate a minor crime |
| F5 / F9 | Save / load |

## Notes

- The 6 × 6 km world is a streamed procedural placeholder, not a handcrafted or geographically accurate city.
- Vehicle dealership models, police patrols and wildlife are still primitive placeholders.
- Vehicle physics and police pursuit are arcade prototypes, not production simulation.
- Save data is local to the running Unity installation through PlayerPrefs.
- No Unity Editor/player build was run as part of this source update. Validate in Unity 2022.3 LTS or newer, especially the Console and Input Manager configuration.
