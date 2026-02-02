using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Steambound.Systems;
using Steambound.Stations;

namespace Steambound.UI
{
    public class WaterValveUI : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Slider waterLevelBar;
        [SerializeField] private TextMeshProUGUI stateText;
        [SerializeField] private WaterValveStation valveStation;

        [Header("Colors")]
        [SerializeField] private Color openColor = Color.green;
        [SerializeField] private Color closedColor = Color.gray;

        private void Start()
        {
            if (BoilerSystem.Instance != null)
            {
                BoilerSystem.Instance.OnWaterLevelChanged += UpdateWaterDisplay;
                UpdateWaterDisplay(BoilerSystem.Instance.WaterLevel);
            }
        }

        private void OnDestroy()
        {
            if (BoilerSystem.Instance != null)
            {
                BoilerSystem.Instance.OnWaterLevelChanged -= UpdateWaterDisplay;
            }
        }

        private void Update()
        {
            UpdateValveState();
        }

        private void UpdateWaterDisplay(float waterLevel)
        {
            if (waterLevelBar != null)
                waterLevelBar.value = waterLevel / 100f;
        }

        private void UpdateValveState()
        {
            if (stateText != null && valveStation != null)
            {
                bool isOpen = valveStation.IsOpen;
                stateText.text = isOpen ? "OPEN" : "CLOSED";
                stateText.color = isOpen ? openColor : closedColor;
            }
        }
    }
}
