using UnityEngine;
using NeuroNemo.Missions;

namespace NeuroNemo.AI
{
    /// <summary>
    /// Centralizes reward computation (Architecture §3.5) so the same shaping is reusable
    /// across training runs and easy to ablate. Rewards: coverage gained, stable attitude,
    /// obstacle clearance, goal proximity, low energy per area, CV detection confidence;
    /// penalties for collisions and stall.
    ///
    /// Pure/stateless helpers — AgentController calls these and forwards the result to
    /// AddReward(). Kept out of the ML-Agents #if so it compiles regardless of package state.
    /// </summary>
    public static class RewardShaper
    {
        public struct Weights
        {
            public float coverageGain;
            public float attitudeStability;
            public float clearance;
            public float energyPenalty;
            public float collisionPenalty;
            public float stallPenalty;

            public static Weights Default => new Weights
            {
                coverageGain = 1.0f,
                attitudeStability = 0.1f,
                clearance = 0.2f,
                energyPenalty = 0.05f,
                collisionPenalty = 1.0f,
                stallPenalty = 0.3f
            };
        }

        public static float Step(
            Weights w,
            int newlyCoveredCells,
            float pitchDeg, float rollDeg,
            float clearanceM, float clearanceTargetM,
            float energyThisStep,
            bool collided,
            bool stalled)
        {
            float r = 0f;
            r += w.coverageGain * newlyCoveredCells;
            r += w.attitudeStability * (1f - Mathf.Clamp01((Mathf.Abs(pitchDeg) + Mathf.Abs(rollDeg)) / 90f));
            r += w.clearance * Mathf.Clamp01(clearanceM / Mathf.Max(clearanceTargetM, 1e-3f));
            r -= w.energyPenalty * Mathf.Abs(energyThisStep);
            if (collided) r -= w.collisionPenalty;
            if (stalled) r -= w.stallPenalty;
            return r;
        }
    }
}
