using UnityEngine;
using Steambound.Interaction;

namespace Steambound.Stations
{
    public class CoalHopperStation : Station
    {
        protected override void PerformAction()
        {
            Debug.Log("[CoalHopperStation] Grabbed coal!");
            // TODO: Give player coal to carry to burner
        }
    }
}
