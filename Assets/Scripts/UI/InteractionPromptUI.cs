using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Steambound.Player;
using Steambound.Interaction;

namespace Steambound.UI
{
    public class InteractionPromptUI : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private PlayerInteractor playerInteractor;
        [SerializeField] private GameObject promptPanel;
        [SerializeField] private TextMeshProUGUI stationNameText;
        [SerializeField] private TextMeshProUGUI inputHintText;
        [SerializeField] private Slider progressBar;

        [Header("Settings")]
        [SerializeField] private string inputHint = "[E] Hold to interact";
        [SerializeField] private string instantInputHint = "[E] Interact";

        private void Start()
        {
            if (playerInteractor == null)
                playerInteractor = FindFirstObjectByType<PlayerInteractor>();

            if (playerInteractor != null)
            {
                playerInteractor.OnInteractableChanged += HandleInteractableChanged;
                playerInteractor.OnInteractionProgress += HandleInteractionProgress;
                playerInteractor.OnInteractionCompleted += HandleInteractionEnded;
                playerInteractor.OnInteractionCancelled += HandleInteractionEnded;
            }

            HidePrompt();
        }

        private void OnDestroy()
        {
            if (playerInteractor != null)
            {
                playerInteractor.OnInteractableChanged -= HandleInteractableChanged;
                playerInteractor.OnInteractionProgress -= HandleInteractionProgress;
                playerInteractor.OnInteractionCompleted -= HandleInteractionEnded;
                playerInteractor.OnInteractionCancelled -= HandleInteractionEnded;
            }
        }

        private void HandleInteractableChanged(IInteractable interactable)
        {
            if (interactable == null)
            {
                HidePrompt();
                return;
            }

            ShowPrompt(interactable);
        }

        private void ShowPrompt(IInteractable interactable)
        {
            promptPanel.SetActive(true);
            stationNameText.text = interactable.DisplayName;
            inputHintText.text = interactable.InteractionDuration <= 0 ? instantInputHint : inputHint;
            progressBar.value = 0;
            progressBar.gameObject.SetActive(interactable.InteractionDuration > 0);
        }

        private void HidePrompt()
        {
            promptPanel.SetActive(false);
        }

        private void HandleInteractionProgress(float progress)
        {
            progressBar.value = progress;
        }

        private void HandleInteractionEnded()
        {
            progressBar.value = 0;
        }
    }
}
