using UnityEngine;

namespace NeuroNemo.Sensors
{
    /// <summary>
    /// Pressure-based depth sensor (Architecture §3.3). Reports depth (m) with optional
    /// Gaussian noise for domain randomization. Depth is derived from world Y relative to
    /// the surface; a real unit would convert pressure → depth via water density.
    /// </summary>
    public class DepthSensor : MonoBehaviour
    {
        public float surfaceY = 0f;
        [Tooltip("Std dev of additive noise (m)")]
        public float noiseStdDev = 0.02f;

        public float Read()
        {
            float trueDepth = Mathf.Max(0f, surfaceY - transform.position.y);
            return trueDepth + Gaussian() * noiseStdDev;
        }

        private static float Gaussian()
        {
            // Box–Muller
            float u1 = 1f - Random.value;
            float u2 = 1f - Random.value;
            return Mathf.Sqrt(-2f * Mathf.Log(u1)) * Mathf.Cos(2f * Mathf.PI * u2);
        }
    }
}
