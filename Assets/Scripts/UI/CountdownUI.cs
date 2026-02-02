using UnityEngine;
using TMPro;
using Steambound.Level;

namespace Steambound.UI
{
    public class CountdownUI : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private GameObject countdownPanel;
        [SerializeField] private TextMeshProUGUI countdownText;

        [Header("Settings")]
        [SerializeField] private string goText = "GO!";
        [SerializeField] private float hideDelay = 0.5f;

        private void Start()
        {
            if (LevelManager.Instance != null)
            {
                LevelManager.Instance.OnCountdownTick += HandleCountdownTick;
                LevelManager.Instance.OnStateChanged += HandleStateChanged;
            }

            Hide();
        }

        private void OnDestroy()
        {
            if (LevelManager.Instance != null)
            {
                LevelManager.Instance.OnCountdownTick -= HandleCountdownTick;
                LevelManager.Instance.OnStateChanged -= HandleStateChanged;
            }
        }

        private void HandleCountdownTick(int count)
        {
            Show();

            if (count == 0)
            {
                countdownText.text = goText;
            }
            else
            {
                countdownText.text = count.ToString();
            }
        }

        private void HandleStateChanged(LevelState state)
        {
            if (state == LevelState.Running)
            {
                Invoke(nameof(Hide), hideDelay);
            }
        }

        private void Show()
        {
            countdownPanel.SetActive(true);
        }

        private void Hide()
        {
            countdownPanel.SetActive(false);
        }
    }
}
