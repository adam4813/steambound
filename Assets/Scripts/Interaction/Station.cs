using UnityEngine;
using Steambound.Level;

namespace Steambound.Interaction
{
    public abstract class Station : MonoBehaviour, IInteractable
    {
        [Header("Station Settings")]
        [SerializeField] private string displayName = "Station";
        [SerializeField] private float interactionDuration = 1f;

        public string DisplayName => displayName;
        public virtual float InteractionDuration => interactionDuration;

        protected bool IsBeingUsed { get; private set; }

        public virtual bool CanInteract()
        {
            // By default, stations only work when level is running
            return LevelManager.Instance != null && 
                   LevelManager.Instance.CurrentState == LevelState.Running;
        }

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
