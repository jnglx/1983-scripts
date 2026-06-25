using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Rendering;
using TMPro;


public class SettingsManager : MonoBehaviour
{

    [Header("Панели вкладок")]
    public GameObject panelGraphics;
    public GameObject panelGameplay;
    public GameObject panelAudio;
    public GameObject panelOther;

    [Header("Audio Mixer")]
    public UnityEngine.Audio.AudioMixer audioMixer;


    [Header("Графика — качество")]
    public TextMeshProUGUI qualityValueText;
    private string[] _qualityLevels = { "High", "Medium", "Low" };
    private int _qualityIndex = 1;

    [Header("Графика — разрешение")]
    public TextMeshProUGUI resolutionValueText;
    private Resolution[] _resolutions;
    private int _resolutionIndex;

    [Header("Графика — полноэкранный режим")]
    public TextMeshProUGUI fullscreenValueText;
    private string[] _fullscreenModes = { "Оконный", "Без рамки", "Полный экран" };
    private int _fullscreenIndex = 2;

    [Header("Графика — VSync")]
    public TextMeshProUGUI vsyncValueText;
    private string[] _vsyncModes = { "Выкл", "Вкл" };
    private int _vsyncIndex = 1;

    [Header("Графика — HDRP Volume (опционально)")]
    public Volume globalVolume; 


    [Header("Геймплей — чувствительность")]
    public Slider sensitivitySlider;
    public TextMeshProUGUI sensitivityValueText;

    [Header("Геймплей — инверсия Y")]
    public TextMeshProUGUI invertYValueText;
    private string[] _invertYOptions = { "Выкл", "Вкл" };
    private int _invertYIndex = 0;

    [Header("Звук")]
    public Slider masterVolumeSlider;
    public TextMeshProUGUI masterVolumeText;
    public Slider musicVolumeSlider;
    public TextMeshProUGUI musicVolumeText;
    public Slider sfxVolumeSlider;
    public TextMeshProUGUI sfxVolumeText;

  
    [Header("Остальное — язык")]
    public TextMeshProUGUI languageValueText;
    private string[] _languages = { "Русский", "English" };
    private int _languageIndex = 0;

    const string K_QUALITY = "Quality";
    const string K_RESOLUTION = "Resolution";
    const string K_FULLSCREEN = "Fullscreen";
    const string K_VSYNC = "VSync";
    const string K_SENS = "Sensitivity";
    const string K_INVERTY = "InvertY";
    const string K_VOL_MASTER = "VolMaster";
    const string K_VOL_MUSIC = "VolMusic";
    const string K_VOL_SFX = "VolSFX";
    const string K_LANGUAGE = "Language";


    void Start()
    {
        // Собираем доступные разрешения
        _resolutions = Screen.resolutions;

        LoadAll();
        ApplyAll();
        UpdateAllUI();
        ShowTab(0);
    }

   
    public void ShowTab(int index)
    {
        panelGraphics.SetActive(index == 0);
        panelGameplay.SetActive(index == 1);
        panelAudio.SetActive(index == 2);
        panelOther.SetActive(index == 3);
    }

  
    void Cycle(ref int index, int length, int direction)
    {
        index = (index + direction + length) % length;
    }

    

    public void OnQualityLeft() { Cycle(ref _qualityIndex, _qualityLevels.Length, -1); ApplyQuality(); UpdateGraphicsUI(); }
    public void OnQualityRight() { Cycle(ref _qualityIndex, _qualityLevels.Length, +1); ApplyQuality(); UpdateGraphicsUI(); }

    public void OnResolutionLeft() { Cycle(ref _resolutionIndex, _resolutions.Length, -1); ApplyResolution(); UpdateGraphicsUI(); }
    public void OnResolutionRight() { Cycle(ref _resolutionIndex, _resolutions.Length, +1); ApplyResolution(); UpdateGraphicsUI(); }

    public void OnFullscreenLeft() { Cycle(ref _fullscreenIndex, _fullscreenModes.Length, -1); ApplyFullscreen(); UpdateGraphicsUI(); }
    public void OnFullscreenRight() { Cycle(ref _fullscreenIndex, _fullscreenModes.Length, +1); ApplyFullscreen(); UpdateGraphicsUI(); }

