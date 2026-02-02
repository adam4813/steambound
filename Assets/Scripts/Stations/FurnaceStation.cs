using UnityEngine;
using Steambound.Interaction;
using Steambound.Systems;

namespace Steambound.Stations
{
    public class FurnaceStation : Station
    {
        [Header("Furnace Settings")]
        [SerializeField] private float temperaturePerCoal = 25f;

        public override bool CanInteract()
        {
            // Can only add coal if player is carrying some
            var inventory = FindFirstObjectByType<Player.PlayerInventory>();
            return inventory != null && inventory.HasCoal;
        }

        protected override void PerformAction()
        {
            var inventory = FindFirstObjectByType<Player.PlayerInventory>();
            if (inventory != null && inventory.HasCoal)
            {
                inventory.ConsumeCoal();
                BoilerSystem.Instance?.AddTemperature(temperaturePerCoal);
                Debug.Log($"[FurnaceStation] Added coal! Temperature +{temperaturePerCoal}%");
            }
        }
    }
}
