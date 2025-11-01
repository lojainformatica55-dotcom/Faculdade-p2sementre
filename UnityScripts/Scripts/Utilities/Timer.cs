using UnityEngine;
using System;

/// <summary>
/// Sistema de timer reutilizável
/// Pode ser usado para contagem regressiva ou progressiva
/// </summary>
public class Timer : MonoBehaviour
{
    [Header("Configurações")]
    [SerializeField] private float duration = 60f;
    [SerializeField] private bool startOnAwake = false;
    [SerializeField] private bool isCountdown = true;
    
    private float currentTime;
    private bool isRunning = false;
    
    // Eventos
    public event Action OnTimerStart;
    public event Action OnTimerStop;
    public event Action OnTimerComplete;
    public event Action<float> OnTimerTick;
    
    void Awake()
    {
        currentTime = isCountdown ? duration : 0f;
        
        if (startOnAwake)
        {
            StartTimer();
        }
    }
    
    void Update()
    {
        if (!isRunning) return;
        
        if (isCountdown)
        {
            currentTime -= Time.deltaTime;
            OnTimerTick?.Invoke(currentTime);
            
            if (currentTime <= 0f)
            {
                currentTime = 0f;
                CompleteTimer();
            }
        }
        else
        {
            currentTime += Time.deltaTime;
            OnTimerTick?.Invoke(currentTime);
            
            if (currentTime >= duration)
            {
                currentTime = duration;
                CompleteTimer();
            }
        }
    }
    
    public void StartTimer()
    {
        isRunning = true;
        OnTimerStart?.Invoke();
    }
    
    public void StopTimer()
    {
        isRunning = false;
        OnTimerStop?.Invoke();
    }
    
    public void ResetTimer()
    {
        currentTime = isCountdown ? duration : 0f;
        isRunning = false;
    }
    
    public void RestartTimer()
    {
        ResetTimer();
        StartTimer();
    }
    
    private void CompleteTimer()
    {
        isRunning = false;
        OnTimerComplete?.Invoke();
    }
    
    public float GetCurrentTime()
    {
        return currentTime;
    }
    
    public float GetDuration()
    {
        return duration;
    }
    
    public void SetDuration(float newDuration)
    {
        duration = newDuration;
    }
    
    public bool IsRunning()
    {
        return isRunning;
    }
    
    public string GetFormattedTime()
    {
        int minutes = Mathf.FloorToInt(currentTime / 60f);
        int seconds = Mathf.FloorToInt(currentTime % 60f);
        return string.Format("{0:00}:{1:00}", minutes, seconds);
    }
}
