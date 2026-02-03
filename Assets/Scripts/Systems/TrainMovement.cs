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
        [SerializeField] private float maxSpeed = 8f;
        [SerializeField] private float acceleration = 4f;
        [SerializeField] private float coastDeceleration = 2f;
        [SerializeField] private float minPressureToMove = 10f;

        [Header("Consumption Settings")]
        [SerializeField] private float pressureConsumptionRate = 5f;

        [Header("References")]
        [SerializeField] private ThrottleStation throttleStation;

        public float CurrentSpeed { get; private set; }
        public bool IsThrottleActive => throttleStation != null && throttleStation.IsActive;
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

        private void Update()
        {
            if (LevelManager.Instance == null || LevelManager.Instance.CurrentState != LevelState.Running)
            {
                if (CurrentSpeed != 0f)
                {
                    SetSpeed(0f);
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
                ApplyCoasting();
                return;
            }

            float pressure = BoilerSystem.Instance.Pressure;

            if (IsThrottleActive && pressure >= minPressureToMove)
            {
                // Throttle held and have pressure: accelerate and consume
                float targetSpeed = maxSpeed * Mathf.Clamp01(pressure / 50f);
                float newSpeed = Mathf.MoveTowards(CurrentSpeed, targetSpeed, acceleration * Time.deltaTime);
                SetSpeed(newSpeed);

                // Consume pressure while throttle is active
                BoilerSystem.Instance.SetConsumptionRate(pressureConsumptionRate);
            }
            else
            {
                // Throttle released or no pressure: coast
                BoilerSystem.Instance.SetConsumptionRate(0f);
                ApplyCoasting();
            }
        }

        private void ApplyCoasting()
        {
            if (CurrentSpeed > 0f)
            {
                float newSpeed = Mathf.MoveTowards(CurrentSpeed, 0f, coastDeceleration * Time.deltaTime);
                SetSpeed(newSpeed);
            }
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
