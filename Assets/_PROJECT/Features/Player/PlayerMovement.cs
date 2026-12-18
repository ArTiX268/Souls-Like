using ArTiX.Utils;
using UnityEngine;

namespace ArTiX.SoulsLike.Player
{
    [RequireComponent(typeof(Rigidbody))]
    public class PlayerMovement : MonoBehaviour
    {
        [SerializeField] private PlayerDataSO datas;
        [SerializeField] private CapsuleCollider capsule;

        // REFERENCES
        private Rigidbody body;

        private StateMachine stateMachine;
        private IdleState idleState;
        private WalkState walkState;
        private JumpState jumpState;
        private RollState rollState;

        public Vector3 Velocity { get; private set; }
        public Vector3 Acceleration { get; set; }
        public Vector3 Position => body.position;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();

            stateMachine = new StateMachine();
            idleState = new IdleState(datas, this);
            walkState = new WalkState(datas, this);
            jumpState = new JumpState(datas, this);
            rollState = new RollState(datas, this);

            stateMachine.SwitchState(idleState);
        }

        private void Update()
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

        private void FixedUpdate()
        {
            stateMachine.Update();

            Velocity += Acceleration * Time.fixedDeltaTime;
            Velocity = Vector3.ClampMagnitude(Velocity, datas.MaxWalkSpeed);

            Vector3 displacment = Time.fixedDeltaTime * Velocity +
                0.5f * Time.fixedDeltaTime * Time.fixedDeltaTime * Acceleration;

            displacment = CollideAndSlide(body.position, displacment, false, displacment);

            body.MovePosition(body.position + displacment);
        }

        public void KillMovement()
        {
            Acceleration = Velocity = Vector3.zero;
        }

        // https://www.youtube.com/watch?v=YR6Q7dUz2uk&t=557s
        private Vector3 CollideAndSlide(Vector3 position, Vector3 velocity, bool gravityPass, Vector3 initialVelocity, int depth = 0)
        {
            const int DEPTH_LIMIT = 5;
            if (depth > DEPTH_LIMIT) return Vector3.zero;

            const float SKIN_WIDTH = 0.015f;

            if (Physics.CapsuleCast(
                point1: position,
                point2: position + Vector3.up * (capsule.height * capsule.transform.localScale.y),
                radius: capsule.radius,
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
                    if (gravityPass) return selfToSurface;

                    leftoverVelocity = ProjectAndScale(leftoverVelocity, hit.normal);
                }
                else
                {
                    float scale = 1 - Vector3.Dot(
                        lhs: new Vector3(hit.normal.x, 0, hit.normal.z).normalized,
                        rhs: -new Vector3(initialVelocity.x, 0, initialVelocity.z).normalized
                        );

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
    }
}
