using UnityEngine;
using Steambound.Interaction;
using Steambound.Level;

namespace Steambound.Stations
{
    public class ThrottleStation : Station
    {
        public override bool CanInteract()
        {
            // Can only interact when waiting to start
            return LevelManager.Instance != null && 
                   LevelManager.Instance.CurrentState == LevelState.WaitingToStart;
        }

        protected override void PerformAction()
        {
            Debug.Log("[ThrottleStation] Starting level!");
            LevelManager.Instance?.StartCountdown();
        }
    }
}
