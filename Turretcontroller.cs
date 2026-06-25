using UnityEngine;
using System.Collections;


public class TurretController : MonoBehaviour
{
    //башня
    [Header("Вращение башни")]
    [Tooltip("Скорость горизонтального вращения башни (град/сек)")]
    public float turretRotationSpeed = 40f;

    //орудие
    
    public Transform gunPivot;
    
    public float gunElevationSpeed = 25f;
    
    public float gunMaxElevation = 14f;
    
    public float gunMaxDepression = 6f;


    [Header("Выстрел")]
    public Transform barrelEnd;
    public GameObject projectilePrefab;     // prefab снаряда
    
    public float muzzleVelocity = 1700f;

    public float x = 0.001f; //это чтобы редачить скорость и настильность
    
    public bool noGravity = false;
    
    public float reloadTime = 4f;

    [Header("Эффекты выстрела")]
    public ParticleSystem muzzleFlash;
    public AudioClip fireSound;
   

    [Header("Партиклы казённика")]
    
    public ParticleSystem breechSmokeFX;

    [Header("Отдача орудия")]
    
    public float recoilDistance = 0.15f;
    
    public float recoilReturnSpeed = 4f;
    
    public float recoilMultiplier = 1f; // отдача

    [Header("Тряска камеры при выстреле")]
   
    public float cameraShakeStrength = 0.08f;
 
    public float cameraShakeDuration = 0.35f;

    [Header("Баллистика")]

    public bool compensateGravity = true;

    [Header("Положение орудия для заряжания")]
 
    public float loadingGunAngle = 3.5f;
    
    public bool forceLoadingAngle = true;

    
    [Header("Прицел")]
    public Camera sightCamera;             
    public Camera playerCamera;            
    public float sightFov = 8f;            
    public GameObject sightOverlayUI;      

    
    [Header("Вход и выход из башни")]
    public Transform exitPoint;            // куда игрока выбросить при выходе
    public FPSController fpsController;    // ссылка на контроллер игрока

    
    private bool _isActive = false;
    private bool _canFire = false;

    public void SetCanFire(bool value) => _canFire = value;

    // "АЗ!" *БЖУУУУХХХХ* "ВЫСТРЕЕЕЕЕЕЕЛ!!!!!"
    [Header("Автомат заряжания")]
    
    public AutoLoader autoLoader;

    
    public bool IsActive => _isActive;
    private float _currentGunX = 0f;    // текущий угол орудия по X
    private float _recoilOffset = 0f;
    private float _gunRecoilOffset = 0f;  // физический откат ствола по Z
    private Vector3 _barrelParentOrigin = Vector3.zero; // исходная localPos ствола
    private bool _isShaking = false;
    private AudioSource _audio;

    
    void Awake()
    {
        Debug.Log($"Muzzle = {muzzleFlash}");
        Debug.Log($"Breech = {breechSmokeFX}");

        _audio = GetComponent<AudioSource>();
        if (_audio == null) _audio = gameObject.AddComponent<AudioSource>();
        _audio.spatialBlend = 0f;

        // По умолчанию прицел выключен
        if (sightCamera) sightCamera.gameObject.SetActive(false);
        if (sightOverlayUI) sightOverlayUI.SetActive(false);

        // Запоминаем исходную позицию ствола до любых сдвигов
        if (barrelEnd != null && barrelEnd.parent != null)
            _barrelParentOrigin = barrelEnd.parent.localPosition;
    }

    void Update()
    {
        if (!_isActive) return;

        HandleTurretRotation();
        HandleGunElevation();
        HandleFire();
        ApplyRecoilRecovery();

        // Выход из башни — Пробел
        if (Input.GetKeyDown(KeyCode.Space))
            ExitTurret();
    }

    //башня
    void HandleTurretRotation()
    {
        float h = Input.GetAxis("Horizontal"); // A = -1, D = +1
        transform.Rotate(Vector3.up, h * turretRotationSpeed * Time.deltaTime, Space.World);
    }

