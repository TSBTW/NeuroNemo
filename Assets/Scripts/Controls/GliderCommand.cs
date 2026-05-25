namespace NeuroNemo.Controls
{
    /// <summary>
    /// The complete low-level command for the glider. This is the SINGLE control
    /// surface shared by human players and the AI agent — guaranteeing policy transfer
    /// (Architecture §20.1: "Keep control interface identical for human & AI").
    ///
    /// Both values are normalized to [-1, 1] so the same policy network and the same
    /// input bindings drive the vehicle regardless of pilot.
    /// </summary>
    public struct GliderCommand
    {
        /// <summary>
        /// Change in buoyancy. -1 = pump to maximum negative (sink),
        /// 0 = hold neutral, +1 = pump to maximum positive (rise).
        /// Interpreted by <see cref="BuoyancyController"/> as a target rate or setpoint.
        /// </summary>
        public float BuoyancyDelta;

        /// <summary>
        /// Yaw command. -1 = full left, 0 = straight, +1 = full right.
        /// Interpreted by <see cref="YawController"/> as tail amplitude / deflection.
        /// </summary>
        public float Yaw;

        public static GliderCommand Neutral => new GliderCommand { BuoyancyDelta = 0f, Yaw = 0f };

        public GliderCommand Clamped()
        {
            return new GliderCommand
            {
                BuoyancyDelta = UnityEngine.Mathf.Clamp(BuoyancyDelta, -1f, 1f),
                Yaw = UnityEngine.Mathf.Clamp(Yaw, -1f, 1f)
            };
        }
    }

    /// <summary>
    /// Anything that can produce a <see cref="GliderCommand"/> — a human input handler,
    /// the ML-Agents policy, a scripted demo replayer, or a test harness.
    /// The vehicle never knows or cares which one is driving.
    /// </summary>
    public interface IGliderControlSource
    {
        GliderCommand GetCommand();
    }
}
