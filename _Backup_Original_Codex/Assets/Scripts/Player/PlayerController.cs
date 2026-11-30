using UnityEngine;

namespace DesafioDoMilhao
{
    [RequireComponent(typeof(Rigidbody2D), typeof(CapsuleCollider2D))]
    public sealed class PlayerController : MonoBehaviour
    {
        private Rigidbody2D body;
        private GameBootstrap bootstrap;
        private float horizontal;
        private bool touchLeft, touchRight;
        private float saveTimer;
        private AvatarRenderer avatar;
        private bool facingRight = true;
        public Interactable Nearby { get; private set; }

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
            if (Input.GetKeyDown(KeyCode.Escape)) bootstrap.UI.ShowPause();
            Nearby = bootstrap.World.FindClosest(transform.position);
            saveTimer += Time.deltaTime;
            if (saveTimer > 2f) { saveTimer = 0f; bootstrap.Session.SetWorldPosition(WorldBuilder.ToSourceX(transform.position.x), true); }
        }

        private void FixedUpdate()
        {
            if (body == null) return;
            var velocity = body.linearVelocity;
            velocity.x = horizontal * 5.2f;
            body.linearVelocity = velocity;
        }

        public void RequestJump()
        {
            if (bootstrap == null || !bootstrap.CanControlWorld || !IsGrounded()) return;
            var velocity = body.linearVelocity; velocity.y = 0; body.linearVelocity = velocity;
            body.AddForce(Vector2.up * 9.2f, ForceMode2D.Impulse);
            bootstrap.PlayTone(510);
        }

        public void SetTouchLeft(bool held) => touchLeft = held;
        public void SetTouchRight(bool held) => touchRight = held;
        public void RefreshAppearance() => avatar?.Render(bootstrap.Session.Avatar);

        public void TeleportToSource(float sourceX)
        {
            var position = body.position; position.x = WorldBuilder.ToWorldX(sourceX); position.y = -2.0f;
            body.position = position; body.linearVelocity = Vector2.zero;
            bootstrap.Session.SetWorldPosition(sourceX, true);
        }

        private bool IsGrounded()
        {
            var hit = Physics2D.OverlapCircle(transform.position + Vector3.down * .91f, .16f, 1 << 6);
            return hit != null;
        }

        private void OnDisable()
        {
            if (bootstrap != null) bootstrap.Session.SetWorldPosition(WorldBuilder.ToSourceX(transform.position.x), true);
        }
    }
}
