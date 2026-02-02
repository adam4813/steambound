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
        [SerializeField] private TextMeshProUGUI settingText;
        [SerializeField] private TextMeshProUGUI speedText;
        [SerializeField] private Image[] settingIndicators; // 3 elements: Off, Cruise, Full

        [Header("Colors")]
        [SerializeField] private Color activeColor = Color.green;
        [SerializeField] private Color inactiveColor = Color.gray;

        private void Start()
        {
            if (throttleStation != null)
            {
                throttleStation.OnThrottleChanged += UpdateSettingDisplay;
                UpdateSettingDisplay(throttleStation.CurrentSetting);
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
                throttleStation.OnThrottleChanged -= UpdateSettingDisplay;
            }

            if (TrainMovement.Instance != null)
            {
                TrainMovement.Instance.OnSpeedChanged -= UpdateSpeedDisplay;
            }
        }

        private void UpdateSettingDisplay(ThrottleSetting setting)
        {
            if (settingText != null)
            {
                settingText.text = setting switch
                {
                    ThrottleSetting.Off => "OFF",
                    ThrottleSetting.Cruise => "CRUISE",
                    ThrottleSetting.Full => "FULL",
                    _ => "OFF"
                };
            }

            if (settingIndicators != null && settingIndicators.Length == 3)
            {
                for (int i = 0; i < 3; i++)
                {
                    if (settingIndicators[i] != null)
                    {
                        settingIndicators[i].color = (i == (int)setting) ? activeColor : inactiveColor;
                    }
                }
            }
        }

        private void UpdateSpeedDisplay(float speed)
        {
            if (speedText != null)
            {
                speedText.text = $"{speed:F1} m/s";
            }
        }
    }
}
