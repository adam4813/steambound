using UnityEngine;
using Steambound.Interaction;

namespace Steambound.Stations
{
    public class BurnerStation : Station
    {
        protected override void PerformAction()
        {
            Debug.Log("[BurnerStation] Added coal to burner!");
            // TODO: Increase boiler pressure when coal is added
        }
    }
}
