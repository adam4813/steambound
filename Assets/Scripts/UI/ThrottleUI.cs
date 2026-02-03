using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Steambound.Stations;
using Steambound.Systems;

namespace Steambound.UI
{
    public class ThrottleUI : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private ThrottleStation throttleStation;
        [SerializeField] private TextMeshProUGUI statusText;
        [SerializeField] private TextMeshProUGUI speedText;
        [SerializeField] private Image statusIndicator;

        [Header("Colors")]
        [SerializeField] private Color activeColor = Color.green;
        [SerializeField] private Color coastingColor = Color.yellow;
        [SerializeField] private Color stoppedColor = Color.gray;

        private void Start()
        {
            if (throttleStation != null)
            {
                throttleStation.OnThrottleActiveChanged += UpdateStatusDisplay;
                UpdateStatusDisplay(throttleStation.IsActive);
            }

            if (TrainMovement.Instance != null)
            {
                TrainMovement.Instance.OnSpeedChanged += UpdateSpeedDisplay;
                UpdateSpeedDisplay(TrainMovement.Instance.CurrentSpeed);
            }
        }

        private void OnDestroy()
        {
            if (throttleStation != null)
            {
                throttleStation.OnThrottleActiveChanged -= UpdateStatusDisplay;
            }

            if (TrainMovement.Instance != null)
            {
                TrainMovement.Instance.OnSpeedChanged -= UpdateSpeedDisplay;
            }
        }

        private void UpdateStatusDisplay(bool isActive)
        {
            if (statusText != null)
            {
                statusText.text = isActive ? "POWER" : "COAST";
            }

            UpdateIndicatorColor();
        }

        private void UpdateSpeedDisplay(float speed)
        {
            if (speedText != null)
            {
                speedText.text = $"{speed:F1} m/s";
            }

            UpdateIndicatorColor();
        }

        private void UpdateIndicatorColor()
        {
            if (statusIndicator == null)
                return;

            float speed = TrainMovement.Instance?.CurrentSpeed ?? 0f;
            bool isActive = throttleStation?.IsActive ?? false;

            if (speed <= 0.1f)
                statusIndicator.color = stoppedColor;
            else if (isActive)
                statusIndicator.color = activeColor;
            else
                statusIndicator.color = coastingColor;
        }
    }
}
