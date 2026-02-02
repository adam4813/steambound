using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Steambound.Systems;

namespace Steambound.UI
{
    public class FurnaceUI : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Slider fuelBar;
        [SerializeField] private TextMeshProUGUI fuelText;
        [SerializeField] private Image fillImage;

        [Header("Colors")]
        [SerializeField] private Color emptyColor = Color.gray;
        [SerializeField] private Color burningColor = Color.orange;

        private void Start()
        {
            if (BoilerSystem.Instance != null)
            {
                BoilerSystem.Instance.OnFuelChanged += UpdateDisplay;
                UpdateDisplay(BoilerSystem.Instance.Fuel);
            }
        }

        private void OnDestroy()
        {
            if (BoilerSystem.Instance != null)
            {
                BoilerSystem.Instance.OnFuelChanged -= UpdateDisplay;
            }
        }

        private void UpdateDisplay(float fuel)
        {
            if (fuelBar != null)
                fuelBar.value = fuel / 100f;

            if (fuelText != null)
                fuelText.text = $"Fuel: {fuel:F0}%";

            if (fillImage != null)
                fillImage.color = fuel > 0 ? burningColor : emptyColor;
        }
    }
}
