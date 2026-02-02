using System;
using UnityEngine;
using Steambound.Interaction;
using Steambound.Level;
using Steambound.Systems;

namespace Steambound.Stations
{
    public enum ThrottleSetting
    {
        Off,
        Cruise,
        Full
    }

    public class ThrottleStation : Station
    {
        [Header("Throttle Settings")]
        [SerializeField] private float cruiseConsumptionRate = 3f;
        [SerializeField] private float fullConsumptionRate = 8f;

        public ThrottleSetting CurrentSetting { get; private set; } = ThrottleSetting.Off;

        public event Action<ThrottleSetting> OnThrottleChanged;

        public override bool CanInteract()
        {
            // Before level starts: can only interact to start
            // After level starts: can cycle throttle settings
            if (LevelManager.Instance == null)
                return false;

            return LevelManager.Instance.CurrentState == LevelState.WaitingToStart ||
                   LevelManager.Instance.CurrentState == LevelState.Running;
        }

        protected override void PerformAction()
        {
            if (LevelManager.Instance.CurrentState == LevelState.WaitingToStart)
            {
                Debug.Log("[ThrottleStation] Starting level!");
                LevelManager.Instance.StartCountdown();
                return;
            }

            // Cycle through throttle settings
            CurrentSetting = CurrentSetting switch
            {
                ThrottleSetting.Off => ThrottleSetting.Cruise,
                ThrottleSetting.Cruise => ThrottleSetting.Full,
                ThrottleSetting.Full => ThrottleSetting.Off,
                _ => ThrottleSetting.Off
            };

            ApplyThrottleSetting();
            OnThrottleChanged?.Invoke(CurrentSetting);
            Debug.Log($"[ThrottleStation] Throttle set to: {CurrentSetting}");
        }

        private void ApplyThrottleSetting()
        {
            float consumptionRate = CurrentSetting switch
            {
                ThrottleSetting.Off => 0f,
                ThrottleSetting.Cruise => cruiseConsumptionRate,
                ThrottleSetting.Full => fullConsumptionRate,
                _ => 0f
            };

            BoilerSystem.Instance?.SetConsumptionRate(consumptionRate);
        }
    }
}
