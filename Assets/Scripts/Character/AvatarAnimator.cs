using UnityEngine;

namespace DesafioDoMilhao
{
    /// <summary>
    /// Animação procedural do avatar em quadros discretos (estilo pixel art): parado (respiração),
    /// caminhando (pernas e braços alternados) e no ar (pernas recolhidas, braços erguidos).
    /// Usa o PlayerController do mesmo objeto, se existir; NPCs, sem física, ficam na animação "parado".
    /// </summary>
    [RequireComponent(typeof(AvatarRenderer))]
    public sealed class AvatarAnimator : MonoBehaviour
    {
        public enum State { Idle, Walk, Air }

        private const float Step = .05f;           // deslocamento mínimo, equivalente a "um pixel" do avatar
        private const float WalkFramesPerSecond = 10f;
        private const float IdleFramesPerSecond = 2f;

        private AvatarRenderer avatar;
        private PlayerController player;
        private float clock;

        public State Current { get; private set; }

        private void Awake()
        {
            avatar = GetComponent<AvatarRenderer>();
            player = GetComponent<PlayerController>();
            // Defasa NPCs para não respirarem todos em sincronia.
            clock = Mathf.Abs(transform.position.x * .37f) % 1f;
        }

        private void LateUpdate()
        {
            Current = Evaluate();
            clock += Time.deltaTime;
            Apply(OffsetsFor(Current, clock));
        }

        private State Evaluate()
        {
            if (player == null) return State.Idle;
            if (!player.Grounded) return State.Air;
            return Mathf.Abs(player.Velocity.x) > .1f ? State.Walk : State.Idle;
        }

        /// <summary>Deslocamentos dos grupos para um estado e instante. Público para validação e prévias.</summary>
        public static AvatarPoseOffsets OffsetsFor(State state, float time)
        {
            switch (state)
            {
                case State.Walk:
                {
                    var frame = Mathf.FloorToInt(time * WalkFramesPerSecond) % 4;
                    var leftUp = frame == 1 ? 2 * Step : 0f;
                    var rightUp = frame == 3 ? 2 * Step : 0f;
                    return new AvatarPoseOffsets
                    {
                        legLeft = new Vector2(frame == 1 ? Step : 0f, leftUp),
                        legRight = new Vector2(frame == 3 ? Step : 0f, rightUp),
                        // Braço oposto à perna que sobe, como numa passada real.
                        armLeft = new Vector2(0f, rightUp),
                        armRight = new Vector2(0f, leftUp),
                        upper = new Vector2(0f, frame % 2 == 1 ? Step : 0f)
                    };
                }
                case State.Air:
                    return AvatarPoseOffsets.FromPoseName("Pulando");
                default:
                {
                    var frame = Mathf.FloorToInt(time * IdleFramesPerSecond) % 2;
                    return new AvatarPoseOffsets { upper = new Vector2(0f, frame == 1 ? Step * .6f : 0f), armLeft = new Vector2(0f, frame == 1 ? Step * .6f : 0f), armRight = new Vector2(0f, frame == 1 ? Step * .6f : 0f) };
                }
            }
        }

        private void Apply(AvatarPoseOffsets offsets)
        {
            for (var i = 0; i < 5; i++)
            {
                var part = (AvatarPart)i;
                avatar.Group(part).localPosition = offsets.For(part);
            }
        }
    }
}
