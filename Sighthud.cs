using UnityEngine;
using UnityEngine.UI;
using TMPro;


public class SightHUD : MonoBehaviour
{
    [Header("Текст снаряда")]
    [Tooltip("TMP снизу слева — короткое название типа снаряда")]
    public TextMeshProUGUI ammoNameBottom;
    [Tooltip("TMP справа сверху под вертикальной сеткой")]
    public TextMeshProUGUI ammoNameSide;

    [Header("Дальность")]
    public TextMeshProUGUI rangeText;
    [Tooltip("Шаг изменения дальности (метры)")]
    public int rangeStep = 100;
    [Tooltip("Минимальная дальность")]
    public int rangeMin = 100;
    [Tooltip("Максимальная дальность")]
    public int rangeMax = 4000;

    [Header("Индикатор заряженности")]
    [Tooltip("Image кружка — меняет цвет")]
    public Image readyIndicator;
    public Color colorReady = new Color(0f, 1f, 0f);   // зелёный — заряжено
    public Color colorLoading = new Color(1f, 0.6f, 0f);   // оранжевый — заряжается
    public Color colorEmpty = new Color(0.3f, 0.3f, 0.3f); // серый — пусто

    [Header("Источники данных")]
    public AutoLoader autoLoader;
    public TurretController turret;


    private int _currentRange = 0; 


    void Start()
    {
        UpdateRangeUI();
        UpdateAmmoUI(AutoLoader.AmmoType.Empty);
        SetIndicator(colorEmpty);

        // Применяем стартовую дальность
        if (turret != null)
            turret.SetRange(_currentRange);
    }

    void Update()
    {
        if (autoLoader == null) return;

        // Обновляем индикатор
        if (autoLoader.IsLoading)
            SetIndicator(colorLoading);
        else if (autoLoader.IsLoaded)
            SetIndicator(colorReady);
        else
            SetIndicator(colorEmpty);

        // Обновляем название снаряда
        UpdateAmmoUI(autoLoader.IsLoaded
            ? autoLoader.LoadedAmmoType
            : autoLoader.SelectedAmmoType);

      
        if (Input.GetKeyDown(KeyCode.LeftBracket)) ChangeRange(-rangeStep);  // [  меньше
        if (Input.GetKeyDown(KeyCode.RightBracket)) ChangeRange(+rangeStep);  // ]  больше
    }

    
    void ChangeRange(int delta)
    {
        _currentRange = Mathf.Clamp(_currentRange + delta, rangeMin, rangeMax);
        UpdateRangeUI();

       
        if (turret != null)
            turret.SetRange(_currentRange);
    }

    void UpdateRangeUI()
    {
        if (rangeText)
            rangeText.text = _currentRange.ToString();
    }

  
    void UpdateAmmoUI(AutoLoader.AmmoType type)
    {
        string shortName = GetShortName(type);

        if (ammoNameBottom) ammoNameBottom.text = shortName;
        if (ammoNameSide) ammoNameSide.text = shortName;
    }

    string GetShortName(AutoLoader.AmmoType type) => type switch
    {
        AutoLoader.AmmoType.OBPS => "Б",   // ОБПС
        AutoLoader.AmmoType.HEAT => "К",   // КМС
        AutoLoader.AmmoType.HE => "О",   // ОФС
        _ => "--"
    };

   
    void SetIndicator(Color color)
    {
        if (readyIndicator) readyIndicator.color = color;
    }

   
    public int CurrentRange => _currentRange;

    public void SetRange(int range)
    {
        _currentRange = Mathf.Clamp(range, rangeMin, rangeMax);
        UpdateRangeUI();
        if (turret != null) turret.SetRange(_currentRange);
    }
}