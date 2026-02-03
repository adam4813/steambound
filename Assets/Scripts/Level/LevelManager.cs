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
        [SerializeField] private float trackLength = 100f;

        public event Action<LevelState> OnStateChanged;
        public event Action<int> OnCountdownTick;
        public event Action OnLevelStarted;
        public event Action<float> OnTimerUpdated;
        public event Action<float> OnDistanceUpdated;
        public event Action<float> OnProgressUpdated;

        public LevelState CurrentState { get; private set; } = LevelState.WaitingToStart;
        public float ElapsedTime { get; private set; }
        public float DistanceTraveled { get; private set; }
        public float Progress => trackLength > 0 ? Mathf.Clamp01(DistanceTraveled / trackLength) : 0f;
        public LegData CurrentLeg => currentLeg;
        public float TrackLength => trackLength;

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

            OnCountdownTick?.Invoke(0);
            yield return new WaitForSeconds(0.5f);

            StartLevel();
        }

        private void StartLevel()
        {
            ElapsedTime = 0f;
            DistanceTraveled = 0f;
            SetState(LevelState.Running);
            OnLevelStarted?.Invoke();
            OnDistanceUpdated?.Invoke(DistanceTraveled);
            OnProgressUpdated?.Invoke(Progress);
        }

        private void UpdateTimer()
        {
            ElapsedTime += Time.deltaTime;
            OnTimerUpdated?.Invoke(ElapsedTime);
        }

        // Called by TrainController or throttle system to add distance
        public void AddDistance(float distance)
        {
            if (CurrentState != LevelState.Running)
                return;

            DistanceTraveled += distance;
            OnDistanceUpdated?.Invoke(DistanceTraveled);
            OnProgressUpdated?.Invoke(Progress);

            if (DistanceTraveled >= trackLength)
            {
                CompleteLevel();
            }
        }

        public void CompleteLevel()
        {
            if (CurrentState != LevelState.Running)
                return;

            SetState(LevelState.Complete);
            Debug.Log($"[LevelManager] Level complete! Time: {ElapsedTime:F1}s, Distance: {DistanceTraveled:F0}m");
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
            DistanceTraveled = 0f;
            SetState(LevelState.WaitingToStart);
        }
    }
}
