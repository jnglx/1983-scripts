using UnityEngine;
using System.Collections;
using System.Collections.Generic;



public class TankModPoint : MonoBehaviour, IInteractable
{
    [Header("Описание")]
    [SerializeField] private string promptText = "Установить ДЗ «Контакт-1»";
    [SerializeField] private string lockedText = "Сначала завершите предыдущий шаг";

    [Header("Визуал")]
    [SerializeField] private GameObject beforeObject;  
    [SerializeField] private GameObject afterObject;   
    [SerializeField] private ParticleSystem installFX; 

    [Header("Звук")]
    [SerializeField] private AudioClip installSound;

    private bool _done = false;
    private bool _locked = true;
    private AudioSource _audio;

    public string PromptText => _locked
    ? LocalizationService.Get("prompt.modpoint.locked")
    : promptText; 
    public bool IsAvailable => !_done; 

    void Awake()
    {
        _audio = GetComponent<AudioSource>();
        if (_audio == null) _audio = gameObject.AddComponent<AudioSource>();

     
        if (beforeObject) beforeObject.SetActive(true);
        if (afterObject) afterObject.SetActive(false);
    }

    public void SetLocked(bool locked) => _locked = locked;

    public void Interact()
    {
        if (_done || _locked) return;
        StartCoroutine(DoInstall());
    }

    IEnumerator DoInstall()
    {
        _done = true;

        // Звук
        if (installSound) _audio.PlayOneShot(installSound);

        // Эффект
        if (installFX) installFX.Play();

        yield return new WaitForSeconds(0.4f);

        // Меняем объекты
        if (beforeObject) beforeObject.SetActive(false);
        if (afterObject) afterObject.SetActive(true);

        yield return new WaitForSeconds(0.3f);

        // Сообщаем менеджеру
        TankModificationManager.Instance.OnModCompleted(this);
    }
}