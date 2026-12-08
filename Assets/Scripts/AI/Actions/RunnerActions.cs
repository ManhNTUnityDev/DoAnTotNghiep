using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using ChaseGame.AI.BehaviourTree;

namespace ChaseGame.AI.Actions
{
    // Runner conditions and actions, shared by the BT and FSM runner brains.
    public static class RunnerActions
    {
        public const float FleeExitMultiplier = 1.35f;
        public const float DefaultThreatMemorySeconds = 2.5f;
        private const float CoverCommitThreatSlack = 1.5f;
        private const float CoverPanicBreakDistance = 4.0f;
        private const float CoverMaxDetourRatio = 3.0f;
        private const float FleeMaxDetourRatio = 2.5f;
        private const float PathDetourFlatSlack = 8.0f;
        private static readonly float[] FleeCandidateAngles = { 0f, 35f, -35f, 70f, -70f, 105f, -105f, 140f, -140f };
        private static readonly float[] FleeDistanceScales = { 1f, 0.55f };

        public static void ConfigureAsClone(Blackboard bb, Vector3 initialMoveDirection, float fleeAngleBias)
        {
            if (bb == null)
            {
                return;
            }

            bb.IsClone = true;
            bb.CloneFleeAngleBias = fleeAngleBias;

            if (bb.Self == null)
            {
                return;
            }

            Vector3 selfPos = bb.Self.transform.position;
            float wanderRadius = bb.Config != null ? bb.Config.WanderRadius : 6f;
            Vector3 flatDir = new Vector3(initialMoveDirection.x, 0f, initialMoveDirection.z);
            if (flatDir.sqrMagnitude < 1e-4f)
            {
                flatDir = bb.Self.transform.forward;
            }
            flatDir.Normalize();

            Vector3 candidate = selfPos + flatDir * wanderRadius;
            if (NavMesh.SamplePosition(candidate, out var hit, 3f, NavMesh.AllAreas) &&
                AIActions.PlanarDistance(selfPos, hit.position) >= 1f)
            {
                bb.Destination = hit.position;
                bb.Self.MoveTo(hit.position);
            }
            else if (AIActions.TryRandomPoint(selfPos, flatDir, wanderRadius, out var fallbackPoint))
            {
                bb.Destination = fallbackPoint;
                bb.Self.MoveTo(fallbackPoint);
            }
        }

        private static bool UseAdaptive(Blackboard bb) => bb.Config == null || bb.Config.UseAdaptiveContext;

        // Resolves the current threat position: prefers live line-of-sight threat, falling back
        // to short-term memory when a real runner just broke sight behind cover so it does not
        // immediately Wander back into the chaser's face.
        public static bool TryGetThreatPosition(Blackboard bb, out Vector3 threatPos)
        {
            bool adaptive = UseAdaptive(bb);
            if (bb.NearestThreat != null)
            {
                threatPos = bb.NearestThreat.position;
                if (adaptive)
                {
                    bb.LastThreatPosition = threatPos;
                    if (bb.Now > 0f)
                    {
                        bb.LastThreatSeenAt = bb.Now;
                    }
                }
                return true;
            }

            float memory = bb.Config != null ? bb.Config.ThreatMemorySeconds : DefaultThreatMemorySeconds;
            if (adaptive &&
                !bb.IsClone &&
                memory > 0f &&
                bb.Now > 0f &&
                bb.LastThreatSeenAt > 0f &&
                bb.LastThreatPosition.HasValue &&
                (bb.Now - bb.LastThreatSeenAt) <= memory)
            {
                threatPos = bb.LastThreatPosition.Value;
                return true;
            }

            bb.LastThreatPosition = null;
            bb.LastThreatSeenAt = -1f;
            threatPos = Vector3.zero;
            return false;
        }

        // Also maintains bb.IsFleeing, the hysteresis flag that widens the radius once fleeing
        // has begun. Called more than once per tick from different conditions, which is safe only
        // because the answer cannot change inside one tick: nothing moves between those calls, so
        // every call in a tick computes the same threshold and writes the same flag.
        public static bool ThreatNear(Blackboard bb)
        {
            if (!TryGetThreatPosition(bb, out var threatPos))
            {
                bb.IsFleeing = false;
                bb.CommittedCoverPoint = null;
                return false;
            }

            float baseRadius = bb.Config != null ? bb.Config.ThreatRadius : 9f;
            bool adaptive = UseAdaptive(bb);
            float threshold = (adaptive && bb.IsFleeing) ? baseRadius * FleeExitMultiplier : baseRadius;

            Vector3 a = bb.Self.transform.position;
            bool near = AIActions.PlanarDistance(a, threatPos) <= threshold;
            bb.IsFleeing = near;
            if (!near)
            {
                bb.CommittedCoverPoint = null;
            }
            return near;
        }

