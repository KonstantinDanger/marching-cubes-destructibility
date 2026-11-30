using Entity.Components;
using Entity.Components.Config;
using Entity.Components.StateMachine;
using UnityEngine;

namespace Entity
{
    public class Player : MonoBehaviour
    {
        [Header("Components")]
        [SerializeField] private PlayerCamera _playerCamera;
        [SerializeField] private Transform _directionPivot;
        [SerializeField] private CameraConfig _config;
        [SerializeField] private CharacterControllerPlayerMovement _movement;

        [field: SerializeField] public MovementConfig MovementConfig { get; private set; }
        [field: SerializeField] public JumpConfig JumpConfig { get; private set; }
        [field: SerializeField] public GravityConfig GravityConfig { get; private set; }

        private IStateMachine _stateMachine;
        private Vector3 _movementInputDirection;
        private PlayerInput _input;

        public Vector3 ProjectedForward { get; private set; }
        public Vector3 CachedMovementDirection => _movementInputDirection;
        public PlayerInput Input => _input;

        public PlayerCamera Camera => _playerCamera;

        [field: SerializeField] public CrouchConfig CrouchConfig { get; private set; }

        private void Awake()
        {
            _input = new PlayerInput();
            _input.Initialize();
        }

        private void OnEnable()
        {
            _input?.Enable();
        }

        private void OnDisable()
        {
            _input?.Disable();
        }

        private void Start()
        {
            _playerCamera.Initialize(_config);

            _stateMachine = new PlayerStateMachine(this);
        }

        private void Update()
        {
            _stateMachine.CurrentState.Update(Time.deltaTime);
            _input.UpdateLogic();

            Rotate();
            CacheMovementDirection();
            _movement.ApplyGravity(GravityConfig.Gravity, GravityConfig.MaxFallSpeed);
        }

        private void CacheMovementDirection()
        {
            Vector2 moveInput = _input.MovementVector;

            Vector3 projectedRight = Vector3.ProjectOnPlane(_directionPivot.right, transform.up).normalized;

            ProjectedForward = Vector3.Cross(projectedRight, transform.up).normalized;

            _movementInputDirection = ProjectedForward * moveInput.y + projectedRight * moveInput.x;
            _movementInputDirection.Normalize();
        }

        private void Rotate()
            => _playerCamera.Rotate(_input.Rotation, _config.RotationSpeed);
    }
}
