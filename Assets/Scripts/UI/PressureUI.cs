using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Steambound.Systems;

namespace Steambound.UI
{
    public class PressureUI : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Slider pressureBar;
        [SerializeField] private TextMeshProUGUI pressureText;
        [SerializeField] private Image fillImage;
        [SerializeField] private GameObject warningIndicator;

        [Header("Colors")]
        [SerializeField] private Color lowColor = Color.yellow;
        [SerializeField] private Color optimalColor = Color.green;
        [SerializeField] private Color highColor = Color.red;

        private void Start()
        {
            if (BoilerSystem.Instance != null)
            {
                BoilerSystem.Instance.OnPressureChanged += UpdateDisplay;
                BoilerSystem.Instance.OnOverpressureStart += ShowWarning;
                BoilerSystem.Instance.OnOverpressureEnd += HideWarning;
                UpdateDisplay(BoilerSystem.Instance.Pressure);
            }

            if (warningIndicator != null)
                warningIndicator.SetActive(false);
        }

        private void OnDestroy()
        {
            if (BoilerSystem.Instance != null)
            {
                BoilerSystem.Instance.OnPressureChanged -= UpdateDisplay;
                BoilerSystem.Instance.OnOverpressureStart -= ShowWarning;
                BoilerSystem.Instance.OnOverpressureEnd -= HideWarning;
            }
        }

        private void UpdateDisplay(float pressure)
        {
            if (pressureBar != null)
                pressureBar.value = Mathf.Clamp01(pressure / 100f);

            if (pressureText != null)
                pressureText.text = $"{pressure:F0}%";

            if (fillImage != null)
            {
                if (pressure < 30f)
                    fillImage.color = lowColor;
                else if (pressure <= 70f)
                    fillImage.color = optimalColor;
                else
                    fillImage.color = highColor;
            }
        }

        private void ShowWarning()
        {
            if (warningIndicator != null)
                warningIndicator.SetActive(true);
        }

        private void HideWarning()
        {
            if (warningIndicator != null)
                warningIndicator.SetActive(false);
        }
    }
}
