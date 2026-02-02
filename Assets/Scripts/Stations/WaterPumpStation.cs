using UnityEngine;
using Steambound.Interaction;
using Steambound.Systems;

namespace Steambound.Stations
{
    public class WaterPumpStation : Station
    {
        public override bool CanInteract()
        {
            if (!base.CanInteract())
                return false;
                
            return BoilerSystem.Instance != null && BoilerSystem.Instance.CanPumpWater;
        }

        protected override void PerformAction()
        {
            BoilerSystem.Instance?.PumpWater();
        }
    }
}
