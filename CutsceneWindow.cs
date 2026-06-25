using UnityEngine;
using System.Collections;
using UnityEngine.Rendering;

public class CutsceneWindow : MonoBehaviour
{
    [Header("Камера")]
    public Transform playerCamera;

    [Header("Цель")]
    [Tooltip("Пустой Transform смотрящий на окно")]
    public Transform windowLookTarget;

    [Tooltip("Скорость поворота камеры")]
    public float lookSpeed = 2f;

    [Tooltip("Сколько секунд смотрим на окно перед переходом")]
    public float gazeHoldTime = 2f;

    [Header("Эффект")]
    public Volume fxVolume;

    private FPSController _fps;

    void Awake()
    {
        _fps = FindObjectOfType<FPSController>(); //ладно, похуй
    }

    public void Play()
    {
        StartCoroutine(CutsceneSequence());
    }

    IEnumerator CutsceneSequence()
    {
        // Блокируем игрока
        if (_fps != null)
        {
            _fps.SetMovementLocked(true);
            _fps.SetLookLocked(true);
        }

        // Плавно поворачиваем камеру на окно
        Quaternion startRot = playerCamera.rotation;
        Quaternion targetRot = windowLookTarget.rotation;
        float elapsed = 0f;
        float turnDuration = 1f / lookSpeed;

        while (elapsed < turnDuration)
        {
            playerCamera.rotation = Quaternion.Lerp(startRot, targetRot, elapsed / turnDuration);
            elapsed += Time.deltaTime;
            yield return null;
        }

        playerCamera.rotation = targetRot;

        // Смотрим на окно
        yield return new WaitForSeconds(gazeHoldTime);

        
    }
}