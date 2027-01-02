using ArTiX.Utils;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

namespace ArTiX.SoulsLike.Player
{
    [RequireComponent(typeof(Rigidbody))]
    public class PlayerMovement : MonoBehaviour
    {
        #region Variables

        [SerializeField] private PlayerDataSO datas;
        [SerializeField] private CapsuleCollider capsule;

        private const float SKIN_WIDTH = .015f;

        // REFERENCES
        private Rigidbody body;

        private StateMachine stateMachine;
        private IdleState idleState;
        private WalkState walkState;
        private JumpState jumpState;
        private RollState rollState;
        private FallingState fallingState;

        public Vector3 Velocity { get; private set; }
        public Vector3 Acceleration { get; set; }
        public float MaxSpeedMultiplier { get; set; }
        private Vector3 gravity;
        public float Gravity
        {
            get => gravity.y;
            set => gravity.y = value;
        }
        public Vector3 Position => body.position;

        private bool wantsToJump;
        private Coroutine jumpBufferCoroutine;
        public bool IsJumping { get; set; }

        #endregion

        private void Awake()
        {
            body = GetComponent<Rigidbody>();

            stateMachine = new StateMachine();
            idleState = new IdleState(datas, this);
            walkState = new WalkState(datas, this);
            jumpState = new JumpState(datas, this);
            rollState = new RollState(datas, this);
            fallingState = new FallingState(datas, this);

            stateMachine.SwitchState(idleState);

            datas.JumpInput.performed += OnJump;
        }

        private void FixedUpdate()
        {
            if (IsOnGround())
            {
                if (wantsToJump)
                {
                    wantsToJump = false;
                    if (jumpBufferCoroutine != null)
                        StopCoroutine(jumpBufferCoroutine);

                    stateMachine.SwitchState(jumpState);
                }
                else
                {
                    const float MIN_MOVE_VELOCITY = 0.5f;
                    if (Velocity.sqrMagnitude <= MIN_MOVE_VELOCITY && !datas.MoveInput.IsPressed())
                    {
                        stateMachine.SwitchState(idleState);
                    }
                    else
                    {
                        stateMachine.SwitchState(walkState);
                    }
                }
            }
            else if (!IsJumping)
            {
                stateMachine.SwitchState(fallingState);
            }

            stateMachine.Update();

            Velocity += Acceleration * Time.fixedDeltaTime;
            ClampVelocity();

            Vector3 moveAmout = Velocity * Time.fixedDeltaTime;
            moveAmout = CollideAndSlide(body.position, moveAmout, false, moveAmout);
            Debug.DrawLine(body.position, body.position + moveAmout, Color.red, .3f);

            if (!IsOnGround())
            {
                Vector3 trueGravity = gravity * Time.fixedDeltaTime;
                moveAmout += CollideAndSlide(body.position + moveAmout, trueGravity, true, trueGravity);
            }

            body.MovePosition(body.position + moveAmout);
        }

        private void ClampVelocity()
        {
            if (IsOnGround() && !IsJumping)
            {
                Velocity = Vector3.ClampMagnitude(Velocity, datas.MaxWalkSpeed * MaxSpeedMultiplier);
            }
            else
            {
                Vector3 horizontalVelocity = Velocity;
                horizontalVelocity.y = 0;
                horizontalVelocity = Vector3.ClampMagnitude(horizontalVelocity, datas.MaxAirHorizontalSpeed * MaxSpeedMultiplier);
                Velocity = horizontalVelocity + Vector3.up * Mathf.Max(Velocity.y, -datas.MaxFallSpeed);
            }
        }

        private void OnJump(InputAction.CallbackContext ctxt)
        {
            wantsToJump = true;
            if (!IsOnGround())
            {
                if (jumpBufferCoroutine != null)
                    StopCoroutine(jumpBufferCoroutine);

                jumpBufferCoroutine = StartCoroutine(JumpBuffer());
            }
        }

