using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

namespace ArTiX.SoulsLike.Player
{
    public class LockSystem : MonoBehaviour
    {
        [SerializeField] private InputActionReference lockInput;
        [SerializeField] private Transform raycastCheck;
        [SerializeField] private float environmentCheckRadius;
        [SerializeField] private float maxLockDistance;
        [SerializeField] private LayerMask enemyLayer;
        [SerializeField] private LayerMask environmentLayer;
        [SerializeField] private AnimationCurve angleDifImportanceOverMaxDistance;
        [SerializeField] private AnimationCurve distanceImportanceOverMaxDistance;
        [SerializeField] private Animator cameraAnimator;
        [SerializeField] private CinemachineCamera lockedCamera;

        private const string DEFAULT_CAMERA_STATE = "Default";
        private const string LOCKED_CAMERA_STATE = "Locked";

        private bool isLocked;

        private void Awake()
        {
            lockInput.action.Enable();
            lockInput.action.performed += OnLock;
        }

        private void OnLock(InputAction.CallbackContext ctxt)
        {
            if (!isLocked)
            {
                Vector3 position = raycastCheck.position;
                Collider[] touchedEnemies = Physics.OverlapSphere(position, maxLockDistance, enemyLayer);
                if (touchedEnemies.Length > 0)
                {
                    Transform lockedTarget = null;
                    Vector3 selfToEnemy;
                    Vector3 forward = raycastCheck.forward;
                    float angle;
                    float distance;
                    float distanceRatio;
                    float currentResult = 0;
                    foreach (Collider enemy in touchedEnemies)
                    {
                        selfToEnemy = enemy.transform.position - position;
                        distance = selfToEnemy.magnitude;
                        if (Physics.SphereCast(position, environmentCheckRadius, selfToEnemy, out _, distance, environmentLayer))
                        {
                            Debug.Log("Obstacle touched");
                            continue;
                        }

                        angle = 180 - Vector3.Angle(forward, selfToEnemy);
                        distanceRatio = distance / maxLockDistance;
                        angle *= angleDifImportanceOverMaxDistance.Evaluate(distanceRatio);
                        distance *= distanceImportanceOverMaxDistance.Evaluate(distanceRatio);
                        if (distance + angle > currentResult)
                        {
                            currentResult = distance + angle;
                            lockedTarget = enemy.transform;
                        }
                    }

                    if (lockedTarget != null)
                    {
                        Debug.Log(lockedTarget);
                        cameraAnimator.Play(LOCKED_CAMERA_STATE);
                        isLocked = true;
                        lockedCamera.LookAt = lockedTarget;
                    }
                }
            }
            else
            {
                cameraAnimator.Play(DEFAULT_CAMERA_STATE);
                lockedCamera.LookAt = null;
                isLocked = false;
            }
        }

        private void OnDestroy()
        {
            lockInput.action.performed -= OnLock;
        }
    }
}
