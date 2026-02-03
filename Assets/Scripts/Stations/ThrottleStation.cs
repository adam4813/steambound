using System;
using UnityEngine;
using Steambound.Interaction;
using Steambound.Level;

namespace Steambound.Stations
{
    public class ThrottleStation : Station
    {
        public bool IsActive { get; private set; }

        public event Action<bool> OnThrottleActiveChanged;

        // Instant when starting level, continuous hold when running
        public override float InteractionDuration
        {
            get
            {
                if (LevelManager.Instance?.CurrentState == LevelState.WaitingToStart)
                    return 0f;
                return float.MaxValue; // Hold indefinitely
            }
        }

        public override bool CanInteract()
        {
            if (LevelManager.Instance == null)
                return false;

            return LevelManager.Instance.CurrentState == LevelState.WaitingToStart ||
                   LevelManager.Instance.CurrentState == LevelState.Running;
        }

        public override void OnInteractionStart()
        {
            base.OnInteractionStart();

            // If waiting to start, this will be an instant action to begin countdown
            if (LevelManager.Instance.CurrentState == LevelState.WaitingToStart)
                return;

            // During running, throttle becomes active while held
            IsActive = true;
            OnThrottleActiveChanged?.Invoke(IsActive);
        }

        public override void OnInteractionCancel()
        {
            base.OnInteractionCancel();
            SetInactive();
        }

        public override void OnInteractionComplete()
        {
            base.OnInteractionComplete();
            SetInactive();
        }

        private void SetInactive()
        {
            if (!IsActive)
                return;

            IsActive = false;
            OnThrottleActiveChanged?.Invoke(IsActive);
        }

        protected override void PerformAction()
        {
            if (LevelManager.Instance.CurrentState == LevelState.WaitingToStart)
            {
                Debug.Log("[ThrottleStation] Starting level!");
                LevelManager.Instance.StartCountdown();
            }
            // During running, action is continuous (handled by IsActive state)
        }
    }
}
