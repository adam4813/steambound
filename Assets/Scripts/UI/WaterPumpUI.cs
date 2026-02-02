using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Steambound.Systems;

namespace Steambound.UI
{
    public class WaterPumpUI : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Slider tankBar;
        [SerializeField] private Slider boilerBar;
        [SerializeField] private TextMeshProUGUI tankText;
        [SerializeField] private TextMeshProUGUI boilerText;

        private void Start()
        {
            if (BoilerSystem.Instance != null)
            {
                BoilerSystem.Instance.OnWaterTankChanged += UpdateTankDisplay;
                BoilerSystem.Instance.OnWaterLevelChanged += UpdateBoilerDisplay;
                UpdateTankDisplay(BoilerSystem.Instance.WaterTank);
                UpdateBoilerDisplay(BoilerSystem.Instance.WaterLevel);
            }
        }

        private void OnDestroy()
        {
            if (BoilerSystem.Instance != null)
            {
                BoilerSystem.Instance.OnWaterTankChanged -= UpdateTankDisplay;
                BoilerSystem.Instance.OnWaterLevelChanged -= UpdateBoilerDisplay;
            }
        }

        private void UpdateTankDisplay(float tankLevel)
        {
            if (tankBar != null)
                tankBar.value = tankLevel / 100f;
            if (tankText != null)
                tankText.text = $"Tank: {tankLevel:F0}%";
        }

        private void UpdateBoilerDisplay(float boilerLevel)
        {
            if (boilerBar != null)
                boilerBar.value = boilerLevel / 100f;
            if (boilerText != null)
                boilerText.text = $"Boiler: {boilerLevel:F0}%";
        }
    }
}
