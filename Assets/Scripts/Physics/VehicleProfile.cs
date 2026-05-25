using UnityEngine;

namespace NeuroNemo.Physics
{
    /// <summary>
    /// Surface treatment applied to the hull. Maps to drag-correction factors in the
    /// coefficient table (Architecture §23: surface condition is a tunable performance
    /// variable, not just geometry). Effects are most meaningful at the Geery Glider's
    /// operating regime of Re ~ 1e5–1e6.
    /// </summary>
    public enum SurfaceCondition
    {
        Smooth = 0,            // baseline, natural laminar→turbulent transition
        Dimpled = 1,           // forced turbulent BL → smaller wake → less pressure drag (golf-ball effect)
        Hydrophobic = 2,       // partial slip BC → reduced skin friction (~5–15%)
        Superhydrophobic = 3,  // near-slip BC → larger skin-friction reduction (maintenance-sensitive)
        Riblets = 4            // shark-skin texture → ~5–8% turbulent skin-friction reduction
    }

    /// <summary>
    /// Vehicle-class definition for a glider. The canonical first profile is the Geery
    /// Glider — an oblate *inverted lifting body* (Architecture §4.2), NOT a torpedo.
    ///
    /// The 9 geometry parameters mirror the Eureka Glider Studio sliders exactly, so a
    /// single design point is shared across Eureka (web/print), NeuroNemo (sim), and the
    /// CFD surrogate that produces this profile's <see cref="CoefficientTable"/>.
    ///
    /// Create instances via: Assets ▸ Create ▸ NeuroNemo ▸ Vehicle Profile.
    /// </summary>
    [CreateAssetMenu(fileName = "VehicleProfile", menuName = "NeuroNemo/Vehicle Profile", order = 0)]
    public class VehicleProfile : ScriptableObject
    {
        [Header("Identity")]
        public string vehicleId = "geery_glider_v1";
        [Tooltip("auv_glider | generic_auv | ...")]
        public string vehicleClass = "auv_glider";

        // ---- The 9 Eureka parameters (canonical design key shared across all 3 platforms) ----
        [Header("Eureka — Body Top Plane")]
        [Tooltip("A-B Width (m): frontal & planform area → pitch restoring moment, lateral drag")]
        public float bodyWidth = 0.30f;
        [Tooltip("C-D Length (m): fineness ratio, skin-friction length, pitch resistance")]
        public float bodyLength = 0.42f;

        [Header("Eureka — Body Side Plane (inverted NACA-style)")]
        [Range(0f, 1f), Tooltip("Nose fullness: pressure drag, stagnation point location")]
        public float noseFullness = 0.5f;
        [Range(0f, 1f), Tooltip("Max thickness fraction: drag-bucket Re range, separation onset")]
        public float maxThickness = 0.35f;
        [Range(0f, 1f), Tooltip("Tail taper: base drag, pressure recovery, reattachment")]
        public float tailTaper = 0.6f;
        [Range(-1f, 1f), Tooltip("Body camber (inverted): trim angle, downforce offset, pitch moment")]
        public float bodyCamber = -0.2f;

        [Header("Eureka — Wings")]
        [Tooltip("Wing Width / span (m): aspect ratio, lift-curve slope, stabilizer moment arm")]
        public float wingSpan = 0.34f;
        [Range(-1f, 1f), Tooltip("Upper curvature: camber → lift at zero AoA, pitch moment")]
        public float wingUpperCurvature = 0.1f;
        [Range(-1f, 1f), Tooltip("Lower curvature: camber asymmetry, pressure-side / downforce tuning")]
        public float wingLowerCurvature = -0.1f;

        [Header("Surface")]
        public SurfaceCondition surfaceCondition = SurfaceCondition.Smooth;

        // ---- Physical properties (drive buoyancy & inertia; some derived from geometry/CFD) ----
        [Header("Mass & Displacement")]
        [Tooltip("Dry mass (kg)")]
        public float massKg = 6.0f;
        [Tooltip("Max displaced volume at full buoyancy cavity (m^3). Larger body = more displacement.")]
        public float maxDisplacementM3 = 0.0062f;
        [Tooltip("Neutral-buoyancy cavity fill fraction [0,1]")]
        [Range(0f, 1f)] public float neutralCavityFraction = 0.5f;

        [Header("Reference Geometry (for non-dimensional coefficients)")]
        [Tooltip("Reference planform area S (m^2) used to dimensionalize Cl/Cd/Cm")]
        public float referenceAreaM2 = 0.085f;
        [Tooltip("Reference length c (m) used for Cm and Reynolds number")]
        public float referenceLengthM = 0.42f;

        [Header("Control Authority")]
        [Tooltip("Max buoyancy pump rate (m^3 per second of cavity volume change)")]
        public float pumpRateM3PerS = 0.0008f;
        [Tooltip("Max yaw control moment at unit command (N·m)")]
        public float maxYawMomentNm = 1.2f;

        [Header("Hydrodynamics")]
        [Tooltip("CFD-derived coefficient tables (Cl/Cd/Cm vs α, Re). Built by the surrogate/CFD pipeline.")]
        public CoefficientTable coefficients;

        /// <summary>Drag multiplier applied for the chosen surface treatment.</summary>
        public float SurfaceDragFactor()
        {
            switch (surfaceCondition)
            {
                case SurfaceCondition.Dimpled: return 0.92f;          // pressure-drag dominated win
                case SurfaceCondition.Hydrophobic: return 0.90f;
                case SurfaceCondition.Superhydrophobic: return 0.85f;
                case SurfaceCondition.Riblets: return 0.94f;
                default: return 1.0f;
            }
        }
    }
}
