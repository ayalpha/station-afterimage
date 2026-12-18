namespace StationAfterimage
{
    // One selection per pinch. Tracking acquisition must first observe an open
    // hand, so a held pinch cannot accidentally activate a target after a pause.
    public sealed class PinchSelectionGate
    {
        private bool needsRelease = true;

        public bool Update(bool tracked, bool pinching)
        {
            if (!tracked)
            {
                needsRelease = true;
                return false;
            }

            if (!pinching)
            {
                needsRelease = false;
                return false;
            }

            if (needsRelease)
                return false;

            needsRelease = true;
            return true;
        }
    }
}
