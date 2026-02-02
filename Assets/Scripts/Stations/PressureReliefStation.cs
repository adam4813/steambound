using UnityEngine;
using Steambound.Interaction;
using Steambound.Systems;

namespace Steambound.Stations
{
    public class PressureReliefStation : Station
    {
        public override void OnInteractionStart()
        {
            base.OnInteractionStart();
            BoilerSystem.Instance?.SetVenting(true);
        }

        public override void OnInteractionComplete()
        {
            base.OnInteractionComplete();
            BoilerSystem.Instance?.SetVenting(false);
        }

        public override void OnInteractionCancel()
        {
            base.OnInteractionCancel();
            BoilerSystem.Instance?.SetVenting(false);
        }

        protected override void PerformAction()
        {
            // Venting happens continuously while holding, not on complete
        }
    }
}
