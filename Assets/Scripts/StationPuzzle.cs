namespace StationAfterimage
{
    public enum MissionStage
    {
        FindClue,
        RestorePower,
        SendSignal,
        Complete
    }

    public enum Relay
    {
        Port,
        Center,
        Starboard
    }

    public enum RelayResult
    {
        NotReady,
        Incorrect,
        PowerRestored
    }

    // Engine-independent rules: the lens reveals a clue, the correct relay
    // restores power, and only then can the player activate the beacon.
    public sealed class StationPuzzle
    {
        public MissionStage Stage { get; private set; }

        public string Objective
        {
            get
            {
                switch (Stage)
                {
                    case MissionStage.FindClue:
                        return "Open the lens to reveal the old power route.";
                    case MissionStage.RestorePower:
                        return "Follow the illuminated route to the correct relay.";
                    case MissionStage.SendSignal:
                        return "Power restored. Activate the rescue beacon.";
                    default:
                        return "Signal received. Rescue is on its way.";
                }
            }
        }

        public StationPuzzle()
        {
            Reset();
        }

        public bool DiscoverClue()
        {
            if (Stage != MissionStage.FindClue)
                return false;

            Stage = MissionStage.RestorePower;
            return true;
        }

        public RelayResult SelectRelay(Relay relay)
        {
            if (Stage != MissionStage.RestorePower)
                return RelayResult.NotReady;

            if (relay != Relay.Center)
                return RelayResult.Incorrect;

            Stage = MissionStage.SendSignal;
            return RelayResult.PowerRestored;
        }

        public bool ActivateBeacon()
        {
            if (Stage != MissionStage.SendSignal)
                return false;

            Stage = MissionStage.Complete;
            return true;
        }

        public void Reset()
        {
            Stage = MissionStage.FindClue;
        }
    }
}
