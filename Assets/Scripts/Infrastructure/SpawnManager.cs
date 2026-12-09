using UnityEngine;
using VContainer.Unity;
using ChaseGame.Brains;
using ChaseGame.Characters;
using ChaseGame.Input;
using ChaseGame.Match;
using ChaseGame.AI;

namespace ChaseGame.Infrastructure
{
    // Match bootstrap (spec §9): spawns both teams from their spawn points, promotes one
    // character (slot 0 of the randomly chosen player team) to the human PlayerBrain and
    // the rest to AI brains, and points the follow camera at the player.
    // Replaces PlayerBootstrap.
    public sealed class SpawnManager : IStartable
    {
        private readonly CharacterFactory factory;
        private readonly ITeamRoster roster;
        private readonly IInputService input;
        private readonly SpawnSettings settings;

        public SpawnManager(
            CharacterFactory factory,
            ITeamRoster roster,
            IInputService input,
            SpawnSettings settings)
        {
            this.factory = factory;
            this.roster = roster;
            this.input = input;
            this.settings = settings;
        }

        // Pure: a coin flip decides which team the human plays.
        public static Team PickPlayerTeam(float roll) => roll < 0.5f ? Team.Chaser : Team.Runner;

        public static BrainKind ResolveBrainKind(Team team, MatchSetupOptions options)
            => team == Team.Chaser ? options.ChaserBrain : options.RunnerBrain;

        public static bool ResolveAdaptiveContext(Team team, MatchSetupOptions options)
            => team == Team.Chaser ? options.ChaserUseAdaptiveContext : options.RunnerUseAdaptiveContext;

        // Slot 0 of the player's team is the human, unless the match has no human at all.
        public static bool IsPlayerSlot(Team team, int index, Team playerTeam, MatchSetupOptions options)
            => options.HasHumanPlayer && team == playerTeam && index == 0;

        public static Team ResolvePlayerTeam(MatchSetupOptions options, float roll)
            => options != null && options.PreferredPlayerTeam.HasValue
                ? options.PreferredPlayerTeam.Value
                : PickPlayerTeam(roll);

        public static int ResolveSpawnCount(int availableSpawnPoints, MatchSetupOptions options)
        {
            if (availableSpawnPoints <= 0) return 0;
            if (options == null || options.TeamSize <= 0) return availableSpawnPoints;
            return Mathf.Clamp(options.TeamSize, 1, availableSpawnPoints);
        }

        public void Start()
        {
            Team playerTeam = ResolvePlayerTeam(MatchSetup.Effective, Random.value);

            SpawnTeam(Team.Chaser, settings.chaserPrefab, settings.chaserSpawnPoints, playerTeam);
            SpawnTeam(Team.Runner, settings.runnerPrefab, settings.runnerSpawnPoints, playerTeam);

            if (roster.PlayerCharacter != null)
            {
                ActivatePlayerCamera(roster.PlayerCharacter);
            }
        }

        // First person whenever the player's prefab carries a FirstPersonView rig; otherwise fall
        // back to the orbit camera, so a prefab without the rig still plays.
        private void ActivatePlayerCamera(Character player)
        {
            Transform camTransform = settings.followCamera != null ? settings.followCamera.transform : null;
            var view = player.GetComponent<FirstPersonView>();

            if (view != null && camTransform != null)
            {
                view.enabled = true;
                view.Activate(camTransform, CameraLookTouchPad.ActiveInstance);
                return;
            }

            if (settings.followCamera != null)
            {
                settings.followCamera.SetTarget(player.transform);
            }
        }

        private void SpawnTeam(Team team, Character prefab, Transform[] points, Team playerTeam)
        {
            if (prefab == null || points == null)
            {
                return;
            }

            var options = MatchSetup.Effective;
            AIConfig teamConfig = settings.aiConfig != null
                ? settings.aiConfig.WithOverrides(
                    ResolveAdaptiveContext(team, options),
                    options.VisionScale,
                    options.TickRateScale)
                : null;

            int spawnCount = ResolveSpawnCount(points.Length, options);
            for (int i = 0; i < spawnCount; i++)
            {
                var point = points[i];
                if (point == null)
                {
                    continue;
                }

                var character = factory.Spawn(prefab, point.position, point.rotation);

                foreach (var decoy in character.GetComponents<Abilities.Decoy>())
                {
                    decoy.Configure(roster, teamConfig);
                }

                bool isPlayer = IsPlayerSlot(team, i, playerTeam, MatchSetup.Effective);

                // Keep the first-person view model only on the character the human drives;
                // everyone else gets the full-body world model. Harmless on prefabs that have no
                // selector (the Runner today), and the selector itself falls back to the world
                // model if this call never happens.
                foreach (var selector in character.GetComponents<CharacterVisualSelector>())
                {
                    selector.Apply(isPlayer);
                }

                if (isPlayer)
                {
                    var brain = character.gameObject.AddComponent<PlayerBrain>();
                    Transform camTransform = settings.followCamera != null ? settings.followCamera.transform : null;
                    brain.Initialize(character, input, camTransform);
                    roster.PlayerCharacter = character;
                }
                else
                {
                    AttachAIBrain(character, team, teamConfig);
                }
            }
        }

        private void AttachAIBrain(Character character, Team team, AIConfig config)
        {
            var brain = BrainFactory.Add(character.gameObject, team, ResolveBrainKind(team, MatchSetup.Effective));
            brain.Initialize(character, roster, config);
        }
    }
}
