using UnityEngine;
using NeuroNemo.Physics;

namespace NeuroNemo.Controls
{
    /// <summary>
    /// Tail-based yaw control. Converts a normalized yaw command [-1,1] into a yaw moment
    /// about the body-up axis. In v1 this is a simple moment; v2 can model tail amplitude
    /// and beat frequency explicitly (Architecture §3.2 control surfaces).
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public class YawController : MonoBehaviour
    {
        public VehicleProfile profile;
        [Tooltip("Smoothing time for tail actuation (s); prevents instantaneous moment steps")]
        public float responseTime = 0.15f;

        [Header("State (read-only)")]
        public float currentYaw;

        private Rigidbody _rb;
        private float _commandedYaw;
        private float _yawVel;

        private void Awake() => _rb = GetComponent<Rigidbody>();

        /// <summary>Called each control tick by the active pilot (human or AI).</summary>
        public void SetCommand(float yaw) => _commandedYaw = Mathf.Clamp(yaw, -1f, 1f);

        private void FixedUpdate()
        {
            if (profile == null) return;

            currentYaw = Mathf.SmoothDamp(currentYaw, _commandedYaw, ref _yawVel, responseTime);
            float moment = currentYaw * profile.maxYawMomentNm;
            _rb.AddTorque(transform.up * moment, ForceMode.Force);
        }
    }
}
