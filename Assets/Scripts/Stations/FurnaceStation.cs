using UnityEngine;
using Steambound.Interaction;
using Steambound.Systems;

namespace Steambound.Stations
{
    public class FurnaceStation : Station
    {
        public override bool CanInteract()
        {
            if (!base.CanInteract())
                return false;
                
            var inventory = FindFirstObjectByType<Player.PlayerInventory>();
            return inventory != null && inventory.HasCoal;
        }

        protected override void PerformAction()
        {
            var inventory = FindFirstObjectByType<Player.PlayerInventory>();
            if (inventory != null && inventory.HasCoal)
            {
                inventory.ConsumeCoal();
                BoilerSystem.Instance?.AddCoalToFurnace();
            }
        }
    }
}
