using UnityEngine;
using System.Collections;

public class WindowTrigger : MonoBehaviour, IInteractable
{
    [Tooltip("«адержка перед запуском перехода (сек)")]
    public float gazeTime = 2.5f;

    [Header("Ёффект погружени€")]
    public UnityEngine.Rendering.Volume dofVolume;
    public float dofFadeSpeed = 1.5f;

    [Header("–ежим")]
    [Tooltip("≈сли true Ч возвращает в реальность, если false Ч уходит в детский мир")]
    public bool isReturnWindow = false;

    private bool _triggered = false;
    private Camera _playerCamera;

    public string PromptText => LocalizationService.Get("prompt.window");
    public bool IsAvailable => !_triggered;

    void Awake()
    {
        _playerCamera = Camera.main;
    }

    public void Interact()
    {
        if (_triggered) return;
        _triggered = true;
        StartCoroutine(GazeSequence());
    }

    IEnumerator GazeSequence()
    {
        float elapsed = 0f;
        while (elapsed < gazeTime)
        {
            if (dofVolume != null)
                dofVolume.weight = Mathf.Lerp(0f, 1f, elapsed / gazeTime);
            elapsed += Time.deltaTime;
            yield return null;
        }

        if (isReturnWindow)
            GameManager.Instance?.OnWindowLookedBack();
       
    }
}