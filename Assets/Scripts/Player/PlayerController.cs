using UnityEngine;
using UnityEngine.InputSystem;

namespace Steambound.Player
{
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private float moveSpeed = 5f;
        [SerializeField] private float rotationSpeed = 720f;
        [SerializeField] private float gravity = -20f;

        [Header("Input")]
        [SerializeField] private InputActionReference moveAction;

        private CharacterController _controller;
        private Vector2 _moveInput;
        private Vector3 _velocity;

        // Cached camera forward/right for isometric movement
        private Vector3 _cameraForward;
        private Vector3 _cameraRight;

        private void Awake()
        {
            _controller = GetComponent<CharacterController>();
        }

        private void OnEnable()
        {
            if (moveAction != null)
                moveAction.action.Enable();
        }

        private void OnDisable()
        {
            if (moveAction != null)
                moveAction.action.Disable();
        }

        private void Start()
        {
            CacheIsometricDirections();
        }

        private void Update()
        {
            if (moveAction != null)
                _moveInput = moveAction.action.ReadValue<Vector2>();
            
            HandleMovement();
            ApplyGravity();
        }

        private void HandleMovement()
        {
            if (_moveInput.sqrMagnitude < 0.01f)
                return;

            // Convert input to world-space direction relative to isometric camera
            Vector3 moveDirection = (_cameraForward * _moveInput.y + _cameraRight * _moveInput.x).normalized;

            // Move the character
            _controller.Move(moveDirection * (moveSpeed * Time.deltaTime));

            // Rotate to face movement direction
            if (moveDirection != Vector3.zero)
            {
                Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
                transform.rotation = Quaternion.RotateTowards(
                    transform.rotation,
                    targetRotation,
                    rotationSpeed * Time.deltaTime
                );
            }
        }

        private void ApplyGravity()
        {
            if (_controller.isGrounded && _velocity.y < 0)
            {
                _velocity.y = -2f; // Small downward force to keep grounded
            }

            _velocity.y += gravity * Time.deltaTime;
            _controller.Move(_velocity * Time.deltaTime);
        }

        private void CacheIsometricDirections()
        {
            // For isometric view, we use fixed world directions
            // Assuming camera looks at 45 degrees (standard isometric)
            // Forward is along the Z axis projected flat, Right is along X
            Camera mainCam = Camera.main;
            if (mainCam != null)
            {
                _cameraForward = mainCam.transform.forward;
                _cameraForward.y = 0;
                _cameraForward.Normalize();

                _cameraRight = mainCam.transform.right;
                _cameraRight.y = 0;
                _cameraRight.Normalize();
            }
            else
            {
                // Fallback to world directions
                _cameraForward = Vector3.forward;
                _cameraRight = Vector3.right;
            }
        }

        public void RefreshCameraDirections()
        {
            CacheIsometricDirections();
        }
    }
}
