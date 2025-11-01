using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Gerenciador de áudio centralizado
/// Controla música de fundo e efeitos sonoros
/// </summary>
[System.Serializable]
public class Sound
{
    public string name;
    public AudioClip clip;
    
    [Range(0f, 1f)]
    public float volume = 1f;
    
    [Range(0.1f, 3f)]
    public float pitch = 1f;
    
    public bool loop = false;
    
    [HideInInspector]
    public AudioSource source;
}

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }
    
    [Header("Sons")]
    [SerializeField] private Sound[] sounds;
    
    [Header("Configurações de Volume")]
    [SerializeField] private float masterVolume = 1f;
    [SerializeField] private float musicVolume = 1f;
    [SerializeField] private float sfxVolume = 1f;
    
    private Dictionary<string, Sound> soundDictionary;
    
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
        
        InitializeSounds();
    }
    
    private void InitializeSounds()
    {
        soundDictionary = new Dictionary<string, Sound>();
        
        foreach (Sound sound in sounds)
        {
            sound.source = gameObject.AddComponent<AudioSource>();
            sound.source.clip = sound.clip;
            sound.source.volume = sound.volume;
            sound.source.pitch = sound.pitch;
            sound.source.loop = sound.loop;
            
            soundDictionary.Add(sound.name, sound);
        }
    }
    
    public void Play(string soundName)
    {
        if (!soundDictionary.ContainsKey(soundName))
        {
            Debug.LogWarning($"Som '{soundName}' não encontrado!");
            return;
        }
        
        Sound sound = soundDictionary[soundName];
        sound.source.volume = sound.volume * sfxVolume * masterVolume;
        sound.source.Play();
    }
    
    public void PlayMusic(string soundName)
    {
        if (!soundDictionary.ContainsKey(soundName))
        {
            Debug.LogWarning($"Música '{soundName}' não encontrada!");
            return;
        }
        
        Sound sound = soundDictionary[soundName];
        sound.source.volume = sound.volume * musicVolume * masterVolume;
        sound.source.loop = true;
        sound.source.Play();
    }
    
    public void Stop(string soundName)
    {
        if (!soundDictionary.ContainsKey(soundName))
        {
            Debug.LogWarning($"Som '{soundName}' não encontrado!");
            return;
        }
        
        soundDictionary[soundName].source.Stop();
    }
    
    public void StopAll()
    {
        foreach (Sound sound in sounds)
        {
            sound.source.Stop();
        }
    }
    
    public void SetMasterVolume(float volume)
    {
        masterVolume = Mathf.Clamp01(volume);
        UpdateAllVolumes();
    }
    
    public void SetMusicVolume(float volume)
    {
        musicVolume = Mathf.Clamp01(volume);
        UpdateAllVolumes();
    }
    
    public void SetSFXVolume(float volume)
    {
        sfxVolume = Mathf.Clamp01(volume);
        UpdateAllVolumes();
    }
    
    private void UpdateAllVolumes()
    {
        foreach (Sound sound in sounds)
        {
            if (sound.source.loop)
            {
                sound.source.volume = sound.volume * musicVolume * masterVolume;
            }
            else
            {
                sound.source.volume = sound.volume * sfxVolume * masterVolume;
            }
        }
    }
    
    public bool IsPlaying(string soundName)
    {
        if (!soundDictionary.ContainsKey(soundName))
        {
            return false;
        }
        
        return soundDictionary[soundName].source.isPlaying;
    }
}
