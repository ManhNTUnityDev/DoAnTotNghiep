using System;
using System.Collections.Generic;
using UnityEngine;
using ChaseGame.Characters;
using ChaseGame.Match;
using ChaseGame.AI.BehaviourTree;

namespace ChaseGame.AI
{
    // Perception: reads the roster, keeps the nearest line-of-sight candidate,
    // and writes it to the blackboard. Ticked by the brain (not every frame).
    public class Sensor : MonoBehaviour
    {
        [SerializeField] private LayerMask obstacleMask = ~0;
        [SerializeField] private float eyeHeight = 0.6f;

        public const string LowObstacleLayerName = "LowObstacle";
        public const float MinSightBlockerHeadroom = 0.55f;

        private const float StickinessSqrBias = 0.64f;
        private const float RetainRadiusMultiplier = 1.15f;

        public readonly struct Candidate
        {
            public readonly Transform Transform;
            public readonly Vector3 Position;

            public Candidate(Transform transform, Vector3 position)
            {
                Transform = transform;
                Position = position;
            }
        }

        public static IReadOnlyList<Candidate> CandidatesFor(Team selfTeam, ITeamRoster roster)
        {
            var result = new List<Candidate>();
            var source = selfTeam == Team.Chaser ? roster.GetFreeRunners() : roster.Chasers;
            foreach (var c in source)
            {
                result.Add(new Candidate(c.transform, c.transform.position));
            }

            return result;
        }

        public static Transform NearestVisible(
            Vector3 from,
            IReadOnlyList<Candidate> candidates,
            float radius,
            Func<Vector3, Vector3, bool> hasLineOfSight)
        {
            return NearestVisible(from, candidates, radius, hasLineOfSight, currentSelection: null);
        }

        public static Transform NearestVisible(
            Vector3 from,
            IReadOnlyList<Candidate> candidates,
            float radius,
            Func<Vector3, Vector3, bool> hasLineOfSight,
            Transform currentSelection,
            bool useStickiness = true)
        {
            Transform best = null;
            float baseMaxSqr = radius * radius;
            float retainMult = useStickiness ? RetainRadiusMultiplier : 1f;
            float stickinessBias = useStickiness ? StickinessSqrBias : 1f;
            float retainMaxSqr = (radius * retainMult) * (radius * retainMult);
            float bestScoreSqr = float.MaxValue;

            foreach (var cand in candidates)
            {
                bool isCurrent = currentSelection != null && cand.Transform == currentSelection;
                float allowedMaxSqr = isCurrent ? retainMaxSqr : baseMaxSqr;

                float sqr = (cand.Position - from).sqrMagnitude;
                if (sqr > allowedMaxSqr)
                {
                    continue;
                }

                float scoreSqr = isCurrent ? sqr * stickinessBias : sqr;
                if (scoreSqr >= bestScoreSqr)
                {
                    continue;
                }

                if (!hasLineOfSight(from, cand.Position))
                {
                    continue;
                }

                bestScoreSqr = scoreSqr;
                best = cand.Transform;
            }

            return best;
        }

        public void Sense(Blackboard bb)
        {
            if (bb.Roster == null || bb.Self == null || bb.Config == null)
            {
                return;
            }

            var candidates = new List<Candidate>(CandidatesFor(bb.Self.Team, bb.Roster));

            // Chasers are also fooled by active decoy lures.
            if (bb.Self.Team == Team.Chaser)
            {
                foreach (var lure in DecoyLure.Active)
                {
                    if (lure != null)
                    {
                        candidates.Add(new Candidate(lure.transform, lure.transform.position));
                    }
                }
            }

            Vector3 eye = transform.position + Vector3.up * eyeHeight;
            Transform previous = bb.Self.Team == Team.Chaser ? bb.CurrentTarget : bb.NearestThreat;
            bool useStickiness = bb.Config == null || bb.Config.UseAdaptiveContext;
            var target = NearestVisible(eye, candidates, bb.Config.VisionRadius, HasLineOfSight, previous, useStickiness);

            if (bb.Self.Team == Team.Chaser)
            {
                bb.CurrentTarget = target;
            }
            else
            {
                bb.NearestThreat = target;
            }
        }

        public float EyeHeight => eyeHeight;

        public int ObstacleMask
        {
            get
            {
                int mask = obstacleMask.value != 0 ? obstacleMask.value : ~0;
                int lowLayer = LayerMask.NameToLayer(LowObstacleLayerName);
                if (lowLayer >= 0)
                {
                    mask &= ~(1 << lowLayer);
                }
                return mask;
            }
        }

        private bool HasLineOfSight(Vector3 from, Vector3 targetPos)
            => IsSightClear(from, targetPos + Vector3.up * eyeHeight, ObstacleMask);

        /// <summary>
        /// Pure height check: a waist-high fence or flower box (~0.6–1.1 m) blocks movement,
        /// not line of sight over a ~1.7 m runner. A collider only blocks sight when its top
        /// rises noticeably above the sight line.
        /// </summary>
        public static bool IsTopHighEnoughToBlockSight(float colliderTopY, float fromEyeY, float toEyeY)
        {
            return colliderTopY > Mathf.Max(fromEyeY, toEyeY) + MinSightBlockerHeadroom;
        }

        private static bool IsSightBlocker(Collider col, Vector3 fromEye, Vector3 toEye)
        {
            if (col == null)
            {
                return false;
            }

            if (col.GetComponentInParent<Character>() != null ||
                col.GetComponentInParent<DecoyLure>() != null ||
                col.GetComponentInParent<Cage>() != null)
            {
                return false;
            }

            int lowLayer = LayerMask.NameToLayer(LowObstacleLayerName);
            if (lowLayer >= 0 && col.gameObject.layer == lowLayer)
            {
                return false;
            }

            return IsTopHighEnoughToBlockSight(col.bounds.max.y, fromEye.y, toEye.y);
        }

        /// <summary>
        /// Whether map geometry leaves the line between two eye-height points clear. Characters,
        /// decoy lures, transparent jail cages, and waist-high obstacles never block sight.
        /// Always uses RaycastAll so a bystander character standing in front of a wall never
        /// causes an early-return false positive ("seeing through walls").
        /// </summary>
        public static bool IsSightClearPastBodies(Vector3 fromEye, Vector3 toEye, int mask)
        {
            Vector3 to = toEye - fromEye;
            float dist = to.magnitude;
            const float bodyClearance = 0.45f;

            if (dist <= bodyClearance * 2f)
            {
                return true;
            }

            Vector3 dir = to / dist;
            if (mask == 0)
            {
                mask = ~0;
            }

            var hits = Physics.RaycastAll(
                fromEye + dir * bodyClearance,
                dir,
                dist - bodyClearance * 2f,
                mask,
                QueryTriggerInteraction.Ignore);

            foreach (var hit in hits)
            {
                if (!IsSightBlocker(hit.collider, fromEye, toEye))
                {
                    continue;
                }

                return false; // real tall map geometry
            }

            return true;
        }

        public static bool IsSightClear(Vector3 fromEye, Vector3 toEye, int mask)
            => IsSightClearPastBodies(fromEye, toEye, mask);
    }
}
