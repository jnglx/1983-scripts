using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class AutoLoader : MonoBehaviour
{

    public enum AmmoType
    {
        OBPS,       
        HEAT,       
        HE,         
        Empty       
    }

    [System.Serializable]
    public class AmmoSlot
    {
        public AmmoType type = AmmoType.OBPS;
        public GameObject visualObject;   
    }


    [Header("Карусель")]
    [Tooltip("Transform карусели — вращается по Y")]
    public Transform carouselPivot;
    [Tooltip("Количество слотов (у Т-80 — 28, но для джема хватит 6–8)")]
    public int slotCount = 28;
    [Tooltip("Скорость вращения карусели (градусы в секунду)")]
    public float rotationSpeed = 90f;
    [Tooltip("Угол между слотами — рассчитывается автоматически")]
    [HideInInspector] public float slotAngle;

    [Header("Снаряды")]
    public List<AmmoSlot> slots = new List<AmmoSlot>();


    [Header("Заряжание")]
    [Tooltip("Время подачи снаряда из карусели в казённик (сек). У Т-80 — ~7.1 сек")]
    public float loadTime = 7.1f;
    [Tooltip("Звук вращения карусели")]
    public AudioClip carouselSound;
    [Tooltip("Звук досылания снаряда")]
    public AudioClip loadingSound;
    [Tooltip("Звук готовности к выстрелу")]
    public AudioClip readySound;

    [Header("UI")]
    [Tooltip("Текст состояния МЗ — назначь TextMeshPro")]
    public TMPro.TextMeshProUGUI statusText;
    [Tooltip("Текст типа снаряда")]
    public TMPro.TextMeshProUGUI ammoTypeText;


    private int _selectedSlot = 0;
    private bool _isLoaded = false;
    private bool _isLoading = false;
    private AmmoType _loadedAmmo = AmmoType.Empty;

    // Плавное вращение
    private float _currentAngle = 0f;   // текущий угол карусели
    private float _targetAngle = 0f;   // целевой угол (обновляется пока зажато)
    private bool _wasRotating = false; // для остановки звука

    private AudioSource _audio;          // для звуков заряжания/готовности
    private AudioSource _carouselAudio;  // отдельный источник для карусели
    private TurretController _turret;


    public bool IsLoaded => _isLoaded;
    public bool IsLoading => _isLoading;
    public AmmoType LoadedAmmoType => _loadedAmmo;
    public AmmoType SelectedAmmoType => slots != null && slots.Count > 0
        ? slots[_selectedSlot].type
        : AmmoType.Empty;

    
    void Awake()
    {
        _audio = GetComponent<AudioSource>();
        _turret = GetComponent<TurretController>();

        slotAngle = 360f / slotCount;

       
        _carouselAudio = gameObject.AddComponent<AudioSource>();
        _carouselAudio.loop = true;
        _carouselAudio.playOnAwake = false;
        _carouselAudio.spatialBlend = 1f;
        _carouselAudio.volume = 0.8f;

        // Заполняем слоты если список пустой
        if (slots.Count == 0)
        {
            for (int i = 0; i < slotCount; i++)
            {
                slots.Add(new AmmoSlot
                {
                    type = i < slotCount - 2 ? AmmoType.OBPS : AmmoType.Empty
                });
            }
        }

        UpdateUI();
    }

    void Update()
    {
        if (_turret != null && !_turret.IsActive) return;
        if (_isLoading) return; // во время заряжания управление заблокировано

        HandleCarouselInput();
        AnimateCarousel();
    }

    
    [Header("Управление карусолью")]
    [Tooltip("Через сколько секунд удержания переходим в режим плавного вращения")]
    public float holdThreshold = 0.25f;

    private float _holdTimer = 0f;   // сколько держим кнопку
    private bool _holdMode = false; // уже в режиме удержания

    void HandleCarouselInput()
    {
        // МЗ заблокирован если снаряд уже в казённике
        if (_isLoaded)
        {
            // Показываем подсказку только раз чтобы не спамить
            return;
        }

        bool holdE = Input.GetKey(KeyCode.E);
        bool anyHeld = holdE; // МЗ только по часовой
        float dir = 1f;   // +1 = по часовой

        if (anyHeld)
        {
            _holdTimer += Time.deltaTime;

            if (!_holdMode && _holdTimer >= holdThreshold)
            {
                // Переходим в режим плавного вращения
                _holdMode = true;
                if (carouselSound && _carouselAudio && !_carouselAudio.isPlaying)
                {
                    _carouselAudio.clip = carouselSound;
                    _carouselAudio.Play();
                }
            }

            if (_holdMode)
            {
                // Плавное вращение пока зажато
                _targetAngle -= dir * rotationSpeed * Time.deltaTime;

                float normalized = ((-_targetAngle % 360f) + 360f) % 360f;
                int computed = Mathf.RoundToInt(normalized / slotAngle) % slotCount;
                _selectedSlot = Mathf.Clamp(computed, 0, slotCount - 1);
                UpdateUI();
            }
        }
        else
        {
            if (_wasRotating)
            {
                if (_holdMode)
                {
                   
                    float snapped = Mathf.Round(_currentAngle / slotAngle) * slotAngle;
                    _targetAngle = snapped;

                    float normalized = ((-snapped % 360f) + 360f) % 360f;
                    int computed = Mathf.RoundToInt(normalized / slotAngle) % slotCount;
                    _selectedSlot = Mathf.Clamp(computed, 0, slotCount - 1);

                    if (_carouselAudio && _carouselAudio.isPlaying)
                        _carouselAudio.Stop();

                    UpdateUI();
                }

                _holdMode = false;
            }

   
            if (Input.GetKeyDown(KeyCode.E)) StepCarousel(+1);

            _holdTimer = 0f;
        }

        _wasRotating = anyHeld;

        if (Input.GetKeyDown(KeyCode.R))
            TryLoad();
    }

    void StepCarousel(int direction)
    {
        _selectedSlot = (_selectedSlot + direction + slotCount) % slotCount;
        _targetAngle = -_selectedSlot * slotAngle
                        + Mathf.Round(_currentAngle / (360f)) * 360f;
        UpdateUI();

        // Короткий звук для одиночного шага
        if (carouselSound && _carouselAudio)
            _carouselAudio.PlayOneShot(carouselSound, 0.5f);
    }

    void AnimateCarousel()
    {
        if (carouselPivot == null) return;
        _currentAngle = Mathf.MoveTowardsAngle(
            _currentAngle, _targetAngle, rotationSpeed * Time.deltaTime);
        carouselPivot.localRotation = Quaternion.Euler(0f, -_currentAngle, 0f);
    }

    void TryLoad()
    {
        if (_isLoaded)
        {
            SetStatus("Снаряд уже в казённике");
            return;
        }

        AmmoSlot slot = slots[_selectedSlot];
        if (slot.type == AmmoType.Empty)
        {
            SetStatus("Слот пуст");
            return;
        }

        
        StopCarousel();

        StartCoroutine(LoadSequence(slot));
    }

    IEnumerator LoadSequence(AmmoSlot slot)
    {
        _isLoading = true;
        

        if (loadingSound && _audio)
            _audio.PlayOneShot(loadingSound);

      
        if (slot.visualObject)
            slot.visualObject.SetActive(false);

        yield return new WaitForSeconds(loadTime);

        _isLoaded = true;
        _isLoading = false;
        _loadedAmmo = slot.type;
        slot.type = AmmoType.Empty;
        var turret = GetComponent<TurretController>();
        if (turret != null) turret.SetCanFire(true);

        if (readySound && _audio)
            _audio.PlayOneShot(readySound);

        SetStatus($"Готов к выстрелу — {GetAmmoName(_loadedAmmo)} [F]");
        UpdateUI();
        Debug.Log("МЗ Заряжено. МЗ заблокирован до выстрела.");
    }

   
    void StopCarousel()
    {
        // Доворачиваем до ближайшего слота
        float snapped = Mathf.Round(_currentAngle / slotAngle) * slotAngle;
        _targetAngle = snapped;

        float normalized = ((-snapped % 360f) + 360f) % 360f;
        int computed = Mathf.RoundToInt(normalized / slotAngle) % slotCount;
        _selectedSlot = Mathf.Clamp(computed, 0, slotCount - 1);

        // Останавливаем звук
        if (_carouselAudio && _carouselAudio.isPlaying)
            _carouselAudio.Stop();

        // Сбрасываем состояние удержания
        _holdMode = false;
        _holdTimer = 0f;
        _wasRotating = false;

        UpdateUI();
    }

  
    public void OnFired()
    {
        _isLoaded = false;
        _loadedAmmo = AmmoType.Empty;
        SetStatus("Казённик пуст — выбери снаряд и нажми R");
        UpdateUI();
        Debug.Log("МЗ Разблокирован — можно вращать карусель");
    }

   
    void UpdateUI()
    {
        if (slots == null || slots.Count == 0) return;
        _selectedSlot = Mathf.Clamp(_selectedSlot, 0, slots.Count - 1);

        if (ammoTypeText)
        {
            AmmoType current = slots[_selectedSlot].type;
            ammoTypeText.text = current == AmmoType.Empty
                ? "[ пусто ]"
                : GetAmmoName(current);
        }
    }

    void SetStatus(string text)
    {
        if (statusText) statusText.text = text;
        Debug.Log($"МЗ {text}");
    }

    string GetAmmoName(AmmoType type) => type switch
    {
        AmmoType.OBPS => "ОБПС",
        AmmoType.HEAT => "КУМ",
        AmmoType.HE => "ОФС",
        AmmoType.Empty => "пусто",
        _ => "???"
    };

    
}