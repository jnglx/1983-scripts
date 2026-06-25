using UnityEngine;
using System;

public class TriggerZone : MonoBehaviour
{
    public event Action OnTriggered;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            OnTriggered?.Invoke();
        }
    }
}