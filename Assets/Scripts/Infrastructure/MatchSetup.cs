using ChaseGame.AI;
using ChaseGame.Characters;
using UnityEngine;

namespace ChaseGame.Infrastructure
{
    public enum BotDifficulty
    {
        Easy = 0,
        Medium = 1,
        Hard = 2,
    }

    // How the next Game scene sets up its match. Normal play from the Match Setup screen
    // populates Current with the player's chosen role, team size (1v1..4v4), and bot difficulty;
    // leaving Current null falls back to defaults (one human player, 4v4, Adaptive BT).
    public sealed class MatchSetupOptions
    {
        public bool HasHumanPlayer = true;
        public Team? PreferredPlayerTeam = null;
        public int TeamSize = 0; // 0 = use all available spawn points; 1..4 = spawn N per team
        public BotDifficulty Difficulty = BotDifficulty.Hard;
        public BrainKind ChaserBrain = BrainKind.BehaviourTree;
        public BrainKind RunnerBrain = BrainKind.BehaviourTree;
        public bool ChaserUseAdaptiveContext = true;
        public bool RunnerUseAdaptiveContext = true;
        public float VisionScale = 1f;
        public float TickRateScale = 1f;

        public static MatchSetupOptions CreateForPlay(Team playerTeam, int teamSize, BotDifficulty difficulty)
        {
            var options = new MatchSetupOptions
            {
                HasHumanPlayer = true,
                PreferredPlayerTeam = playerTeam,
                TeamSize = Mathf.Clamp(teamSize, 1, 4),
                Difficulty = difficulty,
            };

            switch (difficulty)
            {
                case BotDifficulty.Easy:
                    options.ChaserBrain = BrainKind.Fsm;
                    options.RunnerBrain = BrainKind.Fsm;
                    options.ChaserUseAdaptiveContext = false;
                    options.RunnerUseAdaptiveContext = false;
                    options.VisionScale = 0.75f;
                    options.TickRateScale = 0.65f;
                    break;

                case BotDifficulty.Medium:
                    options.ChaserBrain = BrainKind.BehaviourTree;
                    options.RunnerBrain = BrainKind.BehaviourTree;
                    options.ChaserUseAdaptiveContext = false;
                    options.RunnerUseAdaptiveContext = false;
                    options.VisionScale = 1f;
                    options.TickRateScale = 1f;
                    break;

                default: // Hard
                    options.ChaserBrain = BrainKind.BehaviourTree;
                    options.RunnerBrain = BrainKind.BehaviourTree;
                    options.ChaserUseAdaptiveContext = true;
                    options.RunnerUseAdaptiveContext = true;
                    options.VisionScale = 1f;
                    options.TickRateScale = 1f;
                    break;
            }

            return options;
        }
    }

    public static class MatchSetup
    {
        public static MatchSetupOptions Current;

        // Read twice per spawned character, so the no-simulation case shares one instance
        // rather than allocating a fresh default each time. Callers only read it.
        private static readonly MatchSetupOptions Defaults = new MatchSetupOptions();

        public static MatchSetupOptions Effective => Current ?? Defaults;
    }
}
