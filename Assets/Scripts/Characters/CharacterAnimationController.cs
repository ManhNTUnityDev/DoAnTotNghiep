using UnityEngine;
using ChaseGame.Characters;
using ChaseGame.Abilities;

namespace ChaseGame.Characters
{
    [RequireComponent(typeof(Animator))]
    public class CharacterAnimationController : MonoBehaviour
    {
        [SerializeField] private Character character;
        [SerializeField] private CharacterMovement movement;
        [SerializeField] private CharacterAbilities abilities;

        private Animator animator;
        private ICharacterAbilities iAbilities;
        private ICharacterMovement iMovement;
        private bool hasJailedParameter;
        private bool hasSpeedMultiplierParameter;

        // Animator Hashes
        private static readonly int SpeedHash = Animator.StringToHash("Speed");
        private static readonly int SpeedMultiplierHash = Animator.StringToHash("SpeedMultiplier");
        private static readonly int IsJailedHash = Animator.StringToHash("IsJailed");
        private static readonly int OnAbilityHash = Animator.StringToHash("OnAbility");
        private static readonly int AbilityIDHash = Animator.StringToHash("AbilityID");

        private void Awake()
        {
            animator = GetComponent<Animator>();

            // Characters are driven by CharacterController on the parent root; leaving root
            // motion on a child visual accumulates clip RootT drift into localPosition with no
            // gravity (e.g. RunnerNPC slowly floating above the ground while running).
            animator.applyRootMotion = false;
            
            // If references are not assigned in Inspector, try to find them on parent/self
            if (character == null) character = GetComponentInParent<Character>();
            if (movement == null) movement = GetComponentInParent<CharacterMovement>();
            if (abilities == null) abilities = GetComponentInParent<CharacterAbilities>();

            iMovement = movement;
            iAbilities = abilities;
            hasJailedParameter = HasParameter(animator, "IsJailed", AnimatorControllerParameterType.Bool);
            hasSpeedMultiplierParameter = HasParameter(animator, "SpeedMultiplier", AnimatorControllerParameterType.Float);
        }

        // Guards against controllers that don't declare optional parameters (Unity logs a warning
        // every frame for a missing parameter).
        private static bool HasParameter(Animator target, string parameterName, AnimatorControllerParameterType type)
        {
            if (target == null || target.runtimeAnimatorController == null)
            {
                return false;
            }

            foreach (var parameter in target.parameters)
            {
                if (parameter.type == type && parameter.name == parameterName)
                {
                    return true;
                }
            }

            return false;
        }

        private void OnEnable()
        {
            if (iAbilities != null)
            {
                iAbilities.OnAbilityUsed += HandleAbilityUsed;
            }
        }

        private void OnDisable()
        {
            if (iAbilities != null)
            {
                iAbilities.OnAbilityUsed -= HandleAbilityUsed;
            }
        }

        private void Update()
        {
            if (character == null) return;

            // 1. Update Speed for Locomotion blend tree.
            // Speed is NORMALIZED to 0..1 (current planar speed / current max speed), not raw m/s:
            // every locomotion blend tree in the project is authored against 0..1 thresholds
            // (NPC.controller uses 0 / 0.5 / 1 with m_MaxThreshold: 1). Feeding raw m/s pinned
            // every character to its top clip and made the walk clips dead code.
            if (iMovement != null && movement != null)
            {
                var cc = character.GetComponent<CharacterController>();

                // If it's a NavMeshAgent based movement (Runner AI often uses MoveTo), 
                // the velocity might be from NavMeshAgent. Let's use the local plane velocity.
                Vector3 horizontalVelocity = cc != null ? new Vector3(cc.velocity.x, 0, cc.velocity.z) : Vector3.zero;

                float normalizedSpeed = NormalizeSpeed(horizontalVelocity.magnitude, movement.MaxSpeed);

                // MaxSpeed already includes the SpeedBoost multiplier, so Speed stays in 0..1 while
                // SpeedMultiplier scales locomotion playback rate only when boosted.
                animator.SetFloat(SpeedHash, normalizedSpeed, 0.1f, Time.deltaTime);

                if (hasSpeedMultiplierParameter)
                {
                    animator.SetFloat(
                        SpeedMultiplierHash,
                        ComputeLocomotionPlaybackSpeed(normalizedSpeed, movement.SpeedMultiplier),
                        0.1f,
                        Time.deltaTime);
                }
            }

            // 2. Update Capture State (Jailed) — drives the caged idle pose.
            if (hasJailedParameter)
            {
                animator.SetBool(IsJailedHash, character.CaptureState == CaptureState.Jailed);
            }
        }

        /// <summary>Raised by the footstep AnimationEvent; a footstep sound can hook on here.</summary>
        public event System.Action OnFootstep;

        /// <summary>
        /// Receiver for the "PlayFootstep" AnimationEvent baked into Armature_Chic_FPP_Walk.
        /// Unity delivers animation events only to components sitting on the Animator's own
        /// GameObject, which is exactly where this component lives on both visual prefabs.
        ///
        /// Nothing in the project defined this method, which went unnoticed for as long as the
        /// chaser had no Animator Controller at all - the clip never played, so the event never
        /// fired. Now that it plays, Unity logged "has no receiver!" on every single step.
        /// </summary>
        public void PlayFootstep()
        {
            OnFootstep?.Invoke();
        }

        // Pure helper: current planar speed as a 0..1 fraction of the character's current top speed.
        public static float NormalizeSpeed(float planarSpeed, float maxSpeed)
        {
            if (maxSpeed <= 0.01f)
            {
                return 0f;
            }

            return Mathf.Clamp01(planarSpeed / maxSpeed);
        }

        // Pure helper: scales the Locomotion state playback speed with SpeedBoost only while moving,
        // keeping Idle at 1x even if SpeedBoost is active while standing still.
        public static float ComputeLocomotionPlaybackSpeed(float normalizedSpeed, float speedMultiplier)
        {
            float clampedMultiplier = Mathf.Max(0.1f, speedMultiplier);
            return Mathf.Lerp(1f, clampedMultiplier, Mathf.Clamp01(normalizedSpeed));
        }

        private void HandleAbilityUsed(int abilityId)
        {
            // ResetTrigger first: abilities with no clip of their own (Chaser AbilityID 1 =
            // SpeedBoost, Runner AbilityID 0 = SpeedBoost) set OnAbility with no transition to
            // consume it, so the trigger stays latched and would fire at the wrong moment on the
            // NEXT ability whose AbilityID does have a transition.
            animator.ResetTrigger(OnAbilityHash);
            animator.SetInteger(AbilityIDHash, abilityId);
            animator.SetTrigger(OnAbilityHash);
        }
    }
}