        public static NodeStatus EscapeAndFlee(Blackboard bb)
        {
            bb.ActiveBehaviour = BehaviourId.Flee;

            // Clear any pre-flee wander/cover destination so the runner never snaps back
            // toward the chaser once it escapes outside the threat radius.
            bb.Destination = null;
            bb.CommittedCoverPoint = null;

            Vector3 selfPos = bb.Self.transform.position;
            Vector3 threatPos = TryGetThreatPosition(bb, out var resolved)
                ? resolved
                : selfPos - bb.Self.transform.forward;
            Vector3 away = selfPos - threatPos;
            away.y = 0f;
            Vector3 dir = away.sqrMagnitude > 1e-4f ? away.normalized : bb.Self.transform.forward;

            if (!bb.IsClone && bb.NearestThreat != null)
            {
                if (bb.Self.IsAbilityReady(0)) bb.Self.UseAbility(0, dir); // SpeedBoost
                if (bb.Self.IsAbilityReady(1)) bb.Self.UseAbility(1, dir); // Decoy
            }
            else if (bb.IsClone && Mathf.Abs(bb.CloneFleeAngleBias) > 1e-3f)
            {
                // Split off at an angle from the direct away vector so the clone
                // draws the chaser along a separate path from the real runner.
                dir = (Quaternion.Euler(0f, bb.CloneFleeAngleBias, 0f) * dir).normalized;
            }

            float fleeDist = bb.Config != null ? bb.Config.WanderRadius : 6f;
            Vector3 flee = PickBestFleePoint(selfPos, threatPos, dir, fleeDist, UseAdaptive(bb));

            bb.Self.MoveTo(flee);
            return NodeStatus.Running;
        }

        private static bool IsReachablePath(Vector3 from, Vector3 to, float maxDetourRatio, out float pathLength)
        {
            pathLength = AIActions.PlanarDistance(from, to);
            var path = new NavMeshPath();
            if (!NavMesh.CalculatePath(from, to, NavMesh.AllAreas, path) ||
                path.status != NavMeshPathStatus.PathComplete ||
                path.corners.Length < 2)
            {
                return false;
            }

            float total = 0f;
            for (int i = 1; i < path.corners.Length; i++)
            {
                total += AIActions.PlanarDistance(path.corners[i - 1], path.corners[i]);
            }

            pathLength = total;
            float planar = AIActions.PlanarDistance(from, to);
            float maxAllowed = Mathf.Max(planar * maxDetourRatio, planar + PathDetourFlatSlack);
            return total <= maxAllowed;
        }

        public static Vector3 PickBestFleePoint(Vector3 selfPos, Vector3 threatPos, Vector3 awayDir, float fleeDist, bool useMultiAngle = true)
        {
            if (!useMultiAngle)
            {
                Vector3 direct = selfPos + awayDir * fleeDist;
                return NavMesh.SamplePosition(direct, out var directHit, 2.5f, NavMesh.AllAreas)
                    ? directHit.position
                    : direct;
            }

            Vector3 bestPoint = selfPos + awayDir * fleeDist;
            float bestScore = float.NegativeInfinity;
            bool foundOnNavMesh = false;

            foreach (float scale in FleeDistanceScales)
            {
                float dist = fleeDist * scale;
                foreach (float angle in FleeCandidateAngles)
                {
                    Vector3 candidateDir = Quaternion.Euler(0f, angle, 0f) * awayDir;
                    Vector3 candidate = selfPos + candidateDir * dist;

                    if (!NavMesh.SamplePosition(candidate, out var hit, 2.5f, NavMesh.AllAreas))
                    {
                        continue;
                    }

                    float stepDist = AIActions.PlanarDistance(selfPos, hit.position);
                    if (stepDist < 1.2f)
                    {
                        continue; // Avoid picking a point right at our feet when backed against a wall
                    }

                    if (!IsReachablePath(selfPos, hit.position, FleeMaxDetourRatio, out float pathLen))
                    {
                        continue; // Ignore points across fences or disconnected islands
                    }

                    float distFromThreat = AIActions.PlanarDistance(hit.position, threatPos);
                    // Prefer points further from the threat along a clean, direct path
                    float anglePenalty = Mathf.Abs(angle) * 0.015f;
                    float detourPenalty = Mathf.Max(0f, pathLen - stepDist) * 0.25f;
                    float score = distFromThreat - anglePenalty - detourPenalty;

                    if (!foundOnNavMesh || score > bestScore)
                    {
                        bestScore = score;
                        bestPoint = hit.position;
                        foundOnNavMesh = true;
                    }
                }

                // If the full-distance ring found a valid escape route, no need to settle for a short hop.
                if (foundOnNavMesh)
                {
                    break;
                }
            }

            return bestPoint;
        }

        // Where to look for cover, relative to the runner: a spiral of distinct directions whose
        // distances sweep from half the radius out to the radius, so nearby cover is reachable
        // and not just a far dash. Pure geometry, so the spread itself is unit-tested.
        public static List<Vector3> CoverCandidateOffsets(int samples, float radius)
        {
            var offsets = new List<Vector3>();
            if (samples <= 0 || radius <= 0f)
            {
                return offsets;
            }

            for (int i = 0; i < samples; i++)
            {
                float angle = 360f * i / samples;
                float t = samples == 1 ? 1f : (float)i / (samples - 1);
                float distance = Mathf.Lerp(radius * 0.5f, radius, t);
                offsets.Add(Quaternion.Euler(0f, angle, 0f) * Vector3.forward * distance);
            }

            return offsets;
        }

