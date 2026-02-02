using System;
using UnityEngine;

namespace Steambound.Player
{
    public class PlayerInventory : MonoBehaviour
    {
        public bool HasCoal { get; private set; }

        public event Action<bool> OnCoalChanged;

        public void PickupCoal()
        {
            if (HasCoal)
                return;

            HasCoal = true;
            OnCoalChanged?.Invoke(HasCoal);
            Debug.Log("[PlayerInventory] Picked up coal");
        }

        public void ConsumeCoal()
        {
            if (!HasCoal)
                return;

            HasCoal = false;
            OnCoalChanged?.Invoke(HasCoal);
            Debug.Log("[PlayerInventory] Used coal");
        }
    }
}
