using UnityEngine;

namespace NeuroNemo.Missions
{
    /// <summary>
    /// Mission scoring (Architecture §3.4, §15): coverage, energy efficiency, safety, and
    /// time. Shared metric vocabulary with Eureka and NAYA (§24) so scores transfer across
    /// platforms. v1 accumulates the headline metrics; CV-identification scoring is a TODO.
    /// </summary>
    public class Scoring : MonoBehaviour
    {
        public CoverageGrid coverage;

        [Header("Live metrics (read-only)")]
        public float coveragePct;
        public float energyExpended;     // proxy: integral of |buoyancy work| + |yaw work|
        public int collisionCount;
        public float minClearanceM = float.PositiveInfinity;
        public float missionTimeS;

        public void AddEnergy(float joulesProxy) => energyExpended += Mathf.Abs(joulesProxy);
        public void RegisterCollision() => collisionCount++;
        public void ReportClearance(float clearanceM) => minClearanceM = Mathf.Min(minClearanceM, clearanceM);

        private void Update()
        {
            missionTimeS += Time.deltaTime;
            if (coverage != null) coveragePct = coverage.CoverageFraction * 100f;
        }

        /// <summary>Energy per m² mapped — a key cross-platform efficiency metric (§15, §24).</summary>
        public float EnergyPerAreaMapped()
        {
            float area = coverage != null ? coverage.CoverageFraction * (coverage.size.x * coverage.size.y) : 0f;
            return area > 1e-3f ? energyExpended / area : float.PositiveInfinity;
        }
    }
}
