using UnityEngine;
using Steambound.Interaction;
using Steambound.Systems;
using Steambound.Player;

namespace Steambound.Stations
{
    public class CoalHopperStation : Station
    {
        public override bool CanInteract()
        {
            if (!base.CanInteract())
                return false;
                
            // Can only grab coal if hopper has some and player isn't already carrying
            var inventory = FindFirstObjectByType<PlayerInventory>();
            bool playerCanCarry = inventory != null && !inventory.HasCoal;
            bool hopperHasCoal = BoilerSystem.Instance != null && BoilerSystem.Instance.HopperCoal > 0;
            return playerCanCarry && hopperHasCoal;
        }

        protected override void PerformAction()
        {
            var inventory = FindFirstObjectByType<PlayerInventory>();
            if (inventory != null && BoilerSystem.Instance != null)
            {
                if (BoilerSystem.Instance.TryTakeCoal())
                {
                    inventory.PickupCoal();
                    Debug.Log($"[CoalHopperStation] Grabbed coal! Remaining: {BoilerSystem.Instance.HopperCoal}");
                }
            }
        }
    }
}
