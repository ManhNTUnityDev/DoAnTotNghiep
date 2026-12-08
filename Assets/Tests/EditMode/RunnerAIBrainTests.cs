using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using ChaseGame.Characters;
using ChaseGame.Match;
using ChaseGame.AI;

namespace ChaseGame.Tests
{
    [TestFixture(BrainKind.BehaviourTree)]
    [TestFixture(BrainKind.Fsm)]
    public class RunnerAIBrainTests
    {
        private readonly BrainKind kind;
        public RunnerAIBrainTests(BrainKind kind) { this.kind = kind; }

        private readonly List<GameObject> spawned = new List<GameObject>();
        private AIConfig config;

        [SetUp]
        public void SetUp() { config = ScriptableObject.CreateInstance<AIConfig>(); }

        [TearDown]
        public void TearDown()
        {
            foreach (var go in spawned) Object.DestroyImmediate(go);
            spawned.Clear();
            Object.DestroyImmediate(config);
        }

        private (Character, SpyCharacterMovement, FakeCharacterAbilities, AIBrain) MakeRunner()
        {
            var go = new GameObject("Runner");
            spawned.Add(go);
            go.transform.position = Vector3.zero;
            var ch = go.AddComponent<Character>();
            ch.SetTeamForTests(Team.Runner);
            var spy = new SpyCharacterMovement();
            ch.SetMovementForTests(spy);
            var abilities = new FakeCharacterAbilities();
            ch.SetAbilitiesForTests(abilities);
            var brain = BrainFactory.Add(go, Team.Runner, kind);
            brain.Initialize(ch, new TeamRoster(), config);
            return (ch, spy, abilities, brain);
        }

        [Test]
        public void WhenThreatNear_FleesAwayFromThreat()
        {
            var (ch, spy, abilities, brain) = MakeRunner();
            var threat = new GameObject("Chaser");
            spawned.Add(threat);
            threat.transform.position = new Vector3(3f, 0f, 0f); // threat to +x, within ThreatRadius

            brain.Blackboard.NearestThreat = threat.transform;
            brain.TickForTests();

            Assert.GreaterOrEqual(spy.MoveToCallCount, 1);
            Assert.Less(spy.LastDestination.x, 0f, "should flee to -x, away from the +x threat");
        }

        [Test]
        public void WhenThreatNear_UsesEscapeSkills()
        {
            var (ch, spy, abilities, brain) = MakeRunner();
            var threat = new GameObject("Chaser");
            spawned.Add(threat);
            threat.transform.position = new Vector3(3f, 0f, 0f);

            brain.Blackboard.NearestThreat = threat.transform;
            brain.TickForTests();

            CollectionAssert.Contains(abilities.Used, 0); // SpeedBoost
            CollectionAssert.Contains(abilities.Used, 1); // Decoy
        }

        [Test]
        public void ThreatNear_AppliesHysteresis_DoesNotDropFleeJustOutsideBaseRadius()
        {
            var (ch, spy, abilities, brain) = MakeRunner();
            var threat = new GameObject("Chaser");
            spawned.Add(threat);

            float baseRadius = config.ThreatRadius; // 9m
            float exitRadius = baseRadius * ChaseGame.AI.Actions.RunnerActions.FleeExitMultiplier; // 12.15m

            // Step 1: Threat inside baseRadius triggers fleeing and clears stale wander destination.
            brain.Blackboard.Destination = new Vector3(10f, 0f, 0f);
            threat.transform.position = new Vector3(baseRadius - 0.2f, 0f, 0f);
            brain.Blackboard.NearestThreat = threat.transform;
            brain.TickForTests();

            Assert.IsTrue(brain.Blackboard.IsFleeing);
            Assert.IsNull(brain.Blackboard.Destination, "fleeing must clear stale wander destination");

            // Step 2: Threat just outside baseRadius, inside exitRadius keeps fleeing.
            threat.transform.position = new Vector3(baseRadius + 0.5f, 0f, 0f);
            Assert.IsTrue(RunnerAIBrain.ThreatNear(brain.Blackboard));

            // Step 3: Threat beyond hysteresis exitRadius stops fleeing.
            threat.transform.position = new Vector3(exitRadius + 0.5f, 0f, 0f);
            Assert.IsFalse(RunnerAIBrain.ThreatNear(brain.Blackboard));
        }

