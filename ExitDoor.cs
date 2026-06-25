using UnityEngine;

public class ExitDoor : MonoBehaviour, IInteractable
{
    public string PromptText => LocalizationService.Get("prompt.exit");
    public bool IsAvailable => true;

    public void Interact()
    {
        GameManager.Instance?.OnWindowLookedBack();
    }
}