using UnityEngine;

namespace ChaseGame.AI
{
    [CreateAssetMenu(menuName = "ChaseGame/AI Config", fileName = "AIConfig")]
    public class AIConfig : ScriptableObject
    {
        [Header("Ablation Study (Context-Adaptive BT vs Static BT)")]
        [SerializeField] private bool useAdaptiveContext = true;

        [SerializeField] private float visionRadius = 12f;
        [SerializeField] private float shootRange = 6f;
        [SerializeField] private float threatRadius = 9f;
        [SerializeField] private float wanderRadius = 6f;
        [SerializeField] private float tickRateHz = 8f;

        [Header("Chaser search (after losing a target)")]
        [SerializeField] private float searchDurationSeconds = 6f;
        [SerializeField] private int searchPointCount = 4;
        [SerializeField] private float searchRadius = 4f;

        [Header("Runner cover")]
        [SerializeField] private float coverSearchRadius = 10f;
        [SerializeField] private int coverSampleCount = 12;
        [SerializeField] private float threatMemorySeconds = 2.5f;

        public bool UseAdaptiveContext => useAdaptiveContext;
        public float VisionRadius => visionRadius;
        public float ShootRange => shootRange;
        public float ThreatRadius => threatRadius;
        public float WanderRadius => wanderRadius;
        public float TickRateHz => tickRateHz;
        public float SearchDurationSeconds => searchDurationSeconds;
        public int SearchPointCount => searchPointCount;
        public float SearchRadius => searchRadius;
        public float CoverSearchRadius => coverSearchRadius;
        public int CoverSampleCount => coverSampleCount;
        public float ThreatMemorySeconds => threatMemorySeconds;

        /// <summary>
        /// Returns an AIConfig with the requested adaptive-context flag. Clones the asset
        /// at runtime when the flag differs so cross-matchups (e.g. adaptive_static) can run
        /// both modes in the same match without mutating the shared ScriptableObject.
        /// </summary>
        public AIConfig WithAdaptiveContext(bool enabled)
        {
            return WithOverrides(enabled, 1f, 1f);
        }

        public AIConfig WithOverrides(bool adaptiveEnabled, float visionScale, float tickRateScale)
        {
            bool sameAdaptive = useAdaptiveContext == adaptiveEnabled;
            bool sameVision = Mathf.Approximately(visionScale, 1f);
            bool sameTick = Mathf.Approximately(tickRateScale, 1f);
            if (sameAdaptive && sameVision && sameTick)
            {
                return this;
            }

            var copy = Instantiate(this);
            copy.useAdaptiveContext = adaptiveEnabled;
            copy.visionRadius = Mathf.Max(2f, visionRadius * visionScale);
            copy.tickRateHz = Mathf.Max(1f, tickRateHz * tickRateScale);
            return copy;
        }
    }
}
