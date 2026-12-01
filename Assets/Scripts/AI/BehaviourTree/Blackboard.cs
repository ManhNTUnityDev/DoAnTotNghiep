using System.Collections.Generic;
using UnityEngine;
using ChaseGame.Characters;
using ChaseGame.Match;

namespace ChaseGame.AI.BehaviourTree
{
    // Shared data bag passed to every node. The core node types never read these
    // directly — only the delegates authored in a brain's BuildTree() do.
    public class Blackboard
    {
        public Character Self;
        public ITeamRoster Roster;
        public AIConfig Config;

        public Transform CurrentTarget;  // chaser: nearest visible free runner
        public Transform NearestThreat;  // runner: nearest visible chaser

        public Vector3? Destination;     // scratch for wander / last-known targets
        public bool IsFleeing;           // runner: hysteresis flag to prevent ping-pong at threat boundary
        public bool IsClone;             // runner decoy clone: disables skills and diverges flee path
        public float CloneFleeAngleBias; // horizontal angle offset (degrees) so clone splits from real runner

        public float Now;                // seconds, set by the host before each decision
        public int SightMask;            // the Sensor's obstacle mask, so cover checks agree with perception
        public float EyeHeight;          // the Sensor's eye height, so cover checks sight the same line
        public BehaviourId ActiveBehaviour; // what the NPC is doing now; set by the shared actions

        // Behaviour Tree chaser search memory. A tree re-decides from the root every tick and
        // keeps nothing between ticks, so the sweep's state has to live here.
        public bool ChaserHadTarget;     // a target was visible on the previous decision
        public float SearchStartedAt;    // Now when the sweep began; 0 means not searching
        public List<Vector3> SearchPoints;
        public int SearchIndex;

        // Behaviour Tree runner cover memory: the hiding place the condition node found, for
        // the action node that follows it in the same tick.
        public Vector3? CoverPoint;

        // Shared runner threat memory & cover commitment: prevents the runner from immediately
        // forgetting a nearby chaser upon ducking behind cover (Hide <-> Wander loop) and stops
        // it from flip-flopping between cover samples at 8 Hz.
        public Vector3? LastThreatPosition;
        public float LastThreatSeenAt = -1f;
        public Vector3? CommittedCoverPoint;
    }
}
