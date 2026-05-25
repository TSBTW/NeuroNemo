using System;

namespace NeuroNemo.Demo
{
    /// <summary>
    /// One recorded timestep of human (or AI) play. Mirrors the schema in Architecture §5
    /// so the Python behavioral-cloning trainer can consume it directly. Serialized as JSONL
    /// (one frame per line); camera frames are saved separately and referenced by id.
    /// </summary>
    [Serializable]
    public struct DemoObservation
    {
        public float depthM;
        public float pitchDeg;
        public float rollDeg;
        public float yawDeg;
        public float ballastPct;     // cavity fraction [0,1]
        public float batteryPct;
        public float currentEstX, currentEstY, currentEstZ;
        public string cameraFrameId; // reference to the saved image, empty if none this frame
    }

    [Serializable]
    public struct DemoAction
    {
        public float buoyancyDelta; // [-1,1]
        public float yaw;           // [-1,1]
    }

    [Serializable]
    public struct DemoFrame
    {
        public long timestampMs;
        public DemoObservation obs;
        public DemoAction action;
        public float rewardSignal;  // coverage delta this frame (proxy for value)
        public string sceneId;
        public string playerIdHash; // anonymized (Architecture §16)
        public bool isExpert;
    }

    /// <summary>Per-session header written once at the top of each demo file.</summary>
    [Serializable]
    public struct DemoSessionHeader
    {
        public string sessionId;
        public string sceneId;
        public string vehicleId;
        public string playerIdHash;
        public string playerTier;   // expert | veteran | skilled | novice (§5)
        public int simSeed;
        public string neuronemoVersion;
        public string startedUtc;
    }
}
