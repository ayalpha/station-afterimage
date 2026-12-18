using System;
using UnityEngine;

namespace StationAfterimage
{
    // The first prototype reveals a past-circuit overlay. A movable spatial
    // window is a later milestone, not part of this component yet.
    public sealed class AfterimageLens : MonoBehaviour
    {
        private GameObject pastCircuit;

        public bool IsOpen { get; private set; }
        public event Action Revealed;

        public void Initialize(GameObject circuit)
        {
            pastCircuit = circuit;
            SetVisible(false);
        }

        public void Toggle()
        {
            SetVisible(!IsOpen);
        }

        public void SetVisible(bool visible)
        {
            bool opening = visible && !IsOpen;
            IsOpen = visible;

            if (pastCircuit != null)
                pastCircuit.SetActive(visible);

            if (opening && Revealed != null)
                Revealed();
        }
    }
}
