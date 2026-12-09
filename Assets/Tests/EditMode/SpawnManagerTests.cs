using NUnit.Framework;
using ChaseGame.Characters;
using ChaseGame.Infrastructure;
using ChaseGame.AI;

namespace ChaseGame.Tests
{
    public class SpawnManagerTests
    {
        [Test]
        public void PickPlayerTeam_LowRoll_IsChaser()
        {
            Assert.AreEqual(Team.Chaser, SpawnManager.PickPlayerTeam(0f));
            Assert.AreEqual(Team.Chaser, SpawnManager.PickPlayerTeam(0.49f));
        }

        [Test]
        public void PickPlayerTeam_HighRoll_IsRunner()
        {
            Assert.AreEqual(Team.Runner, SpawnManager.PickPlayerTeam(0.5f));
            Assert.AreEqual(Team.Runner, SpawnManager.PickPlayerTeam(0.99f));
        }

        [TearDown]
        public void TearDown() { MatchSetup.Current = null; }

        [Test]
        public void ResolveBrainKind_DefaultOptions_IsBehaviourTreeForBoth()
        {
            var options = MatchSetup.Effective;
            Assert.AreEqual(BrainKind.BehaviourTree, SpawnManager.ResolveBrainKind(Team.Chaser, options));
            Assert.AreEqual(BrainKind.BehaviourTree, SpawnManager.ResolveBrainKind(Team.Runner, options));
            Assert.IsTrue(options.HasHumanPlayer);
        }

        [Test]
        public void ResolveBrainKind_UsesPerTeamOption()
        {
            var options = new MatchSetupOptions { ChaserBrain = BrainKind.Fsm, RunnerBrain = BrainKind.BehaviourTree };
            Assert.AreEqual(BrainKind.Fsm, SpawnManager.ResolveBrainKind(Team.Chaser, options));
            Assert.AreEqual(BrainKind.BehaviourTree, SpawnManager.ResolveBrainKind(Team.Runner, options));
        }

        [Test]
        public void Effective_ReturnsCurrentWhenSet()
        {
            var options = new MatchSetupOptions { HasHumanPlayer = false };
            MatchSetup.Current = options;
            Assert.AreSame(options, MatchSetup.Effective);
        }

        [Test]
        public void IsPlayerSlot_NoHumanPlayer_AlwaysFalse()
        {
            var options = new MatchSetupOptions { HasHumanPlayer = false };
            for (int i = 0; i < 4; i++)
            {
                Assert.IsFalse(SpawnManager.IsPlayerSlot(Team.Chaser, i, Team.Chaser, options));
                Assert.IsFalse(SpawnManager.IsPlayerSlot(Team.Runner, i, Team.Runner, options));
            }
        }

        [Test]
        public void IsPlayerSlot_Default_OnlySlot0OfPlayerTeam()
        {
            var options = new MatchSetupOptions();
            Assert.IsTrue(SpawnManager.IsPlayerSlot(Team.Runner, 0, Team.Runner, options));
            Assert.IsFalse(SpawnManager.IsPlayerSlot(Team.Runner, 1, Team.Runner, options));
            Assert.IsFalse(SpawnManager.IsPlayerSlot(Team.Chaser, 0, Team.Runner, options));
        }

        [Test]
        public void CreateForPlay_MapsDifficultyToExpectedAIArchitecture()
        {
            var easy = MatchSetupOptions.CreateForPlay(Team.Chaser, 2, BotDifficulty.Easy);
            Assert.AreEqual(Team.Chaser, easy.PreferredPlayerTeam);
            Assert.AreEqual(2, easy.TeamSize);
            Assert.AreEqual(BrainKind.Fsm, easy.ChaserBrain);
            Assert.AreEqual(BrainKind.Fsm, easy.RunnerBrain);
            Assert.IsFalse(easy.ChaserUseAdaptiveContext);
            Assert.Less(easy.VisionScale, 1f);

            var medium = MatchSetupOptions.CreateForPlay(Team.Runner, 3, BotDifficulty.Medium);
            Assert.AreEqual(Team.Runner, medium.PreferredPlayerTeam);
            Assert.AreEqual(3, medium.TeamSize);
            Assert.AreEqual(BrainKind.BehaviourTree, medium.ChaserBrain);
            Assert.IsFalse(medium.ChaserUseAdaptiveContext);
            Assert.IsFalse(medium.RunnerUseAdaptiveContext);

            var hard = MatchSetupOptions.CreateForPlay(Team.Chaser, 4, BotDifficulty.Hard);
            Assert.AreEqual(BrainKind.BehaviourTree, hard.ChaserBrain);
            Assert.IsTrue(hard.ChaserUseAdaptiveContext);
            Assert.IsTrue(hard.RunnerUseAdaptiveContext);
        }

        [Test]
        public void ResolvePlayerTeam_RespectsPreferredTeamOrFallsBackToRoll()
        {
            var chosen = new MatchSetupOptions { PreferredPlayerTeam = Team.Runner };
            Assert.AreEqual(Team.Runner, SpawnManager.ResolvePlayerTeam(chosen, 0.0f));

            var random = new MatchSetupOptions { PreferredPlayerTeam = null };
            Assert.AreEqual(Team.Chaser, SpawnManager.ResolvePlayerTeam(random, 0.1f));
            Assert.AreEqual(Team.Runner, SpawnManager.ResolvePlayerTeam(random, 0.9f));
        }

        [Test]
        public void ResolveSpawnCount_ClampsToAvailableSpawnPoints()
        {
            Assert.AreEqual(4, SpawnManager.ResolveSpawnCount(4, new MatchSetupOptions { TeamSize = 0 }));
            Assert.AreEqual(2, SpawnManager.ResolveSpawnCount(4, new MatchSetupOptions { TeamSize = 2 }));
            Assert.AreEqual(4, SpawnManager.ResolveSpawnCount(4, new MatchSetupOptions { TeamSize = 10 }));
        }
    }
}