        // A reachable spot near the runner that the threat cannot see, and that is no closer to
        // the threat than the runner already is. Ranks by actual NavMesh path length rather than
        // straight-line distance so candidates trapped across a fence are rejected.
        public static bool TryFindCoverPoint(
            Vector3 self, Vector3 threat, float radius, int samples, int mask, float eyeHeight,
            out Vector3 point)
        {
            point = self;
            if (samples <= 0 || radius <= 0f)
            {
                return false;
            }

            float eye = eyeHeight > 0f ? eyeHeight : 0.6f;
            Vector3 threatEye = threat + Vector3.up * eye;
            float currentGap = AIActions.PlanarDistance(self, threat);

            bool found = false;
            float bestPathLen = float.MaxValue;

            foreach (var offset in CoverCandidateOffsets(samples, radius))
            {
                if (!NavMesh.SamplePosition(self + offset, out var hit, 2.5f, NavMesh.AllAreas))
                {
                    continue;
                }

                if (AIActions.PlanarDistance(hit.position, threat) < currentGap)
                {
                    continue; // no safer than standing still
                }

                // Look past bodies: the runner's own collider usually sits between the threat
                // and the best-shielded candidate, and treating that as "visible" would throw
                // away exactly the candidate worth taking.
                if (Sensor.IsSightClearPastBodies(threatEye, hit.position + Vector3.up * eye, mask))
                {
                    continue; // the threat can still see it
                }

                if (!IsReachablePath(self, hit.position, CoverMaxDetourRatio, out float pathLen))
                {
                    continue; // unreachable or requires a huge detour around a fence
                }

                if (pathLen < bestPathLen)
                {
                    bestPathLen = pathLen;
                    point = hit.position;
                    found = true;
                }
            }

            return found;
        }

        // Shared cover resolver with commitment (stickiness): keeps the runner heading for its
        // current hiding spot while it remains shielded and reachable, instead of re-picking a
        // different spiral sample every 0.125s and running in circles.
        public static bool ResolveCoverPoint(Blackboard bb, out Vector3 point)
        {
            point = Vector3.zero;

            // A decoy clone's whole job is to be seen, so it never hides.
            if (bb.IsClone || !TryGetThreatPosition(bb, out var threatPos))
            {
                bb.CommittedCoverPoint = null;
                return false;
            }

            Vector3 self = bb.Self.transform.position;
            float eye = bb.EyeHeight > 0f ? bb.EyeHeight : 0.6f;
            Vector3 threatEye = threatPos + Vector3.up * eye;
            float currentGap = AIActions.PlanarDistance(self, threatPos);

            if (bb.CommittedCoverPoint.HasValue)
            {
                Vector3 committed = bb.CommittedCoverPoint.Value;
                bool stillShielded = !Sensor.IsSightClearPastBodies(threatEye, committed + Vector3.up * eye, bb.SightMask);
                bool stillSafeDistance = AIActions.PlanarDistance(committed, threatPos) >= currentGap - CoverCommitThreatSlack;
                bool threatTooCloseWhileExposed = bb.NearestThreat != null && currentGap < CoverPanicBreakDistance;
                bool nearCommitted = AIActions.PlanarDistance(self, committed) <= 1.2f;
                bool reachable = nearCommitted || IsReachablePath(self, committed, CoverMaxDetourRatio, out _);

                if (stillShielded && stillSafeDistance && reachable && !threatTooCloseWhileExposed)
                {
                    point = committed;
                    return true;
                }

                bb.CommittedCoverPoint = null;
            }

            float radius = bb.Config != null ? bb.Config.CoverSearchRadius : 10f;
            int samples = bb.Config != null ? bb.Config.CoverSampleCount : 12;

            if (TryFindCoverPoint(self, threatPos, radius, samples, bb.SightMask, bb.EyeHeight, out var found))
            {
                bb.CommittedCoverPoint = found;
                point = found;
                return true;
            }

            return false;
        }

        // Head for a hiding place, using escape skills on the way when directly spotted.
        public static NodeStatus TakeCover(Blackboard bb, Vector3 point)
        {
            bb.ActiveBehaviour = BehaviourId.Hide;
            bb.Destination = null;

            if (!bb.IsClone && bb.NearestThreat != null)
            {
                Vector3 away = bb.Self.transform.position - bb.NearestThreat.position;
                away.y = 0f;
                Vector3 dir = away.sqrMagnitude > 1e-4f ? away.normalized : bb.Self.transform.forward;
                if (bb.Self.IsAbilityReady(0)) bb.Self.UseAbility(0, dir); // SpeedBoost
                if (bb.Self.IsAbilityReady(1)) bb.Self.UseAbility(1, dir); // Decoy
            }

            bb.Self.MoveTo(point);
            return NodeStatus.Running;
        }
    }
}