    public void OnVSyncLeft() { Cycle(ref _vsyncIndex, _vsyncModes.Length, -1); ApplyVSync(); UpdateGraphicsUI(); }
    public void OnVSyncRight() { Cycle(ref _vsyncIndex, _vsyncModes.Length, +1); ApplyVSync(); UpdateGraphicsUI(); }

    void ApplyQuality()
    {
        QualitySettings.SetQualityLevel(_qualityIndex, true);

        // Дальность прорисовки по уровню
        float[] lodBias = { 0.5f, 1f, 2f };
        float[] shadowDistance = { 50f, 150f, 300f };

        QualitySettings.lodBias = lodBias[_qualityIndex];
        QualitySettings.shadowDistance = shadowDistance[_qualityIndex];
    }

    void ApplyResolution()
    {
        if (_resolutions == null || _resolutions.Length == 0) return;
        Resolution r = _resolutions[_resolutionIndex];
        Screen.SetResolution(r.width, r.height, Screen.fullScreenMode);
    }

    void ApplyFullscreen()
    {
        FullScreenMode[] modes = {
            FullScreenMode.Windowed,
            FullScreenMode.FullScreenWindow,
            FullScreenMode.ExclusiveFullScreen
        };
        Screen.fullScreenMode = modes[_fullscreenIndex];
    }

    void ApplyVSync()
    {
        QualitySettings.vSyncCount = _vsyncIndex; // 0 = off, 1 = on
    }

    void UpdateGraphicsUI()
    {
        if (qualityValueText) qualityValueText.text = _qualityLevels[_qualityIndex];
        if (fullscreenValueText) fullscreenValueText.text = _fullscreenModes[_fullscreenIndex];
        if (vsyncValueText) vsyncValueText.text = _vsyncModes[_vsyncIndex];

        if (resolutionValueText && _resolutions != null && _resolutions.Length > 0)
        {
            Resolution r = _resolutions[_resolutionIndex];
            resolutionValueText.text = $"{r.width} × {r.height}";
        }
    }

   

    public void OnSensitivityChanged(float value)
    {
        if (sensitivityValueText) sensitivityValueText.text = value.ToString("F1");
    }

    public void OnInvertYLeft() { Cycle(ref _invertYIndex, _invertYOptions.Length, -1); UpdateGameplayUI(); }
    public void OnInvertYRight() { Cycle(ref _invertYIndex, _invertYOptions.Length, +1); UpdateGameplayUI(); }

    void UpdateGameplayUI()
    {
        if (invertYValueText) invertYValueText.text = _invertYOptions[_invertYIndex];
        if (sensitivityValueText && sensitivitySlider)
            sensitivityValueText.text = sensitivitySlider.value.ToString("F1");
    }



    public void OnMasterVolumeChanged(float v)
    {
        
        float db = v > 0.001f ? Mathf.Log10(v) * 20f : -80f;
        audioMixer.SetFloat("MasterVolume", db);
        if (masterVolumeText) masterVolumeText.text = Mathf.RoundToInt(v * 100) + "%";
    }

    public void OnMusicVolumeChanged(float v)
    {
        float db = v > 0.001f ? Mathf.Log10(v) * 20f : -80f;
        audioMixer.SetFloat("MusicVolume", db);
        if (musicVolumeText) musicVolumeText.text = Mathf.RoundToInt(v * 100) + "%";
    }

    public void OnSFXVolumeChanged(float v)
    {
        float db = v > 0.001f ? Mathf.Log10(v) * 20f : -80f;
        audioMixer.SetFloat("SFXVolume", db);
        if (sfxVolumeText) sfxVolumeText.text = Mathf.RoundToInt(v * 100) + "%";
    }



    public void OnLanguageLeft()
    {
        _languageIndex = (_languageIndex - 1 + _languages.Length) % _languages.Length;
        LocalizationService.SetLanguage(LocalizationService.SupportedLanguages[_languageIndex]);
        UpdateOtherUI();
    }

