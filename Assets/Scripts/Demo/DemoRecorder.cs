using System;
using System.IO;
using System.Text;
using UnityEngine;
using NeuroNemo.Controls;

namespace NeuroNemo.Demo
{
    /// <summary>
    /// Records human (or AI) play as a JSONL stream of <see cref="DemoFrame"/> for the
    /// imitation-learning pipeline (Architecture §5). Every session a player plays becomes
    /// a labeled demonstration — "human play is not just a game" (§20.3).
    ///
    /// v1 writes JSONL; the Python side batches JSONL → NPZ for training. Camera-frame
    /// capture is stubbed (TODO) — wire to StereoCam once sensors land.
    ///
    /// Output: {persistentDataPath}/demos/{sessionId}.jsonl
    /// </summary>
    [RequireComponent(typeof(GliderVehicle))]
    public class DemoRecorder : MonoBehaviour
    {
        [Header("Session")]
        public string sceneId = "reef_generic_001";
        public string playerIdHash = "anonymous";
        public string playerTier = "novice";
        public bool isExpert = false;
        public int simSeed = 0;

        [Header("Recording")]
        [Tooltip("Record at this fixed rate (Hz). Decouples logging from frame rate.")]
        public float recordHz = 10f;
        public bool recording = false;

        private GliderVehicle _vehicle;
        private Rigidbody _rb;
        private BuoyancyController _buoyancy;
        private StreamWriter _writer;
        private string _sessionId;
        private float _accum;
        private long _startMs;

        private void Awake()
        {
            _vehicle = GetComponent<GliderVehicle>();
            _rb = GetComponent<Rigidbody>();
            _buoyancy = GetComponent<BuoyancyController>();
        }

        public void StartRecording()
        {
            _sessionId = $"{sceneId}_{DateTime.UtcNow:yyyyMMdd_HHmmss}_{UnityEngine.Random.Range(1000, 9999)}";
            string dir = Path.Combine(Application.persistentDataPath, "demos");
            Directory.CreateDirectory(dir);
            string path = Path.Combine(dir, _sessionId + ".jsonl");

            _writer = new StreamWriter(path, append: false, Encoding.UTF8);
            _startMs = NowMs();

            var header = new DemoSessionHeader
            {
                sessionId = _sessionId,
                sceneId = sceneId,
                vehicleId = _vehicle != null && _vehicle.profile != null ? _vehicle.profile.vehicleId : "unknown",
                playerIdHash = playerIdHash,
                playerTier = playerTier,
                simSeed = simSeed,
                neuronemoVersion = Application.version,
                startedUtc = DateTime.UtcNow.ToString("o")
            };
            _writer.WriteLine(JsonUtility.ToJson(header));
            _writer.Flush();

            recording = true;
            Debug.Log($"[DemoRecorder] Recording → {path}");
        }

        public void StopRecording()
        {
            recording = false;
            _writer?.Flush();
            _writer?.Dispose();
            _writer = null;
            Debug.Log($"[DemoRecorder] Stopped session {_sessionId}");
        }

        private void FixedUpdate()
        {
            if (!recording || _writer == null) return;

            _accum += Time.fixedDeltaTime;
            float interval = 1f / Mathf.Max(recordHz, 1f);
            if (_accum < interval) return;
            _accum -= interval;

            Vector3 euler = transform.rotation.eulerAngles;
            float depth = Mathf.Max(0f, -transform.position.y);

            var frame = new DemoFrame
            {
                timestampMs = NowMs() - _startMs,
                obs = new DemoObservation
                {
                    depthM = depth,
                    pitchDeg = Mathf.DeltaAngle(0f, euler.x),
                    rollDeg = Mathf.DeltaAngle(0f, euler.z),
                    yawDeg = Mathf.DeltaAngle(0f, euler.y),
                    ballastPct = _buoyancy != null ? _buoyancy.cavityFraction : 0f,
                    batteryPct = 1f, // TODO: wire to an energy model
                    currentEstX = 0f, currentEstY = 0f, currentEstZ = 0f, // TODO: from CurrentField
                    cameraFrameId = "" // TODO: capture from StereoCam
                },
                action = new DemoAction
                {
                    buoyancyDelta = _vehicle != null ? _vehicle.lastCommand.BuoyancyDelta : 0f,
                    yaw = _vehicle != null ? _vehicle.lastCommand.Yaw : 0f
                },
                rewardSignal = 0f, // TODO: coverage delta from CoverageGrid
                sceneId = sceneId,
                playerIdHash = playerIdHash,
                isExpert = isExpert
            };

            _writer.WriteLine(JsonUtility.ToJson(frame));
        }

        private void OnDisable()
        {
            if (recording) StopRecording();
        }

        private static long NowMs() => DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
    }
}
