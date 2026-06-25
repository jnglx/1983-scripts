using UnityEngine;


public class TurretEntryPoint : MonoBehaviour, IInteractable
{
    [SerializeField] private TurretController turret;
    [SerializeField] private string _promptText = "Сесть в башню";

    public string PromptText => LocalizationService.Get("prompt.turret.enter");
    public bool IsAvailable => turret != null;

    public void Interact()
    {
        turret.EnterTurret();
    }
}