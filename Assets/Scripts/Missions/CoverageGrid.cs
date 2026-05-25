using UnityEngine;

namespace NeuroNemo.Missions
{
    /// <summary>
    /// Occupancy/coverage grid over the seabed (Architecture §3.4). Tracks which cells the
    /// glider has surveyed (within sensor range) and reports coverage %. The per-step
    /// coverage delta feeds the reward signal (RewardShaper) and DemoRecorder.
    /// </summary>
    public class CoverageGrid : MonoBehaviour
    {
        [Header("Grid bounds (world XZ)")]
        public Vector2 origin = new Vector2(-50f, -50f);
        public Vector2 size = new Vector2(100f, 100f);
        public float cellSize = 1f;

        [Header("Sensing")]
        [Tooltip("Radius around the glider that counts as 'covered' per visit (m)")]
        public float sensorRadius = 3f;

        private bool[,] _covered;
        private int _cols, _rows, _coveredCount;

        private void Awake()
        {
            _cols = Mathf.Max(1, Mathf.CeilToInt(size.x / cellSize));
            _rows = Mathf.Max(1, Mathf.CeilToInt(size.y / cellSize));
            _covered = new bool[_cols, _rows];
        }

        /// <summary>Mark cells near the glider as covered; returns newly covered cell count.</summary>
        public int MarkCoverage(Vector3 worldPos)
        {
            int newly = 0;
            int r = Mathf.CeilToInt(sensorRadius / cellSize);
            ToCell(worldPos, out int cx, out int cz);
            for (int dx = -r; dx <= r; dx++)
            for (int dz = -r; dz <= r; dz++)
            {
                int x = cx + dx, z = cz + dz;
                if (x < 0 || z < 0 || x >= _cols || z >= _rows) continue;
                if (dx * dx + dz * dz > r * r) continue;
                if (!_covered[x, z]) { _covered[x, z] = true; _coveredCount++; newly++; }
            }
            return newly;
        }

        public float CoverageFraction => _cols * _rows == 0 ? 0f : (float)_coveredCount / (_cols * _rows);

        private void ToCell(Vector3 p, out int cx, out int cz)
        {
            cx = Mathf.FloorToInt((p.x - origin.x) / cellSize);
            cz = Mathf.FloorToInt((p.z - origin.y) / cellSize);
        }
    }
}
