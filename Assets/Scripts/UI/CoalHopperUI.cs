using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Steambound.Systems;

namespace Steambound.UI
{
    public class CoalHopperUI : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private TextMeshProUGUI coalCountText;

        private void Start()
        {
            if (BoilerSystem.Instance != null)
            {
                BoilerSystem.Instance.OnHopperCoalChanged += UpdateDisplay;
                UpdateDisplay(BoilerSystem.Instance.HopperCoal);
            }
        }

        private void OnDestroy()
        {
            if (BoilerSystem.Instance != null)
            {
                BoilerSystem.Instance.OnHopperCoalChanged -= UpdateDisplay;
            }
        }

        private void UpdateDisplay(int coalCount)
        {
            coalCountText.text = $"Coal: {coalCount}";
        }
    }
}
