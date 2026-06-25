using UnityEngine;
using System.Collections;

public class AnomalyDoor : MonoBehaviour, IInteractable
{
    [Header("Анимация")]
    public Transform doorPivot;
    public float openAngle = 90f;
    public float openSpeed = 3f;

    [Header("Звук")]
    public AudioClip doorSound;
    [Tooltip("Задержка звука относительно открытия двери (сек)")]
    public float soundDelay = 1.8f;

    private bool _isOpen = false;
    private AudioSource _audio;

    public string PromptText => LocalizationService.Get("prompt.door.open");
    public bool IsAvailable => !_isOpen;

    private Quaternion _initialRotation;

    void Awake()
    {
        _audio = GetComponent<AudioSource>();
        if (_audio == null) _audio = gameObject.AddComponent<AudioSource>();
        _initialRotation = doorPivot.localRotation; 
    }

    public void Interact()
    {
        if (_isOpen) return;
        _isOpen = true;
        StartCoroutine(OpenSequence());
    }

    IEnumerator OpenSequence()
    {
        // Дверь открывается сразу
        StartCoroutine(RotateDoor());

        // Звук — с задержкой
        yield return new WaitForSeconds(soundDelay);
        if (doorSound && _audio)
            _audio.PlayOneShot(doorSound);
    }

    IEnumerator RotateDoor()
    {
        Quaternion from = doorPivot.localRotation;
        Quaternion to = _initialRotation * Quaternion.Euler(0f, openAngle, 0f); // относительно начального
        float elapsed = 0f;
        float duration = 1f / openSpeed;

        while (elapsed < duration)
        {
            doorPivot.localRotation = Quaternion.Lerp(from, to, elapsed / duration);
            elapsed += Time.deltaTime;
            yield return null;
        }

        doorPivot.localRotation = to;
    }
}