        private IEnumerator JumpBuffer()
        {
            yield return new WaitForSeconds(datas.JumpBufferDuration);

            wantsToJump = false;
            jumpBufferCoroutine = null;
        }

        public void KillMovement()
        {
            Acceleration = Velocity = gravity = Vector3.zero;
        }

        public void SetYVelocity(float yVelocity)
        {
            Velocity = new Vector3(Velocity.x, yVelocity, Velocity.z);
        }

        // https://www.youtube.com/watch?v=YR6Q7dUz2uk&t=557s
        private Vector3 CollideAndSlide(Vector3 position, Vector3 velocity, bool gravityPass, Vector3 initialVelocity, int depth = 0)
        {
            const int DEPTH_LIMIT = 5;
            if (depth > DEPTH_LIMIT) return Vector3.zero;

            Vector3 capsuleTop = Vector3.up * (capsule.height * capsule.transform.localScale.y);

            float radius = capsule.radius - SKIN_WIDTH;
            Vector3 point1 = position + Vector3.up * radius;
            Vector3 point2 = position + capsuleTop + Vector3.down * radius;

            if (IsOnGround(position) && !IsOnGround(position + velocity))
            {
                GetGroundCast(position, out RaycastHit groundHit);
                Debug.Log("Fix slope");
                velocity = ProjectAndScale(velocity, groundHit.normal);
            }

            if (Physics.CapsuleCast(
                point1,
                point2,
                radius: radius,
                direction: velocity.normalized,
                hitInfo: out RaycastHit hit,
                maxDistance: velocity.magnitude + SKIN_WIDTH,
                layerMask: datas.EnvironmentLayer)
            )
            {
                Vector3 selfToSurface = velocity.normalized * (hit.distance - SKIN_WIDTH);
                if (selfToSurface.magnitude <= SKIN_WIDTH)
                    selfToSurface = Vector3.zero;

                Vector3 leftoverVelocity = velocity - selfToSurface;
                if (Vector3.Angle(Vector3.up, hit.normal) <= datas.MaxSlopeAngle)
                {
                    if (gravityPass)
                        return selfToSurface;

                    leftoverVelocity = ProjectAndScale(leftoverVelocity, hit.normal);
                }
                else
                {
                    float scale = 1 - Vector3.Dot(
                        lhs: new Vector3(hit.normal.x, 0, hit.normal.z).normalized,
                        rhs: -new Vector3(initialVelocity.x, 0, initialVelocity.z).normalized
                    );

                    if (IsOnGround(position) && !gravityPass)
                    {
                        leftoverVelocity = ProjectAndScale(
                            new Vector3(leftoverVelocity.x, 0, leftoverVelocity.z),
                            new Vector3(hit.normal.x, 0, hit.normal.z)
                        );

                        leftoverVelocity *= scale;
                    }
                    else
                        leftoverVelocity = ProjectAndScale(leftoverVelocity, hit.normal) * scale;
                }

                return selfToSurface + CollideAndSlide(
                    position: position + selfToSurface,
                    velocity: leftoverVelocity,
                    gravityPass,
                    initialVelocity,
                    depth + 1
                );
            }

            return velocity;
        }

        private Vector3 ProjectAndScale(Vector3 vector, Vector3 normal)
        {
            return Vector3.ProjectOnPlane(vector, normal).normalized * vector.magnitude;
        }

        private bool GetGroundCast(Vector3 position, out RaycastHit hit)
        {
            return Physics.SphereCast(
                origin: position + (SKIN_WIDTH + capsule.radius) * Vector3.up,
                radius: capsule.radius,
                direction: Vector3.down,
                out hit,
                maxDistance: 2 * SKIN_WIDTH,
                layerMask: datas.EnvironmentLayer);
        }

        private bool IsOnGround(Vector3 position)
        {
            return GetGroundCast(position, out _);
        }

        private bool IsOnGround()
        {
            return IsOnGround(body.position);
        }

        private void OnDestroy()
        {
            datas.JumpInput.performed -= OnJump;
        }
    }
}
