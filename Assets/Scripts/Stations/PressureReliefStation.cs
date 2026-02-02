using UnityEngine;
using Steambound.Interaction;
using Steambound.Systems;

namespace Steambound.Stations
{
    public class PressureReliefStation : Station
    {
        [Header("Relief Settings")]
        [SerializeField] private float pressureVentAmount = 20f;

        protected override void PerformAction()
        {
            BoilerSystem.Instance?.VentPressure(pressureVentAmount);
            Debug.Log($"[PressureReliefStation] Vented {pressureVentAmount}% pressure!");
        }
    }
}
