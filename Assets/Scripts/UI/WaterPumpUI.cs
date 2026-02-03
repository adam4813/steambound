using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Steambound.Systems;

namespace Steambound.UI
{
    public class WaterPumpUI : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Slider waterBar;
        [SerializeField] private TextMeshProUGUI waterText;

        private void Start()
        {
            if (BoilerSystem.Instance != null)
            {
                BoilerSystem.Instance.OnWaterLevelChanged += UpdateDisplay;
                UpdateDisplay(BoilerSystem.Instance.WaterLevel);
            }
        }

        private void OnDestroy()
        {
            if (BoilerSystem.Instance != null)
            {
                BoilerSystem.Instance.OnWaterLevelChanged -= UpdateDisplay;
            }
        }

        private void UpdateDisplay(float waterLevel)
        {
            if (waterBar != null)
                waterBar.value = waterLevel / 100f;
            if (waterText != null)
                waterText.text = $"Water: {waterLevel:F0}%";
        }
    }
}
