using UnityEngine;

namespace NeuroNemo.Physics
{
    /// <summary>
    /// Hydrodynamic force model for the Geery Glider — an oblate INVERTED LIFTING BODY,
    /// not a torpedo (Architecture §4.2). Key behaviours captured:
    ///
    ///  • The wide body is a primary lifting/down-force surface (inverted NACA profile):
    ///    forward motion generates a vertical force via the coefficient table, augmenting
    ///    buoyancy-driven glide.
    ///  • Strong pitch resistance comes from the large second moment of planform area in
    ///    the horizontal plane — modelled here as a quadratic restoring moment plus angular
    ///    drag, on TOP of the CFD Cm term.
    ///  • Wings act as horizontal stabilizers (their span sets the restoring moment arm).
    ///  • Surface treatment scales drag (dimples / hydrophobic / riblets).
    ///
    /// Forces use table lookup + interpolation only (no CFD in the loop). Runs in
    /// FixedUpdate so it composes with Unity's rigidbody integrator.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public class HydroForces : MonoBehaviour
    {
        [Header("Configuration")]
        public VehicleProfile profile;
        [Tooltip("Optional environmental current field; null = still water")]
        public CurrentField currentField;

        [Header("Fluid")]
        [Tooltip("Water density (kg/m^3). ~1025 seawater, ~1000 fresh. Coupled to T/S/p later (§14).")]
        public float waterDensity = 1025f;
        [Tooltip("Kinematic viscosity (m^2/s) for Reynolds number. ~1.05e-6 for seawater.")]
        public float kinematicViscosity = 1.05e-6f;

        [Header("Oblate-body pitch stability (beyond CFD Cm)")]
        [Tooltip("Quadratic restoring moment coefficient from distributed planform pressure")]
        public float pitchRestoringK = 0.8f;
        [Tooltip("Angular (rotational) drag scaling — the wide planform resists rotation strongly")]
        public float angularDragK = 0.5f;

        [Header("Debug (read-only)")]
        public float debugAngleOfAttackDeg;
        public float debugSpeed;
        public float debugReynolds;

        private Rigidbody _rb;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody>();
            if (profile == null)
                Debug.LogWarning($"[HydroForces] No VehicleProfile assigned on {name}; physics will be inert.");
        }

        private void FixedUpdate()
        {
            if (profile == null) return;

            // --- Velocity relative to the water (subtract local current) ---
            Vector3 current = currentField != null ? currentField.SampleVelocity(_rb.position) : Vector3.zero;
            Vector3 vRel = _rb.velocity - current;
            float speed = vRel.magnitude;
            debugSpeed = speed;
            if (speed < 1e-4f) return; // no meaningful flow

            // --- Body frame: forward = +Z (nose), up = +Y, right = +X (Unity convention) ---
            Vector3 flowDir = vRel.normalized;
            Vector3 fwd = transform.forward;

            // Angle of attack in the vehicle's pitch plane (between forward axis and flow).
            // Positive α = flow coming from below the nose (body pitched up relative to path).
            Vector3 flowInBody = transform.InverseTransformDirection(flowDir);
            float alphaRad = Mathf.Atan2(-flowInBody.y, flowInBody.z);
            float alphaDeg = alphaRad * Mathf.Rad2Deg;
            debugAngleOfAttackDeg = alphaDeg;

            // --- Reynolds number selects the table row (§14) ---
            float re = speed * profile.referenceLengthM / Mathf.Max(kinematicViscosity, 1e-9f);
            debugReynolds = re;

            // --- Coefficient lookup (interpolation only) ---
            float cl, cd, cm;
            if (profile.coefficients != null)
                profile.coefficients.Sample(alphaDeg, re, out cl, out cd, out cm);
            else
                CoefficientTable.AnalyticFallback(alphaDeg, out cl, out cd, out cm);

            cd *= profile.SurfaceDragFactor();

            // --- Dimensionalize: F = 0.5 ρ V² S C ---
            float q = 0.5f * waterDensity * speed * speed; // dynamic pressure
            float S = profile.referenceAreaM2;
            float c = profile.referenceLengthM;

            float dragMag = q * S * cd;
            float liftMag = q * S * cl;
            float pitchMomentMag = q * S * c * cm;

            // Drag opposes flow; lift is perpendicular to flow in the body's pitch plane.
            Vector3 dragForce = -flowDir * dragMag;

            // Lift direction: perpendicular to flow, in the plane spanned by flow and body-up.
            Vector3 bodyUp = transform.up;
            Vector3 liftDir = Vector3.ProjectOnPlane(bodyUp, flowDir).normalized;
            Vector3 liftForce = liftDir * liftMag;

            _rb.AddForce(dragForce + liftForce, ForceMode.Force);

            // --- Pitching moment from CFD table (about body-right axis) ---
            _rb.AddTorque(transform.right * pitchMomentMag, ForceMode.Force);

            // --- Oblate-body extra pitch restoring + angular drag (§4.2) ---
            // The huge horizontal planform makes the body resist pitching far more than a
            // torpedo: a quadratic restoring term proportional to dynamic pressure, plus a
            // rotational drag that grows with the planform area.
            Vector3 restoring = -transform.right * (pitchRestoringK * q * S * c * Mathf.Sin(alphaRad));
            _rb.AddTorque(restoring, ForceMode.Force);

            Vector3 angularDrag = -_rb.angularVelocity * (angularDragK * q * S * c);
            _rb.AddTorque(angularDrag, ForceMode.Force);
        }
    }
}
