using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Steambound.Level;

namespace Steambound.UI
{
    public class LevelHUD : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private TextMeshProUGUI timerText;
        [SerializeField] private Slider progressBar;
        [SerializeField] private TextMeshProUGUI stateText;
        [SerializeField] private GameObject hudPanel;

        private void Start()
        {
            if (LevelManager.Instance != null)
            {
                LevelManager.Instance.OnStateChanged += HandleStateChanged;
                LevelManager.Instance.OnTimerUpdated += HandleTimerUpdated;
                LevelManager.Instance.OnProgressUpdated += HandleProgressUpdated;

                HandleStateChanged(LevelManager.Instance.CurrentState);
            }
        }

        private void OnDestroy()
        {
            if (LevelManager.Instance != null)
            {
                LevelManager.Instance.OnStateChanged -= HandleStateChanged;
                LevelManager.Instance.OnTimerUpdated -= HandleTimerUpdated;
                LevelManager.Instance.OnProgressUpdated -= HandleProgressUpdated;
            }
        }

        private void HandleStateChanged(LevelState state)
        {
            switch (state)
            {
                case LevelState.WaitingToStart:
                    stateText.text = "Pull Throttle to Start";
                    timerText.text = "0:00";
                    progressBar.value = 0;
                    break;
                case LevelState.Countdown:
                    stateText.text = "Get Ready!";
                    break;
                case LevelState.Running:
                    stateText.text = "";
                    break;
                case LevelState.Complete:
                    stateText.text = "Level Complete!";
                    break;
            }
        }

        private void HandleTimerUpdated(float time)
        {
            int minutes = Mathf.FloorToInt(time / 60f);
            int seconds = Mathf.FloorToInt(time % 60f);
            timerText.text = $"{minutes}:{seconds:D2}";
        }

        private void HandleProgressUpdated(float progress)
        {
            progressBar.value = progress;
        }
    }
}
