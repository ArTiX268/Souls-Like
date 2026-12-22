using System.Collections;
using System.Collections.Generic;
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

        public Transform LockedEnemy { get; private set; }
        public bool IsLocked => LockedEnemy != null;

        private Coroutine lockCoroutine;
        private bool canChangeLock = true;

        private void Awake()
        {
            datas.LockInput.performed += OnLock;
        }

        private void Update()
        {

        }

        private void LateUpdate()
        {
            if (!IsLocked) return;

            Quaternion targetRotation =
                Quaternion.LookRotation(LockedEnemy.position - cameraAnchor.position, Vector3.up);
            cameraAnchor.rotation = Quaternion.Slerp(cameraAnchor.rotation, targetRotation, Time.deltaTime * datas.LockSpeed);

            lockObjectLookAt.position = Vector3.Lerp(
                a: raycastCheck.position,
                b: LockedEnemy.position,
                t: datas.LookAtObjectInterpolationBetweenEnemyAndPlayer
            );
        }

        private void OnLock(InputAction.CallbackContext ctxt)
        {
            if (!IsLocked)
            {
                GetNearbyEnemies(out List<Collider> touchedEnemies);
                if (touchedEnemies.Count > 0)
                {
                    Vector3 camForward = Camera.main.transform.forward;
                    Vector3 selfToEnemy;
                    Vector3 position = raycastCheck.position;

                    float closestDot = float.MinValue;
                    float dot;
                    foreach (Collider enemy in touchedEnemies)
                    {
                        selfToEnemy = enemy.transform.position - position;
                        dot = Vector3.Dot(camForward, selfToEnemy.normalized);
                        if (dot > closestDot)
                        {
                            closestDot = dot;
                            LockedEnemy = enemy.transform;
                        }
                    }

                    if (LockedEnemy != null)
                    {
                        datas.SwitchLockedTargetInput.performed += SwitchTarget;
                        cameraAnimator.Play(LOCKED_CAMERA_STATE);
                    }
                }
            }
            else
            {
                datas.SwitchLockedTargetInput.performed -= SwitchTarget;
                cameraAnimator.Play(DEFAULT_CAMERA_STATE);
                LockedEnemy = null;
            }
        }

        private void SwitchTarget(InputAction.CallbackContext ctxt)
        {
            if (!canChangeLock) return;

            GetNearbyEnemies(out List<Collider> touchedEnemies);

            int direction = (int)Mathf.Sign(ctxt.ReadValue<float>());
            Debug.Log("raw value : " + Mathf.Sign(ctxt.ReadValue<float>()));
            Debug.Log("direction : " + direction);
            Vector3 selfToEnemy = LockedEnemy.position - transform.position;
            float angle;
            float smallestAngle = float.MaxValue;
            Transform newLockedEnemy = LockedEnemy;
            foreach (Collider enemy in touchedEnemies)
            {
                if (enemy.transform == LockedEnemy) continue;

                angle = Vector3.SignedAngle(selfToEnemy, enemy.transform.position - transform.position, Vector3.up);
                if ((int)Mathf.Sign(angle) == direction)
                {
                    if (Mathf.Abs(angle) < smallestAngle)
                    {
                        newLockedEnemy = enemy.transform;
                        smallestAngle = Mathf.Abs(angle);
                    }
                }
            }

            LockedEnemy = newLockedEnemy;
            canChangeLock = false;
            lockCoroutine = StartCoroutine(LockCoroutine());
        }

        private IEnumerator LockCoroutine()
        {
            while (datas.SwitchLockedTargetInput.ReadValue<float>() != 0)
            {
                yield return null;
            }

            lockCoroutine = null;
            canChangeLock = true;
        }

        private void GetNearbyEnemies(out List<Collider> enemyList)
        {
            Vector3 position = raycastCheck.position;
            Collider[] enemyArray = Physics.OverlapSphere(position, datas.MaxLockDistance, datas.EnemyLayer);

            Vector3 selfToEnemy;
            enemyList = new List<Collider>();
            foreach (Collider enemy in enemyArray)
            {
                selfToEnemy = enemy.transform.position - position;
                if (!Physics.SphereCast(position, datas.EnvironmentCheckRadius, selfToEnemy,
                    out RaycastHit hit, selfToEnemy.magnitude, datas.EnvironmentLayer))
                {
                    enemyList.Add(enemy);
                }
            }
        }

        private void OnDestroy()
        {
            datas.SwitchLockedTargetInput.performed -= SwitchTarget;
            datas.LockInput.performed -= OnLock;
        }
    }
}
