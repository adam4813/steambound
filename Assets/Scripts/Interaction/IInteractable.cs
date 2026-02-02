namespace Steambound.Interaction
{
    public interface IInteractable
    {
        string DisplayName { get; }
        float InteractionDuration { get; }

        bool CanInteract();
        void OnInteractionStart();
        void OnInteractionProgress(float progress);
        void OnInteractionComplete();
        void OnInteractionCancel();
    }
}
