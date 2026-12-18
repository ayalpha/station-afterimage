using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;
using UnityEngine.XR.Management;
#if ENABLE_PICO_XR_SDK
using ByteDance.PICO.XR;
#endif

namespace StationAfterimage
{
    // PICO OS 6 native XR: tracked head pose and a right-hand aim ray. The SDK
    // supplies the hand pose and pinch state; the physics ray selects the room.
    public sealed class PicoSpatialInput : MonoBehaviour
    {
        private readonly Dictionary<Collider, Action> targets = new Dictionary<Collider, Action>();
        private readonly PinchSelectionGate pinch = new PinchSelectionGate();
        private Camera view;
        private LineRenderer rayLine;
        private Material rayMaterial;
        private Vector3 trackingOffset;
        private bool hasFocus = true;

        public bool IsActive { get; private set; }

        public void Initialize(Camera camera)
        {
            view = camera;
#if UNITY_ANDROID && !UNITY_EDITOR && ENABLE_PICO_XR_SDK
            XRGeneralSettings settings = XRGeneralSettings.Instance;
            IsActive = settings != null && settings.Manager != null && settings.Manager.activeLoader is PXR_Loader;
            if (!IsActive)
            {
                Debug.LogError("PICO XR loader is not active. Check Android XR Plug-in Management settings.");
                return;
            }

            view.transform.localPosition = new Vector3(0f, 1.6f, 0f);
            view.transform.localRotation = Quaternion.identity;
            gameObject.AddComponent<PXR_Manager>();
            List<XRInputSubsystem> inputs = new List<XRInputSubsystem>();
            SubsystemManager.GetSubsystems(inputs);
            bool floorOrigin = false;
            foreach (XRInputSubsystem input in inputs)
                if (input.running)
                    floorOrigin |= input.TrySetTrackingOriginMode(TrackingOriginModeFlags.Floor);
            trackingOffset = floorOrigin ? Vector3.zero : Vector3.up * 1.6f;

            rayLine = new GameObject("PICO right-hand ray").AddComponent<LineRenderer>();
            rayLine.transform.SetParent(transform, false);
            rayLine.positionCount = 2;
            rayLine.startWidth = 0.006f;
            rayLine.endWidth = 0.003f;
            rayLine.useWorldSpace = true;
            rayMaterial = new Material(Shader.Find("Sprites/Default"));
            rayLine.sharedMaterial = rayMaterial;
            rayLine.startColor = rayLine.endColor = Color.cyan;
            rayLine.enabled = false;
            Application.onBeforeRender += UpdateHeadPose;
#endif
        }

        public void Register(Collider target, Action select)
        {
            if (target != null && select != null)
                targets[target] = select;
        }

        private void UpdateHeadPose()
        {
            if (!IsActive || !hasFocus || !isActiveAndEnabled)
                return;

            InputDevice head = InputDevices.GetDeviceAtXRNode(XRNode.Head);
            bool tracked;
            if (!head.TryGetFeatureValue(CommonUsages.isTracked, out tracked) || !tracked)
                return;

            Vector3 position;
            Quaternion rotation;
            if (head.TryGetFeatureValue(CommonUsages.centerEyePosition, out position))
                view.transform.localPosition = trackingOffset + position;
            if (head.TryGetFeatureValue(CommonUsages.centerEyeRotation, out rotation))
                view.transform.localRotation = rotation;
        }

        private void Update()
        {
#if UNITY_ANDROID && !UNITY_EDITOR && ENABLE_PICO_XR_SDK
            if (!IsActive || !hasFocus)
                return;

            UpdateHeadPose();
            HandAimState aim = new HandAimState();
            HandAimStatus required = HandAimStatus.AimComputed | HandAimStatus.AimRayValid;
            bool tracked = PXR_HandTracking.GetAimState(HandType.HandRight, ref aim)
                && (aim.aimStatus & required) == required;
            bool pinching = tracked && (aim.aimStatus & HandAimStatus.AimIndexPinching) != 0;
            bool select = pinch.Update(tracked, pinching);
            rayLine.enabled = tracked;
            if (!tracked)
                return;

            Transform origin = view.transform.parent;
            Vector3 point = origin.TransformPoint(trackingOffset + aim.aimRayPose.Position.ToVector3());
            Vector3 direction = origin.TransformDirection(aim.aimRayPose.Orientation.ToQuat() * Vector3.forward);
            RaycastHit hit;
            bool hitObject = Physics.Raycast(point, direction, out hit, 8f);
            Action action;
            bool hitTarget = hitObject && targets.TryGetValue(hit.collider, out action);
            rayLine.startColor = rayLine.endColor = hitTarget ? Color.green : Color.cyan;
            rayLine.SetPosition(0, point);
            rayLine.SetPosition(1, hitObject ? hit.point : point + direction * 8f);
            if (select && hitObject && targets.TryGetValue(hit.collider, out action))
                action();
#endif
        }

        private void OnApplicationFocus(bool focused)
        {
            hasFocus = focused;
            if (!focused)
            {
                pinch.Update(false, false);
                if (rayLine != null)
                    rayLine.enabled = false;
            }
        }

        private void OnDisable()
        {
            pinch.Update(false, false);
            if (rayLine != null)
                rayLine.enabled = false;
        }

        private void OnDestroy()
        {
            Application.onBeforeRender -= UpdateHeadPose;
            if (rayMaterial != null)
                Destroy(rayMaterial);
        }
    }
}
