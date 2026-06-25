using UnityEngine;
using UnityEngine.Events;
using System.Collections;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public enum GameState
    {
        Cutscene,
        Task_TurnOnLight,
        Task_StudyBlueprint,
        Task_Upgrade,
        Task_TestFiring,
  
        Transition_Dream,
        DreamWorld,
        Task_FindExit,
        Transition_Reality, 
        Ending
    }

    [Header("Текущее состояние")]
    public GameState currentState = GameState.Cutscene;

    [Header("UI заданий")]
    public TextMeshProUGUI taskText;
    public TextMeshProUGUI taskSubText;
    public float taskFadeSpeed = 2f;

    [Header("Переходы")]
    public WorldTransition worldTransition;
    public string firingRangeScene = "FiringRange";
    public int requiredHits = 3;

    [Header("События")]
    public UnityEvent OnLightTurnedOn;
    public UnityEvent OnBlueprintStudied;
    public UnityEvent OnUpgradeComplete;
    public UnityEvent OnFiringTestComplete;
    public UnityEvent OnDreamWorldEntered;
    public UnityEvent OnRealityReturned;   
    public UnityEvent OnGameComplete;



    [System.Serializable]
    public class TaskTexts
    {
        public string ru;
        public string en;
        public string sub_ru;
        public string sub_en;
    }

    [Header("Тексты заданий")]
    public TaskTexts textTurnOnLight = new TaskTexts { ru = "Включить свет", en = "Turn on the light", sub_ru = "Найди выключатель", sub_en = "Find the switch" };
    public TaskTexts textStudyBlueprint = new TaskTexts { ru = "Изучить чертежи", en = "Study the blueprints", sub_ru = "Подойди к кульману", sub_en = "Approach the drafting table" };
    public TaskTexts textUpgrade = new TaskTexts { ru = "Модернизировать башню", en = "Upgrade the turret", sub_ru = "Установить ДЗ и гранатомёты", sub_en = "Install ERA and launchers" };
    public TaskTexts textFiring = new TaskTexts { ru = "Испытать башню", en = "Test the turret", sub_ru = "Поразить мишени на полигоне", sub_en = "Hit targets on the range" };
    public TaskTexts textFindExit = new TaskTexts { ru = "Найти выход", en = "Find the way out", sub_ru = "Что-то здесь не так...", sub_en = "Something is wrong here..." };
    public TaskTexts textEnding = new TaskTexts { ru = "Идти домой", en = "Go home", sub_ru = "Выключи свет и выйди", sub_en = "Turn off the light and leave" };
    public TaskTexts textLookAtWindow = new TaskTexts { ru = "Вернуться в КБ", en = "Return to the bureau", sub_en = "Look out the window..." };

    private int _hitCount = 0;

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        if (currentState == GameState.Cutscene)
            StartCoroutine(PlayOpeningCutscene());
        else
            SetState(currentState);
    }

    IEnumerator PlayOpeningCutscene()
    {
        HideTaskUI();
        yield return new WaitForSeconds(3f);
        SetState(GameState.Task_TurnOnLight);
    }



    public void SetState(GameState newState)
    {
        currentState = newState;

        switch (newState)
        {
            case GameState.Task_TurnOnLight:
                ShowTask(textTurnOnLight);
                break;

            case GameState.Task_StudyBlueprint:
                ShowTask(textStudyBlueprint);
                break;

            case GameState.Task_Upgrade:
                ShowTask(textUpgrade);
                break;

            case GameState.Task_TestFiring:
                ShowTask(textFiring);
                StartCoroutine(LoadScene(firingRangeScene));
                break;

            

            case GameState.Transition_Dream:
                HideTaskUI();
                if (worldTransition != null)
                    worldTransition.TriggerBlackout();
                break;

            case GameState.DreamWorld:
                StartCoroutine(DelayedTask(textFindExit, 2f));
                OnDreamWorldEntered?.Invoke();
                break;

            case GameState.Task_FindExit:
                ShowTask(textFindExit);
                break;

            case GameState.Transition_Reality:          
                HideTaskUI();
                if (worldTransition != null)
                    worldTransition.TriggerBlackoutToReality();
                break;

          

            case GameState.Ending:
                ShowTask(textEnding);
                OnRealityReturned?.Invoke();
                SceneManager.LoadScene("EndScreen");
                break;
        }
    }

    

    public void OnLightSwitchUsed()
    {
        if (currentState != GameState.Task_TurnOnLight) return;
        OnLightTurnedOn?.Invoke();
        StartCoroutine(CompleteTaskWithDelay(GameState.Task_StudyBlueprint, 1f));
    }

    public void OnBlueprintViewed()
    {
        if (currentState != GameState.Task_StudyBlueprint) return;
        OnBlueprintStudied?.Invoke();
        StartCoroutine(CompleteTaskWithDelay(GameState.Task_Upgrade, 1f));
    }

    public void OnUpgradeFinished()
    {
        if (currentState != GameState.Task_Upgrade) return;
        OnUpgradeComplete?.Invoke();
        StartCoroutine(CompleteTaskWithDelay(GameState.Task_TestFiring, 1.5f));
    }

    public void OnTargetHit()
    {
        if (currentState != GameState.Task_TestFiring) return;

        _hitCount++;
        if (taskSubText)
            taskSubText.text = $"{_hitCount} / {requiredHits}";

        if (_hitCount >= requiredHits)
        {
            OnFiringTestComplete?.Invoke();
            StartCoroutine(CompleteTaskWithDelay(GameState.Transition_Dream, 2f));
        }
    }

    

    public void OnWindowLookedBack()
    {
        // Второе окно — возврат из детского мира
        if (currentState == GameState.Task_FindExit ||
            currentState == GameState.DreamWorld)
        {
            SetState(GameState.Transition_Reality);
        }
    }

    public void OnFinalLightSwitch()
    {
        if (currentState != GameState.Ending) return;
        
    }

    IEnumerator PlayEnding()
    {
        yield return new WaitForSeconds(2f);
        OnGameComplete?.Invoke();
        SceneManager.LoadScene("EndScreen");
    }

   

    void ShowTask(TaskTexts texts)
    {
        if (taskText == null) return;
        bool ru = LocalizationService.CurrentLanguage == "ru";
        taskText.text = ru ? texts.ru : texts.en;
        if (taskSubText)
            taskSubText.text = ru ? texts.sub_ru : texts.sub_en;
        taskText.gameObject.SetActive(true);
        if (taskSubText) taskSubText.gameObject.SetActive(true);
        StartCoroutine(FadeInTask());
    }

    void HideTaskUI()
    {
        if (taskText) taskText.gameObject.SetActive(false);
        if (taskSubText) taskSubText.gameObject.SetActive(false);
    }

    IEnumerator FadeInTask()
    {
        if (taskText == null) yield break;
        Color c = taskText.color;
        c.a = 0f;
        taskText.color = c;
        if (taskSubText) { var cs = taskSubText.color; cs.a = 0f; taskSubText.color = cs; }

        while (taskText.color.a < 1f)
        {
            c.a = Mathf.MoveTowards(taskText.color.a, 1f, Time.deltaTime * taskFadeSpeed);
            taskText.color = c;
            if (taskSubText) { var cs = taskSubText.color; cs.a = c.a * 0.7f; taskSubText.color = cs; }
            yield return null;
        }
    }

    IEnumerator CompleteTaskWithDelay(GameState next, float delay)
    {
        yield return new WaitForSeconds(delay);
        SetState(next);
    }

    IEnumerator DelayedTask(TaskTexts texts, float delay)
    {
        yield return new WaitForSeconds(delay);
        ShowTask(texts);
    }

    IEnumerator LoadScene(string sceneName)
    {
        yield return new WaitForSeconds(1.5f);
        UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(sceneName);
    }

    
}