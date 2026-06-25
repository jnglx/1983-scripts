using UnityEngine;

public class Blueprint : MonoBehaviour, IInteractable
{
    [Header("UI чертежа")]
    [Tooltip("Canvas с изображением чертежа Ч включаетс€ при просмотре")]
    public GameObject blueprintUI;
    [Tooltip(" лавиша закрыти€ чертежа")]
    public KeyCode closeKey = KeyCode.E;

    [Header("Ѕлокировка игрока")]
    public FPSController fpsController;

    private bool _isViewing = false;
    private bool _hasViewed = false;

    public string PromptText => LocalizationService.Get("prompt.blueprint");
    public bool IsAvailable => !_isViewing;

    void Update()
    {
        if (_isViewing && Input.GetKeyDown(closeKey))
            CloseBlueprint();
    }

    public void Interact()
    {
        _isViewing = true;
        if (blueprintUI) blueprintUI.SetActive(true);

        if (fpsController != null)
        {
            fpsController.SetMovementLocked(true);
            fpsController.SetLookLocked(true);
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // —ообщаем GameManager только первый раз
        if (!_hasViewed)
        {
            _hasViewed = true;
            if (GameManager.Instance != null)
                GameManager.Instance.OnBlueprintViewed();
        }
    }

    void CloseBlueprint()
    {
        _isViewing = false;
        if (blueprintUI) blueprintUI.SetActive(false);

        if (fpsController != null)
        {
            fpsController.SetMovementLocked(false);
            fpsController.SetLookLocked(false);
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}
