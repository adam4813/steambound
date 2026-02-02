using UnityEngine;
using Steambound.Interaction;

namespace Steambound.Stations
{
    public class WaterValveStation : Station
    {
        protected override void PerformAction()
        {
            Debug.Log("[WaterValveStation] Pumped water!");
            // TODO: Increase water level in boiler
        }
    }
}
