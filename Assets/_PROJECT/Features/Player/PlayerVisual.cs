using UnityEngine;

namespace ArTiX.SoulsLike.Player
{
    public class PlayerVisual : MonoBehaviour
    {
        [SerializeField] private PlayerMovement movement;

        [SerializeField] private float rotationSpeed = 1;

        private const float MIN_MOVE_INPUT_LENGTH = 0.001f;

        private void Update()
        {

        }
    }
}
