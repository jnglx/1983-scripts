using UnityEngine;
using TMPro;


public class InteractionSystem : MonoBehaviour
{
    [Header("Raycast")]
    [SerializeField] private float interactRange = 2.5f;
    [SerializeField] private LayerMask interactLayer;

    [Header("UI")]
    [SerializeField] private GameObject promptUI;       
    [SerializeField] private TextMeshProUGUI promptText;

    private IInteractable _current;

    void Update()
    {
        DetectInteractable();

        if (_current != null && Input.GetKeyDown(KeyCode.E))
        {
            _current.Interact();
        }
    }

    void DetectInteractable()
    {
        Ray ray = new Ray(transform.position, transform.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, interactRange, interactLayer))
        {
            var interactable = hit.collider.GetComponent<IInteractable>();

            if (interactable != null && interactable.IsAvailable)
            {
                if (_current != interactable)
                {
                    _current = interactable;
                    ShowPrompt(interactable.PromptText);
                }
                return;
            }
        }

      
        if (_current != null)
        {
            _current = null;
            HidePrompt();
        }
    }

    void ShowPrompt(string text)
    {
        promptText.text = $"[E] {text}";
        promptUI.SetActive(true);
    }

    void HidePrompt()
    {
        promptUI.SetActive(false);
    }
}


public interface IInteractable
{
    string PromptText { get; }
    bool IsAvailable { get; }
    void Interact();
}