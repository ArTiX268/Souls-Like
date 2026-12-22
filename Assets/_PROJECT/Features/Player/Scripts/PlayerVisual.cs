using ArTiX.Utils;
using UnityEngine;

namespace ArTiX.SoulsLike.Player
{
    public class PlayerVisual : MonoBehaviour
    {
        [SerializeField] private LockSystem lockSystem;
        [SerializeField] private Transform mesh;
        [SerializeField] private Animator animator;
        [SerializeField] private PlayerMovement movement;
        [SerializeField] private PlayerDataSO datas;

        private Vector3 horizontalVelocity;

        private const string X_VELOCITY = "XVelocity";
        private const string Y_VELOCITY = "YVelocity";

        private void LateUpdate()
        {
            if (lockSystem.IsLocked)
            {
                mesh.LookAt(lockSystem.LockedEnemy, Vector3.up);
            }
            else
            {
                Vector3 currentHorizontalVel = movement.Velocity;
                currentHorizontalVel.y = 0;
                if (movement.Velocity.magnitude > Math.FLOAT_THRESHOLD)
                {
                    horizontalVelocity = currentHorizontalVel;
                }

                mesh.localPosition = Vector3.zero;

                if (horizontalVelocity != Vector3.zero)
                {
                    mesh.rotation = Quaternion.Slerp(
                        a: mesh.rotation,
                        b: Quaternion.LookRotation(horizontalVelocity, Vector3.up),
                        t: Time.deltaTime * datas.RotationSpeed
                    );
                }

                Vector3 horizontalVelocityToCamera =
                    Camera.main.transform.InverseTransformDirection(currentHorizontalVel);
                horizontalVelocityToCamera /= datas.MaxWalkSpeed;

                animator.SetFloat(X_VELOCITY, horizontalVelocityToCamera.x);
                animator.SetFloat(Y_VELOCITY, horizontalVelocityToCamera.z);
            }
        }
    }
}
