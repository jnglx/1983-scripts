using UnityEngine;
public class FinalLightSwitch : MonoBehaviour, IInteractable
{
    [Header("Свет")]
    public Light[] lightsToDisable;

    [Header("Звук")]
    public AudioClip switchSound;

    private bool _used = false;
    private AudioSource _audio;

    public string PromptText => LocalizationService.Get("prompt.finalswitch");
    public bool IsAvailable => !_used;

    void Awake()
    {
        _audio = GetComponent<AudioSource>();
        if (_audio == null) _audio = gameObject.AddComponent<AudioSource>();
    }

    public void Interact()
    {
        if (_used) return;
        _used = true;

        foreach (var l in lightsToDisable) if (l) l.enabled = false;
        if (switchSound && _audio) _audio.PlayOneShot(switchSound);

        if (GameManager.Instance != null)
            GameManager.Instance.OnFinalLightSwitch();
    }
}
