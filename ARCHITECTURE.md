# Architecture

CityBootstrap is the composition root. It creates and connects CityGenerator, PlayerController, ThirdPersonCamera, ArcadeCarController, GameEconomy, MissionSystem and GameHUD.

- CityGenerator: deterministic grid roads, sidewalks and buildings.
- PlayerController: CharacterController movement, sprint and jump.
- ThirdPersonCamera: mouse orbit and follow camera.
- ArcadeCarController: simple arcade driving and enter/exit.
- GameEconomy: in-memory cash balance and reward event.
- MissionSystem: proximity delivery objective and cooldown.
- GameHUD: on-screen cash, controls and mission hint.

Primitive geometry keeps the project self-contained. This offline prototype uses Unity's legacy Input Manager and is not a networked or cheat-resistant multiplayer economy. Future extension points: persistence, WheelCollider vehicle physics, traffic/police AI, modular art prefabs and optimization.
