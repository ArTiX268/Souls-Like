using UnityEngine;
using UnityEngine.InputSystem;

namespace ArTiX.SoulsLike.Player
{
    public class LockSystem : MonoBehaviour
    {
        [SerializeField] private CameraDatasSO datas;
        [SerializeField] private Transform cameraAnchor;
        [SerializeField] private Transform raycastCheck;
        [SerializeField] private Animator cameraAnimator;

        private const string DEFAULT_CAMERA_STATE = "Default";
        private const string LOCKED_CAMERA_STATE = "Locked";

        [SerializeField] private Transform lockObjectLookAt;

        private Transform lockedEnemy;
        public bool IsLocked => lockedEnemy != null;

        private void Awake()
        {
            datas.LockInput.performed += OnLock;
        }

        private void LateUpdate()
        {
            if (!IsLocked) return;

            Quaternion targetRotation =
                Quaternion.LookRotation(lockedEnemy.position - cameraAnchor.position, Vector3.up);
            cameraAnchor.rotation = Quaternion.Slerp(cameraAnchor.rotation, targetRotation, Time.deltaTime * datas.LockSpeed);

            lockObjectLookAt.position = Vector3.Lerp(
                a: raycastCheck.position,
                b: lockedEnemy.position,
                t: datas.LookAtObjectInterpolationBetweenEnemyAndPlayer
            );
        }

        private void OnLock(InputAction.CallbackContext ctxt)
        {
            if (!IsLocked)
            {
                Vector3 position = raycastCheck.position;
                Collider[] touchedEnemies = Physics.OverlapSphere(position, datas.MaxLockDistance, datas.EnemyLayer);
                if (touchedEnemies.Length > 0)
                {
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
                        if (Physics.SphereCast(position, datas.EnvironmentCheckRadius, selfToEnemy, out _, distance, datas.EnvironmentLayer))
                        {
                            Debug.Log("Obstacle touched");
                            continue;
                        }

                        angle = 180 - Vector3.Angle(forward, selfToEnemy);
                        distanceRatio = distance / datas.MaxLockDistance;
                        angle *= datas.AngleDifImportanceOverMaxDistance.Evaluate(distanceRatio);
                        distance *= datas.DistanceImportanceOverMaxDistance.Evaluate(distanceRatio);
                        if (distance + angle > currentResult)
                        {
                            currentResult = distance + angle;
                            lockedEnemy = enemy.transform;
                        }
                    }

                    if (lockedEnemy != null)
                    {
                        cameraAnimator.Play(LOCKED_CAMERA_STATE);
                    }
                }
            }
            else
            {
                cameraAnimator.Play(DEFAULT_CAMERA_STATE);
                lockedEnemy = null;
            }
        }

        private void OnDestroy()
        {
            datas.LockInput.performed -= OnLock;
        }
    }
}
