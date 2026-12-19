using ArTiX.Utils;
using UnityEngine;

namespace ArTiX.SoulsLike.Player
{
    public class PlayerVisual : MonoBehaviour
    {
        [SerializeField] private Transform mesh;
        [SerializeField] private PlayerMovement movement;
        [SerializeField] private PlayerDataSO datas;

        private Vector3 horizontalVelocity;

        private void LateUpdate()
        {
            if (movement.Velocity.magnitude > Math.FLOAT_THRESHOLD)
            {
                horizontalVelocity = movement.Velocity;
                horizontalVelocity.y = 0;
            }

            mesh.localPosition = Vector3.zero;

            mesh.rotation =
                Quaternion.Slerp(
                    a: mesh.rotation,
                    b: Quaternion.LookRotation(horizontalVelocity, Vector3.up),
                    Time.deltaTime * datas.RotationSpeed
                );
        }
    }
}
