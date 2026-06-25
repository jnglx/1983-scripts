using UnityEngine;
using System.Collections;

public class AnomalyWindow : MonoBehaviour
{
    [Header("Gaze")]
    [Tooltip("Сколько секунд смотреть на окно чтобы сработало")] //ахуенный инструмент, добавляли бы эту хуйню в каждый ассет и я был бы счастлив
    public float gazeTime = 2f;
    [Tooltip("Камера игрока")]
    public Camera playerCamera;

    [Header("Анимация")]
    public Transform windowPivot;
    [Tooltip("Окно открывается внутрь — аномалия")]
    public float openAngle = -90f;
    public float openSpeed = 2f;

    [Header("Звук")]
    public AudioClip windowSound;

    private float _gazeTimer = 0f;
    private bool _triggered = false;
    private AudioSource _audio;

    void Awake()
    {
        _audio = GetComponent<AudioSource>();
        if (_audio == null) _audio = gameObject.AddComponent<AudioSource>();
    }

    void Update()
    {
        if (_triggered) return;
        if (playerCamera == null) return;

        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, 5f) && hit.transform == transform)
        {
            _gazeTimer += Time.deltaTime;

            if (_gazeTimer >= gazeTime)
            {
                _triggered = true;
                StartCoroutine(WindowSequence());
            }
        }
        else
        {
            _gazeTimer = 0f;
        }
    }

    IEnumerator WindowSequence()
    {
       
        if (windowSound && _audio)
            _audio.PlayOneShot(windowSound);

      
        Quaternion from = windowPivot.localRotation;
        Quaternion to = Quaternion.Euler(0f, openAngle, 0f);
        float elapsed = 0f;
        float duration = 1f / openSpeed;

        while (elapsed < duration)
        {
            windowPivot.localRotation = Quaternion.Lerp(from, to, elapsed / duration);
            elapsed += Time.deltaTime;
            yield return null;
        }

        windowPivot.localRotation = to;

        
        yield return new WaitForSeconds(1f);

      
        if (GameManager.Instance != null)
            GameManager.Instance.OnWindowLookedBack();
    }
}