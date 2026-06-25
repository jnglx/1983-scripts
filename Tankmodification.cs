using UnityEngine;
using System.Collections;
using System.Collections.Generic;


public class TankModificationManager : MonoBehaviour
{
    public static TankModificationManager Instance { get; private set; }

    [Header("Прогресс")]
    [SerializeField] private List<TankModPoint> modPoints; // назначь в инспекторе по порядку

    [Header("События")]
    public UnityEngine.Events.UnityEvent OnAllModsDone; // перекидывает на следующую сцену/событие

    private int _completedCount = 0;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        
        for (int i = 1; i < modPoints.Count; i++)
            modPoints[i].SetLocked(true);

        modPoints[0].SetLocked(false);
    }

 
    public void OnModCompleted(TankModPoint completed)
    {
        _completedCount++;

        // Разблокируем следующую точку
        int nextIndex = modPoints.IndexOf(completed) + 1;
        if (nextIndex < modPoints.Count)
            modPoints[nextIndex].SetLocked(false);

        if (_completedCount >= modPoints.Count)
        {
            StartCoroutine(DelayedFinish());
        }
    }

    IEnumerator DelayedFinish()
    {
        yield return new WaitForSeconds(1.5f);
        OnAllModsDone?.Invoke();
        
        if (GameManager.Instance != null)
            GameManager.Instance.OnUpgradeFinished();
    }
}