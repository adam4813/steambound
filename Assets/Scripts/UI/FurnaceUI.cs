using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Steambound.Systems;

namespace Steambound.UI
{
    public class FurnaceUI : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Slider temperatureBar;
        [SerializeField] private TextMeshProUGUI temperatureText;
        [SerializeField] private Image fillImage;

        [Header("Colors")]
        [SerializeField] private Color coldColor = Color.blue;
        [SerializeField] private Color hotColor = Color.red;

        private void Start()
        {
            if (BoilerSystem.Instance != null)
            {
                BoilerSystem.Instance.OnTemperatureChanged += UpdateDisplay;
                UpdateDisplay(BoilerSystem.Instance.Temperature);
            }
        }

        private void OnDestroy()
        {
            if (BoilerSystem.Instance != null)
            {
                BoilerSystem.Instance.OnTemperatureChanged -= UpdateDisplay;
            }
        }

        private void UpdateDisplay(float temperature)
        {
            if (temperatureBar != null)
                temperatureBar.value = temperature / 100f;

            if (temperatureText != null)
                temperatureText.text = $"{temperature:F0}%";

            if (fillImage != null)
                fillImage.color = Color.Lerp(coldColor, hotColor, temperature / 100f);
        }
    }
}