        [Test]
        public void ThreatNear_WhenStaticMode_DisablesHysteresisAndDropsImmediatelyOutsideBaseRadius()
        {
            var staticConfig = config.WithAdaptiveContext(false);
            try
            {
                var (ch, spy, abilities, brain) = MakeRunner();
                brain.Blackboard.Config = staticConfig;
                var threat = new GameObject("Chaser");
                spawned.Add(threat);

                float baseRadius = staticConfig.ThreatRadius;
                threat.transform.position = new Vector3(baseRadius - 0.2f, 0f, 0f);
                brain.Blackboard.NearestThreat = threat.transform;
                Assert.IsTrue(RunnerAIBrain.ThreatNear(brain.Blackboard));

                // Just outside baseRadius must drop immediately when adaptive context is disabled.
                threat.transform.position = new Vector3(baseRadius + 0.5f, 0f, 0f);
                Assert.IsFalse(RunnerAIBrain.ThreatNear(brain.Blackboard));
            }
            finally
            {
                Object.DestroyImmediate(staticConfig);
            }
        }

        [Test]
        public void CloneRunner_WhenThreatNear_FleesWithoutUsingSkillsAndDivergesDirection()
        {
            var (ch, spy, abilities, brain) = MakeRunner();
            ((IRunnerCloneBrain)brain).ConfigureAsClone(Vector3.forward, fleeAngleBias: 60f);
            int callsBefore = spy.MoveToCallCount;

            var threat = new GameObject("Chaser");
            spawned.Add(threat);
            threat.transform.position = new Vector3(3f, 0f, 0f); // threat to +x, direct away is -x (0, 0)

            brain.Blackboard.NearestThreat = threat.transform;
            brain.TickForTests();

            Assert.AreEqual(0, abilities.Used.Count, "Clone runner must never use SpeedBoost or Decoy");
            Assert.Greater(spy.MoveToCallCount, callsBefore);
            // With +60 deg bias from (-1, 0, 0), the flee target should have a non-zero z component.
            Assert.Greater(Mathf.Abs(spy.LastDestination.z), 0.5f, "Clone should diverge at an angle from the direct away vector");
        }

