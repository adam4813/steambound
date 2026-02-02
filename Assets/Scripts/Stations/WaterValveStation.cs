using UnityEngine;
using Steambound.Interaction;
using Steambound.Systems;

namespace Steambound.Stations
{
    public class WaterValveStation : Station
    {
        private bool _isOpen;

        public bool IsOpen => _isOpen;

        protected override void PerformAction()
        {
            _isOpen = !_isOpen;
            BoilerSystem.Instance?.SetWaterValve(_isOpen);
            Debug.Log($"[WaterValveStation] Valve is now {(_isOpen ? "OPEN" : "CLOSED")}");
        }
    }
}