    public void OnLanguageRight()
    {
        _languageIndex = (_languageIndex + 1) % _languages.Length;
        LocalizationService.SetLanguage(LocalizationService.SupportedLanguages[_languageIndex]);
        UpdateOtherUI();
    }

    void UpdateOtherUI()
    {
        if (languageValueText) languageValueText.text = _languages[_languageIndex];
    }



    public void SaveAll()
    {
        PlayerPrefs.SetInt(K_QUALITY, _qualityIndex);
        PlayerPrefs.SetInt(K_RESOLUTION, _resolutionIndex);
        PlayerPrefs.SetInt(K_FULLSCREEN, _fullscreenIndex);
        PlayerPrefs.SetInt(K_VSYNC, _vsyncIndex);
        PlayerPrefs.SetFloat(K_SENS, sensitivitySlider ? sensitivitySlider.value : 2f);
        PlayerPrefs.SetInt(K_INVERTY, _invertYIndex);
        PlayerPrefs.SetFloat(K_VOL_MASTER, masterVolumeSlider ? masterVolumeSlider.value : 1f);
        PlayerPrefs.SetFloat(K_VOL_MUSIC, musicVolumeSlider ? musicVolumeSlider.value : 1f);
        PlayerPrefs.SetFloat(K_VOL_SFX, sfxVolumeSlider ? sfxVolumeSlider.value : 1f);
        PlayerPrefs.SetInt(K_LANGUAGE, _languageIndex);
        PlayerPrefs.Save();
    }

    void LoadAll()
    {
        _qualityIndex = PlayerPrefs.GetInt(K_QUALITY, 1);
        _resolutionIndex = PlayerPrefs.GetInt(K_RESOLUTION, GetDefaultResolutionIndex());
        _fullscreenIndex = PlayerPrefs.GetInt(K_FULLSCREEN, 2);
        _vsyncIndex = PlayerPrefs.GetInt(K_VSYNC, 1);
        _invertYIndex = PlayerPrefs.GetInt(K_INVERTY, 0);
        _languageIndex = PlayerPrefs.GetInt(K_LANGUAGE, 0);

        if (sensitivitySlider) sensitivitySlider.value = PlayerPrefs.GetFloat(K_SENS, 2f);
        if (masterVolumeSlider) masterVolumeSlider.value = PlayerPrefs.GetFloat(K_VOL_MASTER, 1f);
        if (musicVolumeSlider) musicVolumeSlider.value = PlayerPrefs.GetFloat(K_VOL_MUSIC, 1f);
        if (sfxVolumeSlider) sfxVolumeSlider.value = PlayerPrefs.GetFloat(K_VOL_SFX, 1f);
    }

    void ApplyAll()
    {
        ApplyQuality();
        ApplyResolution();
        ApplyFullscreen();
        ApplyVSync();
        if (masterVolumeSlider) OnMasterVolumeChanged(masterVolumeSlider.value);
        if (musicVolumeSlider) OnMusicVolumeChanged(musicVolumeSlider.value);
        if (sfxVolumeSlider) OnSFXVolumeChanged(sfxVolumeSlider.value);
    }

    void UpdateAllUI()
    {
        UpdateGraphicsUI();
        UpdateGameplayUI();
        UpdateOtherUI();
        if (masterVolumeText && masterVolumeSlider)
            masterVolumeText.text = Mathf.RoundToInt(masterVolumeSlider.value * 100) + "%";
        if (musicVolumeText && musicVolumeSlider)
            musicVolumeText.text = Mathf.RoundToInt(musicVolumeSlider.value * 100) + "%";
        if (sfxVolumeText && sfxVolumeSlider)
            sfxVolumeText.text = Mathf.RoundToInt(sfxVolumeSlider.value * 100) + "%";
    }

    int GetDefaultResolutionIndex()
    {
        if (_resolutions == null) return 0;
        for (int i = 0; i < _resolutions.Length; i++)
        {
            if (_resolutions[i].width == Screen.currentResolution.width &&
                _resolutions[i].height == Screen.currentResolution.height)
                return i;
        }
        return _resolutions.Length - 1;
    }

    // Вызывай при закрытии настроек
    public void OnClose() => SaveAll();
}