using System;
using System.Collections;
using UnityEngine;

namespace Steambound.Level
{
    public enum LevelState
    {
        WaitingToStart,
        Countdown,
        Running,
        Complete
    }

    public class LevelManager : MonoBehaviour
    {
        public static LevelManager Instance { get; private set; }

        [Header("Level Settings")]
        [SerializeField] private LegData currentLeg;
        [SerializeField] private float countdownDuration = 3f;

        public event Action<LevelState> OnStateChanged;
        public event Action<int> OnCountdownTick; // 3, 2, 1, 0 (0 = GO!)
        public event Action<float> OnTimerUpdated;
        public event Action<float> OnProgressUpdated;

        public LevelState CurrentState { get; private set; } = LevelState.WaitingToStart;
        public float ElapsedTime { get; private set; }
        public float Progress { get; private set; }
        public LegData CurrentLeg => currentLeg;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        private void Update()
        {
            if (CurrentState == LevelState.Running)
            {
                UpdateTimer();
            }
        }

        public void StartCountdown()
        {
            if (CurrentState != LevelState.WaitingToStart)
                return;

            StartCoroutine(CountdownCoroutine());
        }

        private IEnumerator CountdownCoroutine()
        {
            SetState(LevelState.Countdown);

            for (int i = (int)countdownDuration; i > 0; i--)
            {
                OnCountdownTick?.Invoke(i);
                yield return new WaitForSeconds(1f);
            }

            OnCountdownTick?.Invoke(0); // GO!
            yield return new WaitForSeconds(0.5f);

            StartLevel();
        }

        private void StartLevel()
        {
            ElapsedTime = 0f;
            Progress = 0f;
            SetState(LevelState.Running);
        }

        private void UpdateTimer()
        {
            ElapsedTime += Time.deltaTime;
            OnTimerUpdated?.Invoke(ElapsedTime);

            // Calculate progress based on target time
            if (currentLeg != null && currentLeg.TargetTime > 0)
            {
                Progress = Mathf.Clamp01(ElapsedTime / currentLeg.TargetTime);
                OnProgressUpdated?.Invoke(Progress);
            }
        }

        public void CompleteLevel()
        {
            if (CurrentState != LevelState.Running)
                return;

            SetState(LevelState.Complete);
            Debug.Log($"[LevelManager] Level complete! Time: {ElapsedTime:F1}s");
        }

        private void SetState(LevelState newState)
        {
            if (CurrentState == newState)
                return;

            CurrentState = newState;
            OnStateChanged?.Invoke(CurrentState);
            Debug.Log($"[LevelManager] State changed to: {newState}");
        }

        public void ResetLevel()
        {
            StopAllCoroutines();
            ElapsedTime = 0f;
            Progress = 0f;
            SetState(LevelState.WaitingToStart);
        }
    }
}
