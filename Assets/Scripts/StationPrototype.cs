using System;
using System.Collections.Generic;
using UnityEngine;

namespace StationAfterimage
{
    // Builds the test room and connects both PICO OS 6 hand-ray selection and
    // desktop Editor buttons to the same puzzle rules.
    public sealed class StationPrototype : MonoBehaviour
    {
        private readonly StationPuzzle puzzle = new StationPuzzle();
        private readonly List<Material> materials = new List<Material>();
        private readonly Color idleColor = new Color(0.12f, 0.24f, 0.3f);
        private readonly Color poweredColor = new Color(0.15f, 0.9f, 0.65f);
        private AfterimageLens lens;
        private PicoSpatialInput spatialInput;
        private TextMesh worldStatus;
        private Material centerRelay;
        private Material beacon;
        private string feedback = "The transmitter is offline. Recover its power route.";
        private GUIStyle heading;
        private GUIStyle body;

        private void Awake()
        {
            GameObject cameraObject = new GameObject("Prototype Camera");
            cameraObject.transform.SetParent(transform, false);
            cameraObject.transform.position = new Vector3(0f, 2f, -6f);
            cameraObject.transform.LookAt(new Vector3(0f, 1.4f, 3.5f));
            Camera view = cameraObject.AddComponent<Camera>();
            cameraObject.tag = "MainCamera";
            view.clearFlags = CameraClearFlags.SolidColor;
            view.backgroundColor = new Color(0.015f, 0.025f, 0.045f);
            view.fieldOfView = 55f;
            spatialInput = gameObject.AddComponent<PicoSpatialInput>();
            spatialInput.Initialize(view);

            GameObject lightObject = new GameObject("Emergency Light");
            lightObject.transform.SetParent(transform, false);
            lightObject.transform.rotation = Quaternion.Euler(35f, -30f, 0f);
            Light roomLight = lightObject.AddComponent<Light>();
            roomLight.type = LightType.Directional;
            roomLight.color = new Color(0.65f, 0.8f, 1f);
            roomLight.intensity = 1.3f;
            RenderSettings.ambientLight = new Color(0.12f, 0.15f, 0.2f);

            Block("Floor", new Vector3(0f, -0.2f, 2f), new Vector3(8f, 0.2f, 9f), idleColor);
            Block("Back wall", new Vector3(0f, 1.5f, 5f), new Vector3(8f, 3.4f, 0.2f), idleColor);
            Block("Relay port", new Vector3(-2f, 1f, 3.8f), new Vector3(0.9f, 0.7f, 0.5f), idleColor, () => SelectRelay(Relay.Port));
            centerRelay = Block("Relay center", new Vector3(0f, 1f, 3.8f), new Vector3(0.9f, 0.7f, 0.5f), idleColor, () => SelectRelay(Relay.Center));
            Block("Relay starboard", new Vector3(2f, 1f, 3.8f), new Vector3(0.9f, 0.7f, 0.5f), idleColor, () => SelectRelay(Relay.Starboard));
            beacon = Shape("Rescue beacon", PrimitiveType.Sphere, new Vector3(0f, 2.8f, 4f), Vector3.one * 0.45f, idleColor, transform, ActivateBeacon);

            GameObject pastCircuit = new GameObject("Past circuit overlay");
            pastCircuit.transform.SetParent(transform, false);
            Color pastColor = new Color(0.2f, 0.8f, 1f);
            Shape("Old supply line", PrimitiveType.Cube, new Vector3(1f, 2.3f, 3.45f), new Vector3(2.1f, 0.08f, 0.08f), pastColor, pastCircuit.transform);
            Shape("Route to center relay", PrimitiveType.Cube, new Vector3(0f, 1.8f, 3.45f), new Vector3(0.08f, 1.05f, 0.08f), pastColor, pastCircuit.transform);

            lens = gameObject.AddComponent<AfterimageLens>();
            lens.Initialize(pastCircuit);
            lens.Revealed += RevealClue;

            Block("Lens switch", new Vector3(-1.1f, 1.8f, 2.4f), Vector3.one * 0.25f, pastColor, lens.Toggle);
            Block("Reset switch", new Vector3(1.1f, 1.8f, 2.4f), Vector3.one * 0.25f, new Color(0.95f, 0.5f, 0.15f), ResetMission);
            Label("LENS", new Vector3(-1.1f, 2.1f, 2.4f));
            Label("RESET", new Vector3(1.1f, 2.1f, 2.4f));
            Label("PORT", new Vector3(-2f, 0.5f, 3.45f));
            Label("CENTER", new Vector3(0f, 0.5f, 3.45f));
            Label("STARBOARD", new Vector3(2f, 0.5f, 3.45f));
            Label("BEACON", new Vector3(0f, 3.2f, 3.5f));
            worldStatus = Label("", new Vector3(0f, 2.7f, 2.3f));
            worldStatus.characterSize = 0.045f;
            RefreshStatus();
        }

