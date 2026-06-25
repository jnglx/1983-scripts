using UnityEngine;
using System.Collections;

public class InfiniteStaircase : MonoBehaviour
{
    [Header("Триггеры")]
    public TriggerZone triggerD; // нижний край — телепорт вверх при спуске
    public TriggerZone triggerA; // вход снизу — флаг подъёма
    public TriggerZone triggerE; // вход сверху — флаг спуска
    public TriggerZone triggerC; // верхний край — телепорт вниз при подъёме

    [Header("Точки телепортации")]
    public Transform spawnLow;
    public Transform spawnHigh;

    [Header("Объекты иллюзии")]
    public GameObject extraFloors;
    public GameObject roof;

    [Header("Игрок")]
    public Transform player;

    private bool _cameFromBelow = false;
    private bool _cameFromAbove = false;
    private int _illusionCount = 0;
    private bool _teleportCooldown = false;

    void OnEnable()
    {
        triggerD.OnTriggered += HandleD;
        triggerA.OnTriggered += HandleA;
        triggerE.OnTriggered += HandleE;
        triggerC.OnTriggered += HandleC;
    }

    void OnDisable()
    {
        triggerD.OnTriggered -= HandleD;
        triggerA.OnTriggered -= HandleA;
        triggerE.OnTriggered -= HandleE;
        triggerC.OnTriggered -= HandleC;
    }

    // Игрок вошёл снизу в петлю
    void HandleA()
    {
        _cameFromBelow = true;
        _cameFromAbove = false;
     
    }

    // Игрок вошёл сверху в петлю
    void HandleE()
    {
        if (_illusionCount >= 0 )
        {
            _cameFromAbove = true;
            _cameFromBelow = false;
            
        }
        else
        {
            _cameFromAbove = false;
            _cameFromBelow = true;
        }
        
    }

    
    void HandleC()
    {
        if (_teleportCooldown) return;
        

        if (_cameFromBelow)
        {
            _illusionCount++;
            UpdateIllusion();
            TeleportPlayer(spawnLow.position);
            _cameFromBelow = false;
        }
    }

    
    void HandleD()
    {
        if (_teleportCooldown) return;
        

        if (_cameFromAbove && _illusionCount > 0)
        {
            _illusionCount--;
            UpdateIllusion();
            TeleportPlayer(spawnHigh.position);
            _cameFromAbove = false;
        }
    }

    void TeleportPlayer(Vector3 targetPosition)
    {
        _teleportCooldown = true;

        var cc = player.GetComponent<CharacterController>();

        // Сохраняем X и Z игрока, берём только Y из точки телепортации
        Vector3 finalPosition = new Vector3(
            player.position.x,
            targetPosition.y,
            player.position.z
        );

        if (cc != null)
        {
            cc.enabled = false;
            player.position = finalPosition;
            cc.enabled = true;
        }
        else
        {
            player.position = finalPosition;
        }

     
        StartCoroutine(ResetCooldown());
    }

    IEnumerator ResetCooldown()
    {
        yield return new WaitForSeconds(0.5f);
        _teleportCooldown = false;
        
    }

    void UpdateIllusion()
    {
        bool inIllusion = _illusionCount > 0;
        if (extraFloors) extraFloors.SetActive(inIllusion);
        if (roof) roof.SetActive(!inIllusion);
        
    }
}