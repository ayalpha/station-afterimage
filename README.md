# Station Afterimage

*The lights are out. The room remembers.*

**Station Afterimage** is an XR mystery and puzzle concept for PICO, now with a small Unity source prototype and PICO OS 6 hand-input integration. The full-game vision: wake in a dark orbital observatory with one tool, a lens that shows what the room looked like seconds before the blackout. Piece together what failed and restore enough power to send a rescue signal.

> **Project status:** Early source integration. The project references the official PICO Unity SDK and includes tracked-camera and hand-ray input code plus Android XR loader settings. The puzzle rules and pinch selection gate have been compiled and tested independently. Unity package import, full Editor compilation, and PICO emulator/device behavior remain unverified. There is no APK yet.

## What is implemented

- Open or close the lens to show or hide the old circuit route.
- Choose one of three relays. Incorrect choices give feedback and allow another attempt.
- Restore power through the correct relay, then activate the rescue beacon to complete the mission.
- Restart the mission, resetting the puzzle, circuit overlay, and relay/beacon colors.
- PICO input code uses the SDK's right-hand aim pose and index-pinch state to select the lens switch, relays, beacon, and reset in 3D. The ray turns green over a selectable target.
- The native XR camera follows the tracked head pose. World labels show the objective and controls; desktop buttons remain available in the Editor.
- Selection requires release after tracking acquisition or loss, preventing a held pinch from immediately activating a target on reacquisition.

The prototype reveals the circuit as an overlay across the room. It does **not** implement the movable, depth-aware lens window described in the full-game vision below.

## Open the starter

1. Clone `https://github.com/ayalpha/station-afterimage.git`.
2. Add the repository folder as a project in Unity Hub. The project targets **Unity 6.6 / 6000.6.12f1** with the built-in render pipeline. Let Unity resolve the pinned SDK and Unity packages before opening the scene.
3. Open `Assets/Scenes/StationPrototype.unity` and enter Play mode.
4. Click **Open the lens**, follow the blue route to **Center**, then click **Activate rescue beacon**. Use **Restart mission** to replay.

The scene creates its room, camera, lighting, and primitive meshes at runtime. No external art packages or paid assets are needed.

## PICO OS 6 integration

The package dependency is `com.bytedance.pico.xr`, version **6.3.2** at official SDK commit [`a4010e7`](https://github.com/Pico-Developer/PICO-Unity-SDK/tree/a4010e79840d27b66e1dc564784217f7a1ea6654/XR). It is pinned to that public source commit for reproducibility. The integration uses the current `ByteDance.PICO.XR` namespace. Package versions and XR configuration follow the [official PICOXR project template](https://github.com/Pico-Developer/PICO-Unity-Project-Templates/tree/efae9a630179730a8b3bd52aaa3e569f7b19a23d/PICOXR).

- **Mode:** Native XR / Full Space, selected by `Assets/XR/PXR_Settings.asset`. Shared Space and passthrough are not enabled.
- **Provider:** Android XR Plug-in Management selects `PXR_Loader`; `EditorBuildSettings.asset` registers the provider and PICO settings. Standalone Editor XR loading is disabled.
- **Hands:** `Assets/Resources/PXR_ProjectSetting.asset` enables hand tracking. `PicoSpatialInput.cs` reads `PXR_HandTracking.GetAimState`, checks computed/valid ray flags, converts the SDK's pose, and selects registered colliders on a new index pinch.
- **View:** A main camera under `PXR_Manager` follows the HMD pose, using floor tracking where available and a consistent standing-height offset otherwise.

For native input, the next validation step is to import and build the Android project with Unity's Android Build Support, then install it on a compatible PICO OS 6 emulator/device with hand tracking enabled. Confirm the emulator's ABI support against the ARM64 template target before building. Aim the right hand at **LENS** and pinch, select **CENTER**, then aim at **BEACON** and pinch. **RESET** restarts the puzzle. This flow is implemented in source but has not been observed running on PICO yet.

## Source map

| File | Responsibility |
| --- | --- |
| `Assets/Scripts/StationPuzzle.cs` | Engine-independent mission progression and relay rules |
| `Assets/Scripts/AfterimageLens.cs` | Reveal/hide the past circuit and notify the puzzle when it opens |
| `Assets/Scripts/StationPrototype.cs` | Create the test room and connect the controls, rules, and visual feedback |
| `Assets/Scripts/PicoSpatialInput.cs` | PICO XR loader detection, tracked camera, SDK hand ray, and pinch-driven collider selection |
| `Assets/Scripts/PinchSelectionGate.cs` | Require a fresh pinch and suppress selection during tracking loss/reacquisition |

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

Station Afterimage is planned for the [PICO Space Program](https://pico-space-program.devpost.com/) **Unity track**, using Unity and C#. Editor/package validation, emulator testing, a license, and APK/build instructions remain to be completed before a competition-ready submission.