    // орудие
    void HandleGunElevation()
    {
        if (gunPivot == null) return;

        float v = -Input.GetAxis("Vertical"); // W = вверх, S = вниз
        _currentGunX = Mathf.Clamp(_currentGunX + v * gunElevationSpeed * Time.deltaTime,
                                    -gunMaxElevation, gunMaxDepression);

        gunPivot.localRotation = Quaternion.Euler(_currentGunX + _recoilOffset, 0f, 0f);
    }

    // ВЫСТРЕЕЕЕЛ!!!
    void HandleFire()
    {
        if (!_canFire) return;
        if (!Input.GetKeyDown(KeyCode.F)) return;

        // Проверяем что снаряд заряжен
        if (autoLoader != null && !autoLoader.IsLoaded)
        {
            
            return;
        }

        StartCoroutine(FireSequence());
    }

    IEnumerator FireSequence()
    {
        _canFire = false;

        float mult = 1f;
        if (autoLoader != null)
        {
            mult = autoLoader.LoadedAmmoType switch
            {
                AutoLoader.AmmoType.OBPS => 1.0f,
                AutoLoader.AmmoType.HEAT => 0.8f,
                AutoLoader.AmmoType.HE => 1.3f,
                _ => 1.0f
            };
        }

        if (fireSound)
            _audio.PlayOneShot(fireSound);

        if (muzzleFlash)
            muzzleFlash.Play();

        if (breechSmokeFX)
            breechSmokeFX.Play();

        _gunRecoilOffset = recoilDistance * mult;

        if (!_isShaking)
            StartCoroutine(ShakeCamera(cameraShakeDuration, cameraShakeStrength * mult));

        SpawnProjectile();

        if (autoLoader != null)
            autoLoader.OnFired();

        yield return new WaitForSeconds(reloadTime);

        _canFire = true;
    }

    IEnumerator ShakeCamera(float duration, float strength)
    {
        _isShaking = true;
        float elapsed = 0f;

        var camCtrl = GetComponent<TurretCameraController>();
        Transform camTransform = camCtrl != null
            ? camCtrl.transform
            : (sightCamera != null ? sightCamera.transform : null);

        if (camTransform == null) { _isShaking = false; yield break; }

        Quaternion originalLocalRot = camTransform.localRotation;

        while (elapsed < duration)
        {
            float fade = 1f - (elapsed / duration); 
            float pitch = Random.Range(-1f, 1f) * strength * fade * 3f; 
            float yaw = Random.Range(-1f, 1f) * strength * fade * 1.5f;
            float roll = Random.Range(-1f, 1f) * strength * fade * 1f;

            camTransform.localRotation = originalLocalRot *
                Quaternion.Euler(pitch, yaw, roll);

            elapsed += Time.deltaTime;
            yield return null;
        }

        camTransform.localRotation = originalLocalRot;
        _isShaking = false;
    }

    void SpawnProjectile()
    {
        if (projectilePrefab == null || barrelEnd == null) return;

       
        Vector3 fireDirection = barrelEnd.forward; 

        Camera sightCam = sightCamera;
        if (sightCam != null)
        {
            Ray aimRay = new Ray(sightCam.transform.position, sightCam.transform.forward);
            float maxDist = _sightRange > 0 ? _sightRange * 1.5f : 5000f;

            if (Physics.Raycast(aimRay, out RaycastHit hit, maxDist))
            {
                fireDirection = (hit.point - barrelEnd.position).normalized;
                
            }
            else
            {
                fireDirection = aimRay.direction;
                
            }
        }
        
        Debug.DrawRay(barrelEnd.position, fireDirection * 50f, Color.red, 3f); // чтобы понимать правильно ли повёрнут FP

        GameObject proj = Instantiate(projectilePrefab, barrelEnd.position,
            Quaternion.LookRotation(fireDirection));

        var rb = proj.GetComponent<Rigidbody>();
        if (rb != null)
        {
            if (noGravity) rb.useGravity = false;
            rb.linearVelocity = fireDirection * muzzleVelocity / x;
        }
    }


    
    private float _sightRange = 0f;

    
    public void SetRange(float rangeMeters)
    {
        _sightRange = rangeMeters;

        if (!compensateGravity || gunPivot == null) return;

        // балистику слышали? я придумал
        
        // tan(2θ) = g*R / v^2 получаем θ = 0.5 * arctan(g*R / v^2)
       
        float g = Mathf.Abs(Physics.gravity.y);
        float v = muzzleVelocity;
        float R = rangeMeters;
        float angle = 0.5f * Mathf.Atan2(g * R, v * v) * Mathf.Rad2Deg;

        
        _gravityCompensation = -angle;
    }

