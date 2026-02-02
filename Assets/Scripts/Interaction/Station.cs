using UnityEngine;

namespace Steambound.Interaction
{
    public abstract class Station : MonoBehaviour, IInteractable
    {
        [Header("Station Settings")]
        [SerializeField] private string displayName = "Station";
        [SerializeField] private float interactionDuration = 1f;

        public string DisplayName => displayName;
        public float InteractionDuration => interactionDuration;

        protected bool IsBeingUsed { get; private set; }

        public virtual bool CanInteract() => true;

        public virtual void OnInteractionStart()
        {
            IsBeingUsed = true;
        }

        public virtual void OnInteractionProgress(float progress)
        {
            // Override in subclasses for visual feedback
        }

        public virtual void OnInteractionComplete()
        {
            IsBeingUsed = false;
            PerformAction();
        }

        public virtual void OnInteractionCancel()
        {
            IsBeingUsed = false;
        }

        protected abstract void PerformAction();
    }
}
