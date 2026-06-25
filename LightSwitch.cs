using UnityEngine;
using System.Collections;

public class LightSwitch : MonoBehaviour, IInteractable
{
    [Header("Свет")]
    [Tooltip("Все источники света которые включаются")]
    public Light[] lightsToEnable;
    [Tooltip("Объекты которые включаются (лампочки, светящиеся меши)")]
    public GameObject[] objectsToEnable;

    [Header("Анимация")]
    [Tooltip("Transform рычага/кнопки — поворачивается при нажатии")]
    public Transform switchLever;
    public Vector3 leverOnRotation = new Vector3(0f, 0f, 30f);
    public float leverSpeed = 5f;

    [Header("Звук")]
    public AudioClip switchSound;

    private bool _isOn = false;
    private AudioSource _audio;

    public string PromptText => _isOn
    ? LocalizationService.Get("prompt.light.off")
    : LocalizationService.Get("prompt.light.on");
    public bool IsAvailable => true;

    void Awake()
    {
        _audio = GetComponent<AudioSource>();
        if (_audio == null) _audio = gameObject.AddComponent<AudioSource>();

        // Начальное состояние — свет выключен
        foreach (var l in lightsToEnable) if (l) l.enabled = false;
        foreach (var o in objectsToEnable) if (o) o.SetActive(false);
    }

    public void Interact()
    {
        _isOn = !_isOn;

        foreach (var l in lightsToEnable) if (l) l.enabled = _isOn;
        foreach (var o in objectsToEnable) if (o) o.SetActive(_isOn);

        if (switchSound && _audio) _audio.PlayOneShot(switchSound);
        if (switchLever) StartCoroutine(AnimateLever());

        // Сообщаем GameManager
        if (_isOn && GameManager.Instance != null)
            GameManager.Instance.OnLightSwitchUsed();
    }

    IEnumerator AnimateLever()
    {
        Quaternion target = _isOn
            ? Quaternion.Euler(leverOnRotation)
            : Quaternion.identity;

        float elapsed = 0f;
        Quaternion from = switchLever.localRotation;
        while (elapsed < 0.3f)
        {
            switchLever.localRotation = Quaternion.Lerp(from, target, elapsed / 0.3f);
            elapsed += Time.deltaTime;
            yield return null;
        }
        switchLever.localRotation = target;
    }
}