        private TextMesh Label(string text, Vector3 position)
        {
            GameObject item = new GameObject(text + " label");
            item.transform.SetParent(transform, false);
            item.transform.localPosition = position;
            TextMesh label = item.AddComponent<TextMesh>();
            label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            label.fontSize = 40;
            label.characterSize = 0.08f;
            label.anchor = TextAnchor.MiddleCenter;
            label.alignment = TextAlignment.Center;
            label.text = text;
            item.GetComponent<Renderer>().sharedMaterial = label.font.material;
            return label;
        }

        private Material Block(string label, Vector3 position, Vector3 size, Color color, Action select = null)
        {
            return Shape(label, PrimitiveType.Cube, position, size, color, transform, select);
        }

        private Material Shape(string label, PrimitiveType type, Vector3 position, Vector3 size, Color color, Transform parent, Action select = null)
        {
            GameObject item = GameObject.CreatePrimitive(type);
            item.name = label;
            item.transform.SetParent(parent, false);
            item.transform.localPosition = position;
            item.transform.localScale = size;
            if (parent != transform)
                item.GetComponent<Collider>().enabled = false;
            Material material = new Material(Shader.Find("Standard"));
            material.color = color;
            item.GetComponent<Renderer>().sharedMaterial = material;
            materials.Add(material);
            spatialInput.Register(item.GetComponent<Collider>(), select);
            return material;
        }

        private void RevealClue()
        {
            if (puzzle.DiscoverClue())
                feedback = "The blue line is the intact circuit. Trace where it ends.";
            RefreshStatus();
        }

        private void SelectRelay(Relay relay)
        {
            RelayResult result = puzzle.SelectRelay(relay);
            if (result == RelayResult.Incorrect)
                feedback = "That relay is disconnected. Check the past circuit again.";
            else if (result == RelayResult.PowerRestored)
            {
                centerRelay.color = poweredColor;
                feedback = "The center relay is live. The rescue beacon has power.";
            }
            RefreshStatus();
        }

        private void ActivateBeacon()
        {
            if (!puzzle.ActivateBeacon())
                return;

            beacon.color = poweredColor;
            feedback = "Rescue signal received. Mission complete.";
            RefreshStatus();
        }

        private void ResetMission()
        {
            puzzle.Reset();
            lens.SetVisible(false);
            centerRelay.color = idleColor;
            beacon.color = idleColor;
            feedback = "The transmitter is offline. Recover its power route.";
            RefreshStatus();
        }

        private void RefreshStatus()
        {
            if (worldStatus != null)
                worldStatus.text = puzzle.Objective + "\n" + feedback + "\nRight hand: aim, then pinch to select.";
        }

        private void OnGUI()
        {
            if (spatialInput != null && spatialInput.IsActive)
                return;

            if (heading == null)
            {
                heading = new GUIStyle(GUI.skin.label) { fontSize = 22, fontStyle = FontStyle.Bold, wordWrap = true };
                body = new GUIStyle(GUI.skin.label) { fontSize = 14, wordWrap = true };
            }

            GUILayout.BeginArea(new Rect(16f, 16f, Mathf.Min(400f, Screen.width - 32f), Screen.height - 32f), GUI.skin.box);
            GUILayout.Label("STATION AFTERIMAGE", heading);
            GUILayout.Label("Desktop puzzle prototype", body);
            GUILayout.Space(12f);
            GUILayout.Label(puzzle.Objective, body);
            GUILayout.Space(12f);

            if (GUILayout.Button(lens.IsOpen ? "Close the lens" : "Open the lens", GUILayout.Height(34f)))
                lens.Toggle();

            GUILayout.Label("Relays (left to right):", body);
            bool previousEnabled = GUI.enabled;
            GUI.enabled = previousEnabled && puzzle.Stage == MissionStage.RestorePower;
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Port", GUILayout.Height(32f))) SelectRelay(Relay.Port);
            if (GUILayout.Button("Center", GUILayout.Height(32f))) SelectRelay(Relay.Center);
            if (GUILayout.Button("Starboard", GUILayout.Height(32f))) SelectRelay(Relay.Starboard);
            GUILayout.EndHorizontal();

            GUI.enabled = previousEnabled && puzzle.Stage == MissionStage.SendSignal;
            if (GUILayout.Button("Activate rescue beacon", GUILayout.Height(34f)))
                ActivateBeacon();
            GUI.enabled = previousEnabled;

            GUILayout.Space(12f);
            GUILayout.Label(feedback, body);
            GUILayout.Space(12f);
            if (GUILayout.Button("Restart mission", GUILayout.Height(30f)))
                ResetMission();
            GUILayout.EndArea();
        }

        private void OnDestroy()
        {
            if (lens != null)
                lens.Revealed -= RevealClue;

            foreach (Material material in materials)
                Destroy(material);
        }
    }
}