    private float _gravityCompensation = 0f;

   
    [Header("Плавность орудия")]
    public float gunAngleSpeed = 5f;

    private float _smoothedGunX = 0f;

    void ApplyRecoilRecovery()
    {
       
        float targetGunX = _currentGunX + _gravityCompensation;
        if (forceLoadingAngle && autoLoader != null && autoLoader.IsLoading)
            targetGunX = loadingGunAngle;

      
        _smoothedGunX = Mathf.Lerp(_smoothedGunX, targetGunX,
            Time.deltaTime * gunAngleSpeed);

        _gunRecoilOffset = Mathf.Lerp(_gunRecoilOffset, 0f, Time.deltaTime * recoilReturnSpeed);

        if (gunPivot != null)
            gunPivot.localRotation = Quaternion.Euler(
                _smoothedGunX + _recoilOffset, 0f, 0f);

        
        if (barrelEnd != null && barrelEnd.parent != null)
        {
            Vector3 recoiledPos = _barrelParentOrigin;
            recoiledPos.z -= _gunRecoilOffset;
            barrelEnd.parent.localPosition = recoiledPos;
        }
    }

    [Header("Модель игрока")]
   
    public GameObject playerVisuals;
  
    public void EnterTurret()
    {
        if (_isActive) return;
        _isActive = true;

       
        _recoilOffset = 0f;
        _gunRecoilOffset = 0f;
        if (gunPivot != null)
            gunPivot.localRotation = Quaternion.Euler(_currentGunX, 0f, 0f);
        if (barrelEnd != null && barrelEnd.parent != null)
            barrelEnd.parent.localPosition = _barrelParentOrigin;

        // Скрываем модель игрока
        if (playerVisuals) playerVisuals.SetActive(false);

        // Блокируем FPS контроллер
        if (fpsController != null)
        {
            fpsController.SetMovementLocked(true);
            fpsController.SetLookLocked(true);
            if (playerCamera) playerCamera.gameObject.SetActive(false);
        }

      
        if (sightCamera)
        {
            sightCamera.gameObject.SetActive(true);
            // сколько матов в этом коде? Дохуя? Мало!
            var camCtrl = sightCamera.GetComponentInParent<TurretCameraController>();
            if (camCtrl == null)
                camCtrl = GetComponentInChildren<TurretCameraController>(true);
            if (camCtrl != null)
                camCtrl.gameObject.SetActive(true);
        }
        if (sightOverlayUI) sightOverlayUI.SetActive(true);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void ExitTurret()
    {
        if (!_isActive) return;
        _isActive = false;

        if (playerVisuals) playerVisuals.SetActive(true);

        if (fpsController != null)
        {
            if (exitPoint != null)
                fpsController.transform.position = exitPoint.position;

            fpsController.SetMovementLocked(false);
            fpsController.SetLookLocked(false);
            if (playerCamera) playerCamera.gameObject.SetActive(true);
        }

        if (sightCamera)
        {
            sightCamera.gameObject.SetActive(false);
            var camCtrl = sightCamera.GetComponentInParent<TurretCameraController>();
            if (camCtrl == null)
                camCtrl = GetComponentInChildren<TurretCameraController>(true);
            if (camCtrl != null)
                camCtrl.gameObject.SetActive(false);
        }
        if (sightOverlayUI) sightOverlayUI.SetActive(false);
        
    }
}