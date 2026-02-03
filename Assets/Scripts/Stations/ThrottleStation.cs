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
        public ThrottleSetting CurrentSetting { get; private set; } = ThrottleSetting.Off;

        public event Action<ThrottleSetting> OnThrottleChanged;

        private void OnEnable()
        {
            if (LevelManager.Instance != null)
                LevelManager.Instance.OnLevelStarted += OnLevelStarted;
        }

        private void OnDisable()
        {
            if (LevelManager.Instance != null)
                LevelManager.Instance.OnLevelStarted -= OnLevelStarted;
        }

        private void OnLevelStarted()
        {
            CurrentSetting = ThrottleSetting.Cruise;
            OnThrottleChanged?.Invoke(CurrentSetting);
            TrainMovement.Instance?.ApplyConsumptionRate(CurrentSetting);
            Debug.Log("[ThrottleStation] Level started - throttle set to Cruise");
        }

        public override bool CanInteract()
        {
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

            CurrentSetting = CurrentSetting switch
            {
                ThrottleSetting.Off => ThrottleSetting.Cruise,
                ThrottleSetting.Cruise => ThrottleSetting.Full,
                ThrottleSetting.Full => ThrottleSetting.Off,
                _ => ThrottleSetting.Off
            };

            OnThrottleChanged?.Invoke(CurrentSetting);
            Debug.Log($"[ThrottleStation] Throttle set to: {CurrentSetting}");
        }
    }
}
