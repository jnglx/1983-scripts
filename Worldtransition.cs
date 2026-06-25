using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using UnityEngine.SceneManagement;
using System.Collections;

public class WorldTransition : MonoBehaviour
{
    [Header("—цены")]
    [SerializeField] private string dreamSceneName = "DreamWorld";
    [SerializeField] private string factorySceneName = "Factory";

    [Header("Ёффект перехода")]
    [SerializeField] private Volume fxVolume;
    [SerializeField] private float blackoutDuration = 2.5f;
    [SerializeField] private AudioClip heartbeatSound;

    [Header("«вук")]
    [SerializeField] private AudioSource musicSource;

    private Vignette _vignette;
    private ChromaticAberration _chroma;
    private bool _transitioning = false;

    void Awake()
    {
        DontDestroyOnLoad(gameObject);
        fxVolume.profile.TryGet(out _vignette);
        fxVolume.profile.TryGet(out _chroma);
        SetFXIntensity(0f);
    }

    public void TriggerBlackout()
    {
        if (!_transitioning)
            StartCoroutine(BlackoutSequence(dreamSceneName, false));
    }

    public void TriggerBlackoutToReality()
    {
        if (!_transitioning)
            StartCoroutine(BlackoutSequence(factorySceneName, true));
    }

    IEnumerator BlackoutSequence(string targetScene, bool returningToReality)
    {
        _transitioning = true;

      
        float elapsed = 0f;
        float fadeOutDur = blackoutDuration * 0.4f;

        if (heartbeatSound && musicSource)
            musicSource.PlayOneShot(heartbeatSound);

        while (elapsed < fadeOutDur)
        {
            SetFXIntensity(elapsed / fadeOutDur);
            elapsed += Time.deltaTime;
            yield return null;
        }

        SetFXIntensity(1f);

     
        AsyncOperation op = SceneManager.LoadSceneAsync(targetScene);
        op.allowSceneActivation = false;

        while (op.progress < 0.9f)
            yield return null;

        op.allowSceneActivation = true;

      
        yield return new WaitForSeconds(0.1f);

       
        if (returningToReality)
            GameManager.Instance?.SetState(GameManager.GameState.Ending);
        else
            GameManager.Instance?.SetState(GameManager.GameState.DreamWorld);

     
        elapsed = 0f;
        float fadeInDur = blackoutDuration * 0.3f;

        while (elapsed < fadeInDur)
        {
            SetFXIntensity(1f - (elapsed / fadeInDur));
            elapsed += Time.deltaTime;
            yield return null;
        }

        SetFXIntensity(0f);
        _transitioning = false;
    }

    void SetFXIntensity(float t)
    {
        if (_vignette != null)
            _vignette.intensity.value = Mathf.Lerp(0.35f, 1f, t);
        if (_chroma != null)
            _chroma.intensity.value = Mathf.Lerp(0f, 1f, t);
        if (fxVolume != null)
            fxVolume.weight = Mathf.Lerp(0f, 1f, t);
    }
}