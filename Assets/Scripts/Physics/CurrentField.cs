using UnityEngine;

namespace NeuroNemo.Physics
{
    /// <summary>
    /// Depth-dependent ocean current field (Architecture §3.1). v1 is a simple analytic
    /// field (uniform drift + depth shear + optional sinusoidal surge); v2 can swap in
    /// sampled vector fields from Lingbot site metadata or CFD-derived flow.
    ///
    /// Returns water velocity in world space at a given position; HydroForces subtracts
    /// this from the body velocity to get flow-relative velocity.
    /// </summary>
    public class CurrentField : MonoBehaviour
    {
        [Header("Uniform drift (m/s, world space)")]
        public Vector3 surfaceDrift = new Vector3(0.1f, 0f, 0.0f);

        [Header("Depth shear")]
        [Tooltip("World Y of the surface (depth 0)")]
        public float surfaceY = 0f;
        [Tooltip("Fraction the drift decays per meter of depth")]
        public float decayPerMeter = 0.03f;

        [Header("Surge / oscillation")]
        public float surgeAmplitude = 0.05f;
        public float surgePeriod = 8f;
        public Vector3 surgeDirection = Vector3.forward;

        public Vector3 SampleVelocity(Vector3 worldPos)
        {
            float depth = Mathf.Max(0f, surfaceY - worldPos.y);
            float decay = Mathf.Exp(-decayPerMeter * depth);
            Vector3 drift = surfaceDrift * decay;

            float phase = (Time.time / Mathf.Max(surgePeriod, 1e-3f)) * 2f * Mathf.PI;
            Vector3 surge = surgeDirection.normalized * (surgeAmplitude * Mathf.Sin(phase) * decay);

            return drift + surge;
        }
    }
}
