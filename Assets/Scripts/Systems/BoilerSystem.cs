using System;
using UnityEngine;

namespace Steambound.Systems
{
    public class BoilerSystem : MonoBehaviour
    {
        public static BoilerSystem Instance { get; private set; }

        [Header("Coal")]
        [SerializeField] private int hopperCoalAmount = 10;
        [SerializeField] private float fuelPerCoal = 30f;
        [SerializeField] private float fuelBurnRate = 5f;
        [SerializeField] private float initialFuel = 0f;

        [Header("Water")]
        [SerializeField] private float initialWaterTank = 100f;
        [SerializeField] private float initialWaterLevel = 50f;
        [SerializeField] private float waterPerPump = 15f;
        [SerializeField] private float waterConsumptionRate = 3f;

        [Header("Pressure")]
        [SerializeField] private float pressureGenerationRate = 10f;
        [SerializeField] private float overpressureSlowdown = 0.3f;
        [SerializeField] private float pressureReliefRate = 15f;

        // Current values
        public int HopperCoal { get; private set; }
        public float Fuel { get; private set; }
        public float WaterTank { get; private set; }
        public float WaterLevel { get; private set; }
        public float Pressure { get; private set; }
        public bool IsVenting { get; private set; }

        // Player-facing states
        public bool IsOverpressure => Pressure > 100f;
        public bool IsBurning => Fuel > 0;
        public bool HasWater => WaterLevel > 0;
        public bool CanPumpWater => WaterTank > 0 && WaterLevel < 100f;

        // Events
        public event Action<int> OnHopperCoalChanged;
        public event Action<float> OnFuelChanged;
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
            Fuel = initialFuel;
            WaterTank = initialWaterTank;
            WaterLevel = initialWaterLevel;
            Pressure = 0f;

            NotifyAll();
        }

        private void Update()
        {
            if (Level.LevelManager.Instance == null || 
                Level.LevelManager.Instance.CurrentState != Level.LevelState.Running)
                return;

            BurnFuel();
            GeneratePressure();
            VentIfActive();
            ConsumePressure();
            CheckOverpressure();
        }

        private void BurnFuel()
        {
            if (Fuel <= 0)
                return;

            Fuel = Mathf.Max(0, Fuel - fuelBurnRate * Time.deltaTime);
            OnFuelChanged?.Invoke(Fuel);
        }

        private void GeneratePressure()
        {
            if (!IsBurning || !HasWater)
                return;

            // Generate pressure at constant rate, slower if overpressure
            float rate = pressureGenerationRate;
            if (IsOverpressure)
            {
                rate *= overpressureSlowdown;
            }

            float pressureGain = rate * Time.deltaTime;
            float waterUsed = waterConsumptionRate * Time.deltaTime;

            WaterLevel = Mathf.Max(0, WaterLevel - waterUsed);
            Pressure += pressureGain;

            OnWaterLevelChanged?.Invoke(WaterLevel);
            OnPressureChanged?.Invoke(Pressure);
        }

        private void VentIfActive()
        {
            if (!IsVenting || Pressure <= 0)
                return;

            Pressure = Mathf.Max(0, Pressure - pressureReliefRate * Time.deltaTime);
            OnPressureChanged?.Invoke(Pressure);
        }

        private void ConsumePressure()
        {
            if (_currentConsumptionRate <= 0)
                return;

            Pressure = Mathf.Max(0, Pressure - _currentConsumptionRate * Time.deltaTime);
            OnPressureChanged?.Invoke(Pressure);
        }

        private void CheckOverpressure()
        {
            if (IsOverpressure && !_wasOverpressure)
            {
                _wasOverpressure = true;
                OnOverpressureStart?.Invoke();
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

        // Called by FurnaceStation
        public void AddCoalToFurnace()
        {
            Fuel = Mathf.Min(100f, Fuel + fuelPerCoal);
            OnFuelChanged?.Invoke(Fuel);
            Debug.Log($"[BoilerSystem] Coal added! Fuel: {Fuel:F0}%");
        }

        // Called by WaterPumpStation
        public void PumpWater()
        {
            if (!CanPumpWater)
                return;

            float amount = Mathf.Min(waterPerPump, WaterTank, 100f - WaterLevel);
            WaterTank -= amount;
            WaterLevel += amount;

            OnWaterTankChanged?.Invoke(WaterTank);
            OnWaterLevelChanged?.Invoke(WaterLevel);
        }

        // Called by PressureReliefStation (hold action)
        public void SetVenting(bool venting)
        {
            IsVenting = venting;
        }

        // Called by Throttle/Train
        public void SetConsumptionRate(float rate)
        {
            _currentConsumptionRate = rate;
        }

        private void NotifyAll()
        {
            OnHopperCoalChanged?.Invoke(HopperCoal);
            OnFuelChanged?.Invoke(Fuel);
            OnWaterTankChanged?.Invoke(WaterTank);
            OnWaterLevelChanged?.Invoke(WaterLevel);
            OnPressureChanged?.Invoke(Pressure);
        }

        public void ResetBoiler()
        {
            HopperCoal = hopperCoalAmount;
            Fuel = 0f;
            WaterTank = initialWaterTank;
            WaterLevel = initialWaterLevel;
            Pressure = 0f;
            IsVenting = false;
            _wasOverpressure = false;
            _currentConsumptionRate = 0f;
            NotifyAll();
        }
    }
}
