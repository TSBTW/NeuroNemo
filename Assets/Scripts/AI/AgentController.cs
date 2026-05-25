using UnityEngine;
using NeuroNemo.Controls;
using NeuroNemo.Physics;

#if NEURONEMO_MLAGENTS
using Unity.MLAgents;
using Unity.MLAgents.Actuators;
using Unity.MLAgents.Sensors;
#endif

namespace NeuroNemo.AI
{
    /// <summary>
    /// The AI pilot. It implements the SAME <see cref="IGliderControlSource"/> the human
    /// uses, so a policy trained here transfers without interface changes (Architecture
    /// §20.1) and a BC checkpoint warm-starts RL (§5).
    ///
    /// Compiles in two modes:
    ///  • NEURONEMO_MLAGENTS defined (ML-Agents package present): full Agent with
    ///    observations + continuous actions [Δbuoyancy, yaw].
    ///  • Otherwise: a harmless heuristic stub so the project always builds.
    /// </summary>
#if NEURONEMO_MLAGENTS
    [RequireComponent(typeof(Rigidbody))]
    public class AgentController : Agent, IGliderControlSource
    {
        [Header("Wiring")]
        public VehicleProfile profile;
        public Missions.CoverageGrid coverage;

        private Rigidbody _rb;
        private GliderCommand _latest = GliderCommand.Neutral;

        public override void Initialize()
        {
            _rb = GetComponent<Rigidbody>();
        }

        public override void CollectObservations(VectorSensor sensor)
        {
            // Proprioception (Architecture §3.5 observations). Visual obs come from a
            // CameraSensor / RenderTexture sensor added in the Editor.
            Vector3 euler = transform.rotation.eulerAngles;
            sensor.AddObservation(Mathf.Max(0f, -transform.position.y));        // depth
            sensor.AddObservation(Mathf.DeltaAngle(0f, euler.x) / 180f);        // pitch
            sensor.AddObservation(Mathf.DeltaAngle(0f, euler.z) / 180f);        // roll
            sensor.AddObservation(Mathf.DeltaAngle(0f, euler.y) / 180f);        // yaw
            sensor.AddObservation(transform.InverseTransformDirection(_rb.velocity)); // body-frame vel (3)
            sensor.AddObservation(_rb.angularVelocity);                          // (3)
            sensor.AddObservation(coverage != null ? coverage.CoverageFraction : 0f);
        }

        public override void OnActionReceived(ActionBuffers actions)
        {
            var c = actions.ContinuousActions;
            _latest = new GliderCommand
            {
                BuoyancyDelta = c.Length > 0 ? c[0] : 0f,
                Yaw = c.Length > 1 ? c[1] : 0f
            }.Clamped();

            // TODO: reward shaping via RewardShaper (coverage gain, attitude, clearance, energy).
        }

        public override void Heuristic(in ActionBuffers actionsOut)
        {
            // Lets a human drive the Agent for demo capture / debugging.
            var c = actionsOut.ContinuousActions;
            c[0] = Input.GetAxis("Vertical");
            c[1] = Input.GetAxis("Horizontal");
        }

        // IGliderControlSource bridge: ML-Agents pushes actions; the vehicle pulls commands.
        public GliderCommand GetCommand() => _latest;
    }
#else
    [RequireComponent(typeof(Rigidbody))]
    public class AgentController : MonoBehaviour, IGliderControlSource
    {
        [Header("Wiring")]
        public VehicleProfile profile;

        // Stub policy until the ML-Agents package is installed (see Docs/SETUP.md).
        // Holds neutral; replace with a loaded ONNX policy or enable NEURONEMO_MLAGENTS.
        public GliderCommand GetCommand() => GliderCommand.Neutral;
    }
#endif
}
