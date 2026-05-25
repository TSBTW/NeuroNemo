using UnityEngine;
using NeuroNemo.Physics;

namespace NeuroNemo.Controls
{
    /// <summary>
    /// The vehicle "chassis": it holds the actuators (buoyancy + yaw) and pulls a
    /// <see cref="GliderCommand"/> each control tick from whatever <see cref="IGliderControlSource"/>
    /// is currently driving — human, AI, or demo replay. The vehicle is pilot-agnostic,
    /// which is what guarantees human↔AI policy transfer (Architecture §20.1).
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public class GliderVehicle : MonoBehaviour
    {
        public VehicleProfile profile;
        public BuoyancyController buoyancy;
        public YawController yaw;

        [Tooltip("The active pilot. Assign a HumanControlSource, AgentController, or DemoPlayer.")]
        public MonoBehaviour controlSourceBehaviour; // must implement IGliderControlSource

        private IGliderControlSource _source;

        [Header("Last command (read-only)")]
        public GliderCommand lastCommand;

        private void Awake()
        {
            _source = controlSourceBehaviour as IGliderControlSource;
            if (_source == null)
                Debug.LogWarning($"[GliderVehicle] No valid IGliderControlSource on {name}; glider will hold neutral.");

            if (profile != null)
            {
                if (buoyancy != null) buoyancy.profile = profile;
                if (yaw != null) yaw.profile = profile;
            }
        }

        /// <summary>Allows hot-swapping the pilot at runtime (e.g. hand control to the AI).</summary>
        public void SetControlSource(IGliderControlSource source) => _source = source;

        private void FixedUpdate()
        {
            GliderCommand cmd = (_source != null ? _source.GetCommand() : GliderCommand.Neutral).Clamped();
            lastCommand = cmd;

            if (buoyancy != null) buoyancy.SetCommand(cmd.BuoyancyDelta);
            if (yaw != null) yaw.SetCommand(cmd.Yaw);
        }
    }
}
