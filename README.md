# Station Afterimage

*The lights are out. The room remembers.*

**Station Afterimage** is an XR mystery and puzzle concept for PICO, now with a small Unity desktop prototype in source. The full-game vision: wake in a dark orbital observatory with one tool, a lens that shows what the room looked like seconds before the blackout. Piece together what failed and restore enough power to send a rescue signal.

> **Project status:** Early source prototype. Three C# files implement the puzzle rules, a past-circuit overlay, and a generated test room with desktop buttons. The puzzle rules have been compiled and tested independently. The Unity scene has not yet been run in the Editor; PICO SDK integration, XR input, and an APK are not included.

## What is implemented

- Open or close the lens to show or hide the old circuit route.
- Choose one of three relays. Incorrect choices give feedback and allow another attempt.
- Restore power through the correct relay, then activate the rescue beacon to complete the mission.
- Restart the mission, resetting the puzzle, circuit overlay, and relay/beacon colors.

The prototype reveals the circuit as an overlay across the room. It does **not** implement the movable, depth-aware lens window described in the full-game vision below.

## Open the starter

1. Clone `https://github.com/ayalpha/station-afterimage.git`.
2. Add the repository folder as a project in Unity Hub. The project targets **Unity 6.6 / 6000.6.12f1** with the built-in render pipeline.
3. Open `Assets/Scenes/StationPrototype.unity` and enter Play mode.
4. Click **Open the lens**, follow the blue route to **Center**, then click **Activate rescue beacon**. Use **Restart mission** to replay.

The scene creates its room, camera, lighting, and primitive meshes at runtime. No external art packages or paid assets are needed. Controls are desktop buttons; this starter is not yet a PICO build.

## Source map

| File | Responsibility |
| --- | --- |
| `Assets/Scripts/StationPuzzle.cs` | Engine-independent mission progression and relay rules |
| `Assets/Scripts/AfterimageLens.cs` | Reveal/hide the past circuit and notify the puzzle when it opens |
| `Assets/Scripts/StationPrototype.cs` | Create the test room and connect the controls, rules, and visual feedback |

## The full-game signature mechanic (planned)

The Afterimage Lens opens a movable window into the station's last intact moment. Inside its frame, the old room appears in depth. Outside it, the damaged room stays visible. Moving the lens lets you compare the same object across both moments and see evidence from a new angle.

In the first puzzle, a torn wall panel has taken its circuit labels with it. Through the lens, you can follow the original power line across the wall and find which relay fed the transmitter. You use that information to route power through the surviving hardware in the present. The past gives you the clue; the repair happens in the room around you.

## Planned premium features

- **Environmental puzzles.** Read damage, missing parts, and the position of machinery across both moments. Interact directly with switches and equipment to test what you learned.
- **Two looks for one room.** Give the intact observatory warm instrument light and a clear view of the planet below. After the blackout, emergency lamps, floating debris, and dead monitors show what changed.
- **Sound with a purpose.** A relay clicks from across the room, the transmitter crackles as it finds a signal, and the station's low hum returns circuit by circuit. Visual cues carry the same essential information.
- **Comfortable XR controls.** Design for seated or standing play, with controller pointing and grabbing and no required walking or forced camera movement.
- **A cinematic payoff.** Restoring the final relay sends light around the observation ring. The transmitter comes back online, you send the signal, and someone answers.

## Later gameplay milestone

The target is a complete five to eight minute mission: **one room, one lens, one repair sequence, and one ending.** First, prove that the lens is easy to pick up and read in the PICO emulator. Then make the repair playable from beginning to end and polish the lighting, sound, and feedback around each interaction.

Station Afterimage is planned for the [PICO Space Program](https://pico-space-program.devpost.com/) **Unity track**, using Unity and C#. After Editor validation, the PICO SDK, XR interaction, emulator testing, license, and APK/build instructions remain to be added before a competition-ready submission.
