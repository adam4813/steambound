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
        [SerializeField] private float accelerationTime = 2f;
        [SerializeField] private AnimationCurve accelerationCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
        [SerializeField] private float coastDeceleration = 2f;
        [SerializeField] private float minPressureToMove = 10f;

        [Header("Consumption Settings")]
        [SerializeField] private float pressureConsumptionRate = 5f;

        [Header("References")]
        [SerializeField] private ThrottleStation throttleStation;

        public float CurrentSpeed { get; private set; }
        public float MaxSpeed => maxSpeed;
        public bool IsThrottleActive => throttleStation != null && throttleStation.IsActive;
        public event Action<float> OnSpeedChanged;

        private float _accelerationProgress;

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
                    _accelerationProgress = 0f;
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
                // Throttle held and have pressure: accelerate using curve
                float pressureMultiplier = Mathf.Clamp01(pressure / 50f);
                float targetSpeed = maxSpeed * pressureMultiplier;

                // Progress acceleration over time
                _accelerationProgress = Mathf.Clamp01(_accelerationProgress + Time.deltaTime / accelerationTime);
                float curveValue = accelerationCurve.Evaluate(_accelerationProgress);
                float newSpeed = Mathf.Min(targetSpeed, maxSpeed * curveValue);
                
                SetSpeed(newSpeed);

                // Consume pressure scaled by current speed (faster = more consumption)
                float speedRatio = maxSpeed > 0 ? CurrentSpeed / maxSpeed : 0f;
                float scaledConsumption = pressureConsumptionRate * Mathf.Max(0.2f, speedRatio);
                BoilerSystem.Instance.SetConsumptionRate(scaledConsumption);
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
                
                // Update acceleration progress to match current speed ratio
                _accelerationProgress = maxSpeed > 0 ? CurrentSpeed / maxSpeed : 0f;
            }
            else
            {
                _accelerationProgress = 0f;
            }
        }

        private void SetSpeed(float speed)
        {
            speed = Mathf.Clamp(speed, 0f, maxSpeed);
            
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
