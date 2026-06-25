using UnityEngine;


public class TurretCameraController : MonoBehaviour
{
    [Header("Прицел")]
    [Tooltip("Пустой объект у окуляра прицела — камера едет сюда при ПКМ")]
    public Transform sightAnchor;
    [Tooltip("Скорость перемещения камеры к прицелу и обратно")]
    public float transitionSpeed = 8f;

    [Header("Осмотр башни")]
    public float freelookSensitivity = 2f;
    [Tooltip("Предел поворота влево/вправо от центра")]
    public float yawLimit = 60f;
    [Tooltip("Предел подъёма/опускания взгляда")]
    public float pitchLimit = 40f;

    [Header("Прицеливание")]
    public float sightSensitivity = 0.4f;
    [Tooltip("Зум колесом мыши — насколько меняется FOV за шаг")]
    public float zoomStep = 2f;
    [Tooltip("Минимальный FOV при зуме (не трогает базовый FOV камеры)")]
    public float fovMin = 5f;
    [Tooltip("Максимальный FOV при зуме — обычно равен базовому FOV камеры")]
    public float fovMax = 25f;

    [Header("Звуки")]
    public AudioClip soundEnterSight;
    public AudioClip soundExitSight;

   
    private Camera _cam;
    private AudioSource _audio;
    private TurretController _turret;

    private bool _inSight = false;
    private float _yaw = 0f;
    private float _pitch = 0f;
    private float _currentFov;

    // Запоминаем стартовые localPosition и localRotation камеры
    private Vector3 _freelookLocalPos;
    private Quaternion _freelookLocalRot;

   
    void Awake()
    {
        _cam = GetComponent<Camera>();
        _audio = GetComponent<AudioSource>();
        if (_audio == null) _audio = gameObject.AddComponent<AudioSource>();
        _turret = GetComponentInParent<TurretController>();

        // Запоминаем исходное положение камеры как позицию осмотра
        _freelookLocalPos = transform.localPosition;
        _freelookLocalRot = transform.localRotation;

        // Стартовый FOV — берём с камеры как есть, не трогаем
        _currentFov = _cam != null ? _cam.fieldOfView : 60f;
        fovMax = _currentFov; // максимум зума = базовый FOV

        // Камера танка выключена по умолчанию —
        // включается только когда игрок садится в башню
        gameObject.SetActive(false);
    }

    void Update()
    {
        if (_turret != null && !_turret.IsActive) return;

        HandleModeSwitch();

        if (_inSight)
        {
            UpdateSight();
            UpdateRangefinder();
        }
        else
            UpdateFreelook();

        MoveCamera();
    }

    
    void HandleModeSwitch()
    {
        if (Input.GetMouseButtonDown(1))
        {
            _inSight = true;
            if (soundEnterSight && _audio) _audio.PlayOneShot(soundEnterSight, 0.7f);
        }

        if (Input.GetMouseButtonUp(1))
        {
            _inSight = false;
            if (soundExitSight && _audio) _audio.PlayOneShot(soundExitSight, 0.7f);
        }
    }


    void MoveCamera()
    {
        if (_inSight && sightAnchor != null)
        {
            // Едем к SightAnchor (мировые координаты)
            transform.position = Vector3.Lerp(
                transform.position,
                sightAnchor.position,
                Time.deltaTime * transitionSpeed);

            transform.rotation = Quaternion.Lerp(
                transform.rotation,
                sightAnchor.rotation,
                Time.deltaTime * transitionSpeed);

            // Плавно уменьшаем FOV до текущего зума
            if (_cam != null)
                _cam.fieldOfView = Mathf.Lerp(
                    _cam.fieldOfView, _currentFov,
                    Time.deltaTime * transitionSpeed);
        }
        else
        {
            // Возвращаемся в позицию осмотра (локальные координаты)
            transform.localPosition = Vector3.Lerp(
                transform.localPosition,
                _freelookLocalPos,
                Time.deltaTime * transitionSpeed);

            // Применяем поворот осмотра
            Quaternion targetRot = _freelookLocalRot *
                Quaternion.Euler(_pitch, _yaw, 0f);
            transform.localRotation = Quaternion.Lerp(
                transform.localRotation,
                targetRot,
                Time.deltaTime * transitionSpeed);

            // Восстанавливаем базовый FOV
            if (_cam != null)
                _cam.fieldOfView = Mathf.Lerp(
                    _cam.fieldOfView, fovMax,
                    Time.deltaTime * transitionSpeed);
        }
    }


    void UpdateFreelook()
    {
        float mouseX = Input.GetAxis("Mouse X") * freelookSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * freelookSensitivity;

        _yaw = Mathf.Clamp(_yaw + mouseX, -yawLimit, yawLimit);
        _pitch = Mathf.Clamp(_pitch - mouseY, -pitchLimit, pitchLimit);
    }

 
    void UpdateSight()
    {
        // Зум только если этот GameObject активен (игрок в башне)
        if (!gameObject.activeInHierarchy) return;

        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (Mathf.Abs(scroll) > 0.01f)
        {
            _currentFov = Mathf.Clamp(
                _currentFov - scroll * zoomStep * 10f,
                fovMin, fovMax);
            // Применяем только к нашей камере — не трогаем другие
            if (_cam != null)
                _cam.fieldOfView = _currentFov;
        }
    }

    
    [Header("Лазерный дальномер")]
    [Tooltip("Кнопка замера дальности")]
    public KeyCode rangefinderKey = KeyCode.Tab;
    [Tooltip("SightHUD для передачи замеренной дальности")]
    public SightHUD sightHUD;
    [Tooltip("Камера Sight — та что реально смотрит на мир (не камера наводчика)")]
    public Camera sightWorldCamera;
    [Tooltip("Максимальная дальность дальномера (м)")]
    public float rangefinderMaxDist = 5000f;

    [Header("Звук дальномера")]
    public AudioClip rangefinderSound;
    public AudioClip rangefinderNoTargetSound;

    void UpdateRangefinder()
    {
        if (!Input.GetKeyDown(rangefinderKey)) return;
        if (!_inSight) return; 

       
        Transform rayOrigin = sightWorldCamera != null
            ? sightWorldCamera.transform
            : transform;

        Ray ray = new Ray(rayOrigin.position, rayOrigin.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, rangefinderMaxDist))
        {
            int measuredRange = Mathf.RoundToInt(hit.distance / 100f) * 100;
            measuredRange = Mathf.Max(measuredRange, 100);

            // Передаём в HUD — дальность выставляется автоматически
            if (sightHUD != null)
                sightHUD.SetRange(measuredRange);

            // Передаём в TurretController для компенсации гравитации
            var turret = GetComponentInParent<TurretController>();
            if (turret != null)
                turret.SetRange(measuredRange);

            Debug.Log($"[Дальномер] Цель: {hit.collider.name} — {hit.distance:F0}м → выставлено {measuredRange}м");

            if (rangefinderSound && _audio)
                _audio.PlayOneShot(rangefinderSound);
        }
        else
        {
            Debug.Log("[Дальномер] Цель не обнаружена");
            if (rangefinderNoTargetSound && _audio)
                _audio.PlayOneShot(rangefinderNoTargetSound);
        }
    }

    public bool IsAiming => _inSight;
}