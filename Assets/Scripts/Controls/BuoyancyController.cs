using UnityEngine;
using NeuroNemo.Physics;

namespace NeuroNemo.Controls
{
    /// <summary>
    /// Variable Buoyancy unit (VB). Converts a normalized buoyancy command into a change
    /// in the displaced-volume cavity, then applies the net buoyant force (Architecture
    /// §4.2: displacement volume is a primary performance parameter; buoyancy is the glider's
    /// "engine"). Pump dynamics are rate-limited so the agent must plan ahead.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public class BuoyancyController : MonoBehaviour
    {
        public VehicleProfile profile;
        [Tooltip("Water density (kg/m^3); keep consistent with HydroForces")]
        public float waterDensity = 1025f;

        [Header("State (read-only)")]
        [Range(0f, 1f)] public float cavityFraction = 0.5f; // current fill of the displacement cavity
        public float netBuoyancyN;

        private Rigidbody _rb;
        private float _commandedDelta; // [-1,1] latest command

        private void Awake()
        {
            _rb = GetComponent<Rigidbody>();
            if (profile != null) cavityFraction = profile.neutralCavityFraction;
        }

        /// <summary>Called each control tick by the active pilot (human or AI).</summary>
        public void SetCommand(float buoyancyDelta)
        {
            _commandedDelta = Mathf.Clamp(buoyancyDelta, -1f, 1f);
        }

        private void FixedUpdate()
        {
            if (profile == null) return;

            // Rate-limited pump: command drives cavity fill toward its extremes.
            float maxFractionPerS = profile.pumpRateM3PerS / Mathf.Max(profile.maxDisplacementM3, 1e-6f);
            cavityFraction = Mathf.Clamp01(cavityFraction + _commandedDelta * maxFractionPerS * Time.fixedDeltaTime);

            // Displaced volume → buoyant force; weight is mass·g. Net acts on +Y (up).
            float g = Mathf.Abs(UnityEngine.Physics.gravity.y); // ~9.81 m/s^2
            float displacedVolume = profile.maxDisplacementM3 * cavityFraction;
            float buoyantForce = waterDensity * g * displacedVolume;
            float weight = profile.massKg * g;
            netBuoyancyN = buoyantForce - weight;

            _rb.AddForce(Vector3.up * netBuoyancyN, ForceMode.Force);
        }
    }
}
