using UnityEngine;

namespace DesafioDoMilhao
{
    [RequireComponent(typeof(Rigidbody2D), typeof(CapsuleCollider2D))]
    public sealed class PlayerController : MonoBehaviour
    {
        public const float GravityScale = 3.2f;
        public const float MoveSpeed = 5.2f;
        // Altura do pulo = v² / (2·g·escala) ≈ 13,2² / (2 · 9,81 · 3,2) ≈ 2,8 u: alcança as plataformas (2,49 u).
        public const float JumpVelocity = 13.2f;
        private const float AutosaveInterval = 2f;
        private static readonly Vector2 GroundProbeSize = new Vector2(.5f, .08f);

        private Rigidbody2D body;
        private GameBootstrap bootstrap;
        private float horizontal;
        private bool touchLeft, touchRight;
        private float saveTimer;
        private AvatarRenderer avatar;
        private bool facingRight = true;
        public Interactable Nearby { get; private set; }
        public bool Grounded { get; private set; }
        public Vector2 Velocity => body != null ? body.linearVelocity : Vector2.zero;

        public void Configure(GameBootstrap owner)
        {
            bootstrap = owner;
            body = GetComponent<Rigidbody2D>();
            avatar = GetComponent<AvatarRenderer>();
        }

        private void Update()
        {
            if (bootstrap == null || !bootstrap.CanControlWorld)
            {
                horizontal = 0f; Nearby = null; return;
            }
            var left = Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow) || touchLeft;
            var right = Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow) || touchRight;
            horizontal = (right ? 1f : 0f) - (left ? 1f : 0f);
            if (horizontal != 0f)
            {
                var rightFacing = horizontal > 0;
                if (rightFacing != facingRight) { facingRight = rightFacing; transform.localScale = new Vector3(facingRight ? 1 : -1, 1, 1); }
            }
            if ((Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))) RequestJump();
            if (Input.GetKeyDown(KeyCode.E)) bootstrap.Interact();
            // Esc é tratado em um único lugar (GameUI) para a pausa não abrir e fechar no mesmo quadro.
            Nearby = bootstrap.World.FindClosest(transform.position);
            saveTimer += Time.deltaTime;
            if (saveTimer > AutosaveInterval) { saveTimer = 0f; bootstrap.Session.SetWorldPosition(WorldBuilder.ToSourceX(transform.position.x), true); }
        }

        private void FixedUpdate()
        {
            if (body == null) return;
            Grounded = IsGrounded();
            var velocity = body.linearVelocity;
            velocity.x = horizontal * MoveSpeed;
            body.linearVelocity = velocity;
        }

        public void RequestJump()
        {
            if (bootstrap == null || !bootstrap.CanControlWorld || !IsGrounded()) return;
            var velocity = body.linearVelocity; velocity.y = JumpVelocity; body.linearVelocity = velocity;
            Grounded = false;
            bootstrap.PlayTone(510);
        }

        public void SetTouchLeft(bool held) => touchLeft = held;
        public void SetTouchRight(bool held) => touchRight = held;
        public void RefreshAppearance() => avatar?.Render(bootstrap.Session.Avatar);

        public void TeleportToSource(float sourceX)
        {
            var position = new Vector2(WorldBuilder.ToWorldX(sourceX), WorldBuilder.StandingY + .02f);
            // Move também o Transform: com interpolação, só o body.position deixaria o quadro atual no lugar antigo.
            body.position = position; transform.position = position; body.linearVelocity = Vector2.zero;
            bootstrap.Session.SetWorldPosition(sourceX, true);
        }

        /// <summary>
        /// Sonda fina sob a sola. Só conta como chão quando o jogador não está subindo: ao atravessar uma
        /// plataforma de mão única por baixo, a sonda a toca, mas isso não pode liberar um pulo no ar.
        /// </summary>
        private bool IsGrounded()
        {
            if (body == null || body.linearVelocity.y > .1f) return false;
            var probe = (Vector2)transform.position + Vector2.down * WorldBuilder.AvatarFootOffset;
            return Physics2D.OverlapBox(probe, GroundProbeSize, 0f, 1 << WorldBuilder.GroundLayer) != null;
        }

        private void OnDisable()
        {
            if (bootstrap != null) bootstrap.Session.SetWorldPosition(WorldBuilder.ToSourceX(transform.position.x), true);
        }
    }
}
