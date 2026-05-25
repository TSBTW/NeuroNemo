using UnityEngine;

namespace NeuroNemo.Controls
{
    /// <summary>
    /// Human pilot input. Produces exactly the same <see cref="GliderCommand"/> the AI emits,
    /// so demonstrations recorded from humans are directly usable for behavioral cloning
    /// (Architecture §5). Uses the legacy Input axes by default; swap for the new Input
    /// System or a UI slider/touch binding for the game build.
    /// </summary>
    public class HumanControlSource : MonoBehaviour, IGliderControlSource
    {
        [Header("Bindings (legacy input)")]
        public string buoyancyAxis = "Vertical";   // W/S or up/down
        public string yawAxis = "Horizontal";      // A/D or left/right

        [Tooltip("Invert buoyancy so 'up' raises the glider")]
        public bool invertBuoyancy = false;

        public GliderCommand GetCommand()
        {
            float b = SafeAxis(buoyancyAxis);
            if (invertBuoyancy) b = -b;
            float y = SafeAxis(yawAxis);
            return new GliderCommand { BuoyancyDelta = b, Yaw = y };
        }

        private static float SafeAxis(string axis)
        {
            if (string.IsNullOrEmpty(axis)) return 0f;
            try { return Input.GetAxis(axis); }
            catch { return 0f; } // axis not defined in Input Manager yet
        }
    }
}
