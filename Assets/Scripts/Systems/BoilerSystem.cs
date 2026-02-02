using System;
using UnityEngine;

namespace Steambound.Systems
{
    public class BoilerSystem : MonoBehaviour
    {
        public static BoilerSystem Instance { get; private set; }

        [Header("Coal")]
        [SerializeField] private int hopperCoalAmount = 10;
        [SerializeField] private float temperaturePerCoal = 25f;

        [Header("Temperature")]
        [SerializeField] private float initialTemperature = 0f;
        [SerializeField] private float temperatureDecayRate = 2f;
        [SerializeField] private float minTemperatureForPressure = 20f;

        [Header("Water")]
        [SerializeField] private float initialWaterTank = 100f;
        [SerializeField] private float initialWaterLevel = 50f;
        [SerializeField] private float waterPerPump = 15f;
        [SerializeField] private float waterConsumptionRate = 5f;

        [Header("Pressure")]
        [SerializeField] private float pressureGenerationRate = 8f;
        [SerializeField] private float overpressureThreshold = 100f;
        [SerializeField] private float minWaterForGeneration = 5f;

        // Current values (internal)
        public int HopperCoal { get; private set; }
        public float Temperature { get; private set; }
        public float WaterTank { get; private set; }
        public float WaterLevel { get; private set; }
        public float Pressure { get; private set; }
        
        // Player-facing states
        public bool IsOverpressure => Pressure > overpressureThreshold;
        public bool IsLowPressure => Pressure < 20f;
        public bool IsOptimalPressure => Pressure >= 40f && Pressure <= 70f;
        public bool IsHeatWasted => Temperature >= minTemperatureForPressure && WaterLevel < minWaterForGeneration;
        public bool IsWaterCold => WaterLevel >= minWaterForGeneration && Temperature < minTemperatureForPressure;
        public bool CanPumpWater => WaterTank > 0 && WaterLevel < 100f;

        // Events
        public event Action<int> OnHopperCoalChanged;
        public event Action<float> OnTemperatureChanged;
        public event Action<float> OnWaterTankChanged;
        public event Action<float> OnWaterLevelChanged;
        public event Action<float> OnPressureChanged;
        public event Action OnOverpressureStart;
        public event Action OnOverpressureEnd;

        private bool _wasOverpressure;
        private float _currentConsumptionRate;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        private void Start()
        {
            HopperCoal = hopperCoalAmount;
            Temperature = initialTemperature;
            WaterTank = initialWaterTank;
            WaterLevel = initialWaterLevel;
            Pressure = 0f;

            NotifyAll();
        }

        private void Update()
        {
            // Only simulate when level is running
            if (Level.LevelManager.Instance == null || 
                Level.LevelManager.Instance.CurrentState != Level.LevelState.Running)
                return;

            UpdateTemperature();
            UpdatePressure();
            CheckOverpressure();
        }

        private void UpdateTemperature()
        {
            if (Temperature > 0)
            {
                Temperature = Mathf.Max(0, Temperature - temperatureDecayRate * Time.deltaTime);
                OnTemperatureChanged?.Invoke(Temperature);
            }
        }

        private void UpdatePressure()
        {
            float netChange = 0f;

            // Generate pressure only if we have BOTH enough temperature AND enough water
            bool hasHeat = Temperature >= minTemperatureForPressure;
            bool hasWater = WaterLevel >= minWaterForGeneration;

            if (hasHeat && hasWater)
            {
                // Pressure generation scales with temperature
                float generationMultiplier = Temperature / 100f;
                float pressureGenerated = pressureGenerationRate * generationMultiplier * Time.deltaTime;
                float waterConsumed = waterConsumptionRate * generationMultiplier * Time.deltaTime;

                WaterLevel = Mathf.Max(0, WaterLevel - waterConsumed);
                netChange += pressureGenerated;

                OnWaterLevelChanged?.Invoke(WaterLevel);
            }
            // If heat but no water: heat is wasted (temp still decays in UpdateTemperature)
            // If water but no heat: water sits idle, minimal pressure generated

            // Consume pressure (from throttle, hills, etc.)
            netChange -= _currentConsumptionRate * Time.deltaTime;

            Pressure = Mathf.Max(0, Pressure + netChange);
            OnPressureChanged?.Invoke(Pressure);
        }

        private void CheckOverpressure()
        {
            if (IsOverpressure && !_wasOverpressure)
            {
                _wasOverpressure = true;
                OnOverpressureStart?.Invoke();
                Debug.LogWarning("[BoilerSystem] OVERPRESSURE WARNING!");
            }
            else if (!IsOverpressure && _wasOverpressure)
            {
                _wasOverpressure = false;
                OnOverpressureEnd?.Invoke();
            }
        }

        // Called by CoalHopperStation
        public bool TryTakeCoal()
        {
            if (HopperCoal <= 0)
                return false;

            HopperCoal--;
            OnHopperCoalChanged?.Invoke(HopperCoal);
            return true;
        }

        // Called by FurnaceStation when coal is added
        public void AddCoalToFurnace()
        {
            Temperature = Mathf.Min(100f, Temperature + temperaturePerCoal);
            OnTemperatureChanged?.Invoke(Temperature);
            Debug.Log($"[BoilerSystem] Coal added! Temperature +{temperaturePerCoal}% → {Temperature}%");
        }

        // Called by WaterPumpStation
        public void PumpWater()
        {
            if (!CanPumpWater)
                return;

            float amountToAdd = Mathf.Min(waterPerPump, WaterTank, 100f - WaterLevel);
            WaterTank -= amountToAdd;
            WaterLevel += amountToAdd;

            OnWaterTankChanged?.Invoke(WaterTank);
            OnWaterLevelChanged?.Invoke(WaterLevel);
            Debug.Log($"[BoilerSystem] Pumped {amountToAdd:F0}% water. Tank: {WaterTank:F0}%, Boiler: {WaterLevel:F0}%");
        }

        // Called by PressureReliefStation
        public void VentPressure(float amount)
        {
            Pressure = Mathf.Max(0, Pressure - amount);
            OnPressureChanged?.Invoke(Pressure);
        }

        // Called by Throttle/Train to set consumption rate
        public void SetConsumptionRate(float rate)
        {
            _currentConsumptionRate = rate;
        }

        private void NotifyAll()
        {
            OnHopperCoalChanged?.Invoke(HopperCoal);
            OnTemperatureChanged?.Invoke(Temperature);
            OnWaterTankChanged?.Invoke(WaterTank);
            OnWaterLevelChanged?.Invoke(WaterLevel);
            OnPressureChanged?.Invoke(Pressure);
        }

        public void ResetBoiler()
        {
            HopperCoal = hopperCoalAmount;
            Temperature = initialTemperature;
            WaterTank = initialWaterTank;
            WaterLevel = initialWaterLevel;
            Pressure = 0f;
            _wasOverpressure = false;
            _currentConsumptionRate = 0f;
            NotifyAll();
        }
    }
}