        [Test]
        public void DecoyUse_SpawnsCloneAtRunnerPosition_StripsSkillsAndRegistersDecoyLure()
        {
            var roster = new TeamRoster();
            var runnerGo = new GameObject("OriginalRunner");
            spawned.Add(runnerGo);
            runnerGo.transform.position = new Vector3(4f, 0f, -2f);

            var runner = runnerGo.AddComponent<Character>();
            runner.SetTeamForTests(Team.Runner);
            roster.Add(runner);

            BrainFactory.Add(runnerGo, Team.Runner, kind).Initialize(runner, roster, config);
            runnerGo.AddComponent<ChaseGame.Abilities.SpeedBoost>();
            var decoy = runnerGo.AddComponent<ChaseGame.Abilities.Decoy>();
            decoy.Configure(roster, config);

            decoy.Use(runner, Vector3.forward);

            Assert.IsTrue(decoy.IsCloneActive);
            Assert.IsNotNull(decoy.ActiveClone);
            spawned.Add(decoy.ActiveClone.gameObject);

            // 1. Spawned right at the caster's position
            Assert.AreEqual(runnerGo.transform.position, decoy.ActiveClone.transform.position);

            // 2. Registered in DecoyLure.Active, NOT in TeamRoster.Runners
            CollectionAssert.Contains(DecoyLure.Active, decoy.ActiveClone);
            Assert.AreEqual(1, roster.Runners.Count, "Clone must not be added to TeamRoster.Runners");

            // 3. Has RunnerAIBrain in clone mode, and cannot use abilities or be captured
            var cloneBrain = decoy.ActiveClone.GetComponent<IRunnerCloneBrain>();
            Assert.IsNotNull(cloneBrain);
            Assert.IsTrue(cloneBrain.IsClone);
            Assert.AreEqual(kind, BrainFactory.KindOf(decoy.ActiveClone.gameObject), "clone uses the spawner's brain kind");
            Assert.AreEqual(1, decoy.ActiveClone.GetComponents<AIBrain>().Length, "exactly one AI brain on the clone");

            var cloneChar = decoy.ActiveClone.GetComponent<Character>();
            Assert.IsNotNull(cloneChar);
            Assert.IsFalse(cloneChar.IsAbilityReady(0));
            Assert.IsFalse(cloneChar.IsAbilityReady(1));
            Assert.IsFalse(ChaseGame.Abilities.Gun.IsCapturable(cloneChar));

            // 4. Dismiss immediately removes and destroys the clone
            decoy.ActiveClone.Dismiss();
            Assert.IsFalse(decoy.IsCloneActive);
        }
        [Test]
        public void Flee_WithSkillsOnCooldown_StillMovesAway()
        {
            var (ch, spy, abilities, brain) = MakeRunner();
            abilities.ReadyIds.Clear();
            var threat = new GameObject("Chaser");
            spawned.Add(threat);
            threat.transform.position = new Vector3(3f, 0f, 0f);

            brain.Blackboard.NearestThreat = threat.transform;
            brain.TickForTests();

            Assert.GreaterOrEqual(spy.MoveToCallCount, 1);
            Assert.Less(spy.LastDestination.x, 0f);
            Assert.AreEqual(0, abilities.Used.Count);
            Assert.AreEqual(BehaviourId.Flee, brain.Blackboard.ActiveBehaviour);
        }

        [Test]
        public void ThreatLeaves_ReturnsToWander()
        {
            var (ch, spy, abilities, brain) = MakeRunner();
            var threat = new GameObject("Chaser");
            spawned.Add(threat);
            threat.transform.position = new Vector3(3f, 0f, 0f);
            brain.Blackboard.NearestThreat = threat.transform;
            brain.TickForTests();
            Assert.AreEqual(BehaviourId.Flee, brain.Blackboard.ActiveBehaviour);

            brain.Blackboard.NearestThreat = null;
            brain.TickForTests();
            Assert.AreEqual(BehaviourId.Wander, brain.Blackboard.ActiveBehaviour);
        }

        [Test]
        public void NoNavMesh_WanderFails_NoException()
        {
            var (ch, spy, abilities, brain) = MakeRunner();
            Assert.DoesNotThrow(brain.TickForTests);
            Assert.AreEqual(BehaviourId.Wander, brain.Blackboard.ActiveBehaviour);
        }

        [Test]
        public void ThreatMemory_KeepsRunnerAlertBrieflyAfterBreakingSight_ThenWanders()
        {
            var (ch, spy, abilities, brain) = MakeRunner();
            var threat = new GameObject("Chaser");
            spawned.Add(threat);
            threat.transform.position = new Vector3(3f, 0f, 0f);

            // Spotted at t=10s
            brain.Blackboard.Now = 10f;
            brain.Blackboard.NearestThreat = threat.transform;
            brain.TickForTests();
            Assert.AreEqual(BehaviourId.Flee, brain.Blackboard.ActiveBehaviour);

            // Sight broken 0.5s later: runner still remembers threat and does not Wander back out
            int abilitiesBefore = abilities.Used.Count;
            brain.Blackboard.Now = 10.5f;
            brain.Blackboard.NearestThreat = null;
            brain.TickForTests();
            Assert.AreEqual(BehaviourId.Flee, brain.Blackboard.ActiveBehaviour);
            Assert.AreEqual(abilitiesBefore, abilities.Used.Count, "should not spend skills while out of sight");

            // After memory expires (> ThreatMemorySeconds), runner returns to Wander
            brain.Blackboard.Now = 10f + config.ThreatMemorySeconds + 0.5f;
            brain.TickForTests();
            Assert.AreEqual(BehaviourId.Wander, brain.Blackboard.ActiveBehaviour);
        }
    }
}
