using UnityEngine;

namespace NeuroNemo.Physics
{
    /// <summary>
    /// CFD-derived hydrodynamic coefficients as lookup tables over angle of attack (α)
    /// and Reynolds number (Re). The runtime performs interpolation ONLY — no CFD in the
    /// loop (Architecture §14, §23). Tables are produced offline by the OpenFOAM/VSPAERO
    /// pipeline or the trained surrogate, then exported to this asset.
    ///
    /// Provenance fields carry the CFD case hash/date/tool so every physics run is traceable.
    /// If no table is present, callers should fall back to analytic coefficients and warn
    /// (Architecture §14: "Fallbacks: analytic coefficients if tables unavailable").
    ///
    /// Create instances via: Assets ▸ Create ▸ NeuroNemo ▸ Coefficient Table.
    /// </summary>
    [CreateAssetMenu(fileName = "CoefficientTable", menuName = "NeuroNemo/Coefficient Table", order = 1)]
    public class CoefficientTable : ScriptableObject
    {
        [Header("Provenance (CFD governance — §14)")]
        public string sourceTool = "OpenFOAM";   // OpenFOAM | SU2 | VSPAERO | surrogate
        public string caseHash = "";
        public string generatedDate = "";
        public string notes = "";

        [Header("Grid axes (must be monotonically increasing — §14 schema)")]
        [Tooltip("Angle-of-attack samples, degrees")]
        public float[] alphaDeg = { -20f, -10f, -5f, 0f, 5f, 10f, 20f };
        [Tooltip("Reynolds number samples")]
        public float[] reynolds = { 1e5f, 5e5f, 1e6f };

        // Row-major values indexed [alpha * reynolds.Length + re].
        // Flattened so Unity can serialize them; see Index().
        [Header("Coefficient values (row-major: alpha × Re)")]
        public float[] cl;   // lift coefficient
        public float[] cd;   // drag coefficient
        public float[] cm;   // pitching moment coefficient

        public bool IsValid =>
            alphaDeg != null && reynolds != null &&
            cl != null && cl.Length == alphaDeg.Length * reynolds.Length &&
            cd != null && cd.Length == cl.Length &&
            cm != null && cm.Length == cl.Length;

        private int Index(int ai, int ri) => ai * reynolds.Length + ri;

        /// <summary>Bilinear interpolation of (Cl, Cd, Cm) at the given α (deg) and Re.</summary>
        public void Sample(float alpha, float re, out float clOut, out float cdOut, out float cmOut)
        {
            if (!IsValid)
            {
                AnalyticFallback(alpha, out clOut, out cdOut, out cmOut);
                return;
            }

            FindBracket(alphaDeg, alpha, out int a0, out int a1, out float at);
            FindBracket(reynolds, re, out int r0, out int r1, out float rt);

            clOut = Bilerp(cl, a0, a1, at, r0, r1, rt);
            cdOut = Bilerp(cd, a0, a1, at, r0, r1, rt);
            cmOut = Bilerp(cm, a0, a1, at, r0, r1, rt);
        }

        private float Bilerp(float[] v, int a0, int a1, float at, int r0, int r1, float rt)
        {
            float v00 = v[Index(a0, r0)];
            float v01 = v[Index(a0, r1)];
            float v10 = v[Index(a1, r0)];
            float v11 = v[Index(a1, r1)];
            float v0 = Mathf.Lerp(v00, v01, rt);
            float v1 = Mathf.Lerp(v10, v11, rt);
            return Mathf.Lerp(v0, v1, at);
        }

        /// <summary>Clamped bracket search for a monotonic axis; returns lower/upper index and t.</summary>
        private static void FindBracket(float[] axis, float value, out int i0, out int i1, out float t)
        {
            if (value <= axis[0]) { i0 = 0; i1 = 0; t = 0f; return; }
            int last = axis.Length - 1;
            if (value >= axis[last]) { i0 = last; i1 = last; t = 0f; return; }
            for (int i = 0; i < last; i++)
            {
                if (value >= axis[i] && value <= axis[i + 1])
                {
                    i0 = i; i1 = i + 1;
                    t = Mathf.InverseLerp(axis[i], axis[i + 1], value);
                    return;
                }
            }
            i0 = last; i1 = last; t = 0f;
        }

        /// <summary>
        /// Crude analytic stand-in used until CFD tables are imported. Thin-airfoil-ish
        /// lift slope with quadratic + induced drag and a mild stabilizing pitch moment.
        /// Deliberately conservative; replace with real CFD data ASAP.
        /// </summary>
        public static void AnalyticFallback(float alphaDeg, out float clOut, out float cdOut, out float cmOut)
        {
            float a = alphaDeg * Mathf.Deg2Rad;
            clOut = 2f * Mathf.PI * Mathf.Clamp(a, -0.35f, 0.35f); // ~2π per rad, stall-limited
            float cd0 = 0.08f;                                     // base drag (oblate body is bluff)
            cdOut = cd0 + 0.06f * clOut * clOut;                   // induced/quadratic term
            cmOut = -0.05f * clOut;                                // static stability (restoring)
        }
    }
}
