using UnityEngine;

namespace ArTiX.SoulsLike.Player
{
    public class PlayerVisual : MonoBehaviour
    {
        [SerializeField] private LockSystem lockSystem;
        [SerializeField] private Transform mesh;
        [SerializeField] private Animator animator;
        [SerializeField] private PlayerDataSO datas;

        private const string X_VELOCITY = "XVelocity";
        private const string Y_VELOCITY = "YVelocity";
        private const string JUMP = "Jump";
        private const string ROLL = "Roll";

        public void SetVelocity(Vector3 velocity)
        {
            if (lockSystem.IsLocked)
            {
                mesh.LookAt(lockSystem.LockedEnemy, Vector3.up);
            }
            else
            {
                Vector3 currentHorizontalVel = velocity;
                currentHorizontalVel.y = 0;

                mesh.localPosition = Vector3.zero;

                if (currentHorizontalVel != Vector3.zero)
                {
                    mesh.rotation = Quaternion.Slerp(
                        a: mesh.rotation,
                        b: Quaternion.LookRotation(currentHorizontalVel, Vector3.up),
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
