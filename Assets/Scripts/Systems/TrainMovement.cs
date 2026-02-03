using System;
using UnityEngine;
using Steambound.Level;
using Steambound.Stations;

namespace Steambound.Systems
{
    public class TrainMovement : MonoBehaviour
    {
        public static TrainMovement Instance { get; private set; }

        [Header("Speed Settings")]
        [SerializeField] private float cruiseSpeed = 5f;
        [SerializeField] private float fullSpeedMultiplier = 1.25f;
        [SerializeField] private float minPressureToMove = 10f;

        [Header("Consumption Settings")]
        [SerializeField] private float cruiseConsumptionRate = 3f;
        [SerializeField] private float fullConsumptionMultiplier = 1.25f;

        [Header("References")]
        [SerializeField] private ThrottleStation throttleStation;

        public float CurrentSpeed { get; private set; }
        public event Action<float> OnSpeedChanged;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        private void OnEnable()
        {
            if (throttleStation != null)
                throttleStation.OnThrottleChanged += OnThrottleChanged;
        }

        private void OnDisable()
        {
            if (throttleStation != null)
                throttleStation.OnThrottleChanged -= OnThrottleChanged;
        }

        private void OnThrottleChanged(ThrottleSetting setting)
        {
            ApplyConsumptionRate(setting);
        }

        public void ApplyConsumptionRate(ThrottleSetting setting)
        {
            float consumptionRate = setting switch
            {
                ThrottleSetting.Off => 0f,
                ThrottleSetting.Cruise => cruiseConsumptionRate,
                ThrottleSetting.Full => cruiseConsumptionRate * fullConsumptionMultiplier,
                _ => 0f
            };

            BoilerSystem.Instance?.SetConsumptionRate(consumptionRate);
        }

        private void Update()
        {
            if (LevelManager.Instance == null || LevelManager.Instance.CurrentState != LevelState.Running)
            {
                if (CurrentSpeed != 0f)
                {
                    CurrentSpeed = 0f;
                    OnSpeedChanged?.Invoke(CurrentSpeed);
                }
                return;
            }

            UpdateSpeed();
            UpdateDistance();
        }

        private void UpdateSpeed()
        {
            if (BoilerSystem.Instance == null || throttleStation == null)
            {
                SetSpeed(0f);
                return;
            }

            float pressure = BoilerSystem.Instance.Pressure;

            // Need minimum pressure to move
            if (pressure < minPressureToMove)
            {
                SetSpeed(0f);
                return;
            }

            // Speed based on throttle setting
            float targetSpeed = throttleStation.CurrentSetting switch
            {
                ThrottleSetting.Off => 0f,
                ThrottleSetting.Cruise => cruiseSpeed,
                ThrottleSetting.Full => cruiseSpeed * fullSpeedMultiplier,
                _ => 0f
            };

            // Scale speed by pressure (full speed at 50%+ pressure, reduced below)
            float pressureMultiplier = Mathf.Clamp01(pressure / 50f);
            SetSpeed(targetSpeed * pressureMultiplier);
        }

        private void SetSpeed(float speed)
        {
            if (Mathf.Approximately(CurrentSpeed, speed))
                return;

            CurrentSpeed = speed;
            OnSpeedChanged?.Invoke(CurrentSpeed);
        }

        private void UpdateDistance()
        {
            if (CurrentSpeed > 0f)
            {
                float distance = CurrentSpeed * Time.deltaTime;
                LevelManager.Instance?.AddDistance(distance);
            }
        }
    }
}
