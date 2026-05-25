using UnityEngine;

namespace NeuroNemo.Sensors
{
    /// <summary>
    /// Stereo RGB camera rig (Architecture §3.3). v1 stub: holds a left/right camera pair
    /// with configurable baseline and exposes a capture hook used by DemoRecorder and the
    /// CV export pipeline. Dual-stream raw/corrected and ROS publishing come later (§3.3, §8).
    /// </summary>
    public class StereoCam : MonoBehaviour
    {
        [Header("Rig")]
        public Camera leftCamera;
        public Camera rightCamera;
        [Tooltip("Stereo baseline (m) — distance between the two cameras")]
        public float baselineM = 0.06f;

        [Header("Capture")]
        public int captureWidth = 640;
        public int captureHeight = 480;

        private void Reset()
        {
            // Auto-place cameras at ±baseline/2 if assigned.
            ApplyBaseline();
        }

        public void ApplyBaseline()
        {
            if (leftCamera != null)
                leftCamera.transform.localPosition = new Vector3(-baselineM * 0.5f, 0f, 0f);
            if (rightCamera != null)
                rightCamera.transform.localPosition = new Vector3(baselineM * 0.5f, 0f, 0f);
        }

        /// <summary>
        /// Capture a frame id + (later) the pixel data. v1 returns an id only; the actual
        /// RenderTexture → Texture2D readback and PNG write is a TODO for the CV pipeline.
        /// </summary>
        public string Capture(string frameKey)
        {
            // TODO: render leftCamera/rightCamera to RenderTextures, read back, write PNGs,
            // and (optionally) run PerceptionPreprocessor to produce a corrected stream.
            return frameKey;
        }
    }
}
