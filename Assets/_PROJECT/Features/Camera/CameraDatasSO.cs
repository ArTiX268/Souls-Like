using UnityEngine;
using UnityEngine.InputSystem;

namespace ArTiX.SoulsLike
{
    [CreateAssetMenu(fileName = "CameraDatasSO", menuName = "Scriptable Objects/CameraDatasSO")]
    public class CameraDatasSO : ScriptableObject
    {
        [SerializeField] private InputActionReference lookInput;

        public InputAction LookInput
        {
            get
            {
                lookInput.action.Enable();
                return lookInput.action;
            }
        }

        [SerializeField] private LayerMask environmentLayer;

        public LayerMask EnvironmentLayer => environmentLayer;

        [Header("Default params")]
        [SerializeField, Min(0)] private float delayBeforeReturningToDefault;
        [SerializeField, Min(0)] private float speedToDefaultPitch;
        [SerializeField, Min(0)] private float speedToDefaultYaw;
        [SerializeField] private float defaultPitch;
        [SerializeField] private float defaultYaw = 0;
        [SerializeField] private float minPitch;
        [SerializeField] private float maxPitch;
        [SerializeField, Min(0)] private float catchupSpeedWhenMovingSideways = 2;

        public float DelayBeforeReturningToDefault => delayBeforeReturningToDefault;
        public float SpeedToDefaultPitch => speedToDefaultPitch;
        public float SpeedToDefaultYaw => speedToDefaultYaw;
        public float DefaultPitch => defaultPitch;
        public float DefaultYaw => defaultYaw;
        public float MinPitch => minPitch;
        public float MaxPitch => maxPitch;
        public float CatchupSpeedWhenMovingSideways => catchupSpeedWhenMovingSideways;

        [Header("Player settings")]
        [SerializeField, Min(0)] private float xControllerSensitivity;
        [SerializeField, Min(0)] private float yControllerSensitivity;
        [SerializeField, Min(0)] private float xMouseSensitivity;
        [SerializeField, Min(0)] private float yMouseSensitivity;
        [SerializeField] private bool inverseY;
        public float InverseY => inverseY ? 1 : -1;

        public float XSensitivity
        {
            get
            {
                return LookInput.activeControl.device is Gamepad ? xControllerSensitivity : xMouseSensitivity;
            }
        }
        public float YSensitivity
        {
            get
            {
                return LookInput.activeControl.device is Gamepad ? yControllerSensitivity : yMouseSensitivity;
            }
        }

        [Header("Lock")]
        [SerializeField] private InputActionReference lockInput;
        [SerializeField, Min(0)] private float environmentCheckRadius;
        [SerializeField, Min(0)] private float maxLockDistance;
        [SerializeField, Min(0)] private float lockSpeed;
        [SerializeField] private LayerMask enemyLayer;
        [SerializeField] private AnimationCurve angleDifImportanceOverMaxDistance;
        [SerializeField] private AnimationCurve distanceImportanceOverMaxDistance;
        [SerializeField, Range(0, 1), Tooltip("Determines where the object the camera looks at when locked is " +
            "between the player and the enemy. 0 is the player and 1 is the enemy.")]
        private float lookAtObjectInterpolationBetweenEnemyAndPlayer;

        public float EnvironmentCheckRadius => environmentCheckRadius;
        public float MaxLockDistance => maxLockDistance;
        public float LockSpeed => lockSpeed;
        public LayerMask EnemyLayer => enemyLayer;
        public AnimationCurve AngleDifImportanceOverMaxDistance => angleDifImportanceOverMaxDistance;
        public AnimationCurve DistanceImportanceOverMaxDistance => distanceImportanceOverMaxDistance;
        public float LookAtObjectInterpolationBetweenEnemyAndPlayer => lookAtObjectInterpolationBetweenEnemyAndPlayer;

        public InputAction LockInput
        {
            get
            {
                lockInput.action.Enable();
                return lockInput.action;
            }
        }
    }
}
