# Station Afterimage

*The lights are out. The room remembers.*

**Station Afterimage** is a planned XR mystery and puzzle game for PICO. You wake in a dark orbital observatory with one tool: a lens that shows what the room looked like seconds before the blackout. Move the lens through the air, piece together what failed, and restore enough power to send a rescue signal.

> **Project status:** Concept only. This repository currently contains documentation. The features below are planned; there is no playable build or APK yet.

## The signature mechanic

The Afterimage Lens opens a movable window into the station's last intact moment. Inside its frame, the old room appears in depth. Outside it, the damaged room stays visible. Moving the lens lets you compare the same object across both moments and see evidence from a new angle.

In the first puzzle, a torn wall panel has taken its circuit labels with it. Through the lens, you can follow the original power line across the wall and find which relay fed the transmitter. You use that information to route power through the surviving hardware in the present. The past gives you the clue; the repair happens in the room around you.

## Planned features

- **Environmental puzzles.** Read damage, missing parts, and the position of machinery across both moments. Interact directly with switches and equipment to test what you learned.
- **Two looks for one room.** Give the intact observatory warm instrument light and a clear view of the planet below. After the blackout, emergency lamps, floating debris, and dead monitors show what changed.
- **Sound with a purpose.** A relay clicks from across the room, the transmitter crackles as it finds a signal, and the station's low hum returns circuit by circuit. Visual cues carry the same essential information.
- **Comfortable XR controls.** Design for seated or standing play, with controller pointing and grabbing and no required walking or forced camera movement.
- **A cinematic payoff.** Restoring the final relay sends light around the observation ring. The transmitter comes back online, you send the signal, and someone answers.

## First playable milestone

The target is a complete five to eight minute mission: **one room, one lens, one repair sequence, and one ending.** First, prove that the lens is easy to pick up and read in the PICO emulator. Then make the repair playable from beginning to end and polish the lighting, sound, and feedback around each interaction.

Station Afterimage is planned for the [PICO Space Program](https://pico-space-program.devpost.com/) **Unity track**, using Unity and C#. The official PICO emulator will be the first playtest target. Build and install instructions will go here when there is a playable version.
