using System;
using UnityEngine;
using UnityEngine.InputSystem;
using Steambound.Interaction;

namespace Steambound.Player
{
    public class PlayerInteractor : MonoBehaviour
    {
        [Header("Detection")]
        [SerializeField] private float interactionRadius = 1.5f;
        [SerializeField] private LayerMask interactableLayer = -1;

        [Header("Input")]
        [SerializeField] private InputActionReference interactAction;

        public event Action<IInteractable> OnInteractableChanged;
        public event Action<float> OnInteractionProgress;
        public event Action OnInteractionStarted;
        public event Action OnInteractionCompleted;
        public event Action OnInteractionCancelled;

        public IInteractable CurrentInteractable { get; private set; }
        public bool IsInteracting { get; private set; }
        public float CurrentProgress { get; private set; }

        private readonly Collider[] _nearbyColliders = new Collider[10];
        private bool _interactPressed;
        private bool _interactWasPressed;
        private float _interactionTimer;
        private bool _requireFreshPress;

        private void OnEnable()
        {
            if (interactAction != null)
                interactAction.action.Enable();
        }

        private void OnDisable()
        {
            if (interactAction != null)
                interactAction.action.Disable();
        }

        private void Update()
        {
            ReadInteractInput();
            DetectNearbyInteractables();
            HandleInteraction();
        }

        private void ReadInteractInput()
        {
            _interactWasPressed = _interactPressed;
            _interactPressed = interactAction != null && interactAction.action.IsPressed();

            // Reset fresh press requirement when button is released
            if (!_interactPressed)
                _requireFreshPress = false;

            if (_interactWasPressed && !_interactPressed && IsInteracting)
            {
                CancelInteraction();
            }
        }

        private void DetectNearbyInteractables()
        {
            int count = Physics.OverlapSphereNonAlloc(
                transform.position,
                interactionRadius,
                _nearbyColliders,
                interactableLayer
            );

            IInteractable closest = null;
            float closestDistance = float.MaxValue;

            for (int i = 0; i < count; i++)
            {
                if (_nearbyColliders[i].TryGetComponent<IInteractable>(out var interactable))
                {
                    if (!interactable.CanInteract())
                        continue;

                    float distance = Vector3.Distance(transform.position, _nearbyColliders[i].transform.position);
                    if (distance < closestDistance)
                    {
                        closestDistance = distance;
                        closest = interactable;
                    }
                }
            }

            if (closest != CurrentInteractable)
            {
                CurrentInteractable = closest;
                OnInteractableChanged?.Invoke(CurrentInteractable);
            }
        }

        private void HandleInteraction()
        {
            if (!_interactPressed || CurrentInteractable == null)
                return;

            // Require fresh button press to start a new interaction (debounce)
            if (_requireFreshPress)
                return;

            if (!IsInteracting)
            {
                StartInteraction();
            }

            if (IsInteracting)
            {
                UpdateInteraction();
            }
        }

        private void StartInteraction()
        {
            if (CurrentInteractable == null || !CurrentInteractable.CanInteract())
                return;

            IsInteracting = true;
            _interactionTimer = 0f;
            CurrentProgress = 0f;
            CurrentInteractable.OnInteractionStart();
            OnInteractionStarted?.Invoke();

            // Instant interaction
            if (CurrentInteractable.InteractionDuration <= 0f)
            {
                CompleteInteraction();
            }
        }

        private void UpdateInteraction()
        {
            if (CurrentInteractable == null)
            {
                CancelInteraction();
                return;
            }

            _interactionTimer += Time.deltaTime;
            CurrentProgress = Mathf.Clamp01(_interactionTimer / CurrentInteractable.InteractionDuration);

            CurrentInteractable.OnInteractionProgress(CurrentProgress);
            OnInteractionProgress?.Invoke(CurrentProgress);

            if (CurrentProgress >= 1f)
            {
                CompleteInteraction();
            }
        }

        private void CompleteInteraction()
        {
            if (CurrentInteractable != null)
            {
                CurrentInteractable.OnInteractionComplete();
            }

            IsInteracting = false;
            CurrentProgress = 0f;
            _interactionTimer = 0f;
            
            // Require button release before next interaction (debounce instant actions)
            _requireFreshPress = true;
            
            // Clear current interactable to force re-detection next frame
            CurrentInteractable = null;
            OnInteractableChanged?.Invoke(null);
            
            OnInteractionCompleted?.Invoke();
        }

        private void CancelInteraction()
        {
            if (CurrentInteractable != null && IsInteracting)
            {
                CurrentInteractable.OnInteractionCancel();
            }

            IsInteracting = false;
            CurrentProgress = 0f;
            _interactionTimer = 0f;
            OnInteractionCancelled?.Invoke();
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, interactionRadius);
        }
    }
}
