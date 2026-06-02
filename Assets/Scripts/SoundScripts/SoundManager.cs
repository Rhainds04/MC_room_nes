using System;
using UnityEngine;
using UnityEngine.Audio;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance;
    private readonly string defaultSound = "darkAmbiance";
    public Sound[] sounds;

    public Sound[] backgroundSounds;
    private AudioSource backgroundSource;

    private void Awake()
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

        backgroundSource = gameObject.AddComponent<AudioSource>();
        backgroundSource.loop = true;

        foreach (Sound s in sounds)
        {
            s.source = gameObject.AddComponent<AudioSource>();
            s.source.clip = s.clip;
            s.source.volume = s.volume;
            s.source.pitch = s.pitch;
            s.source.loop = s.loop;
        }
    }

    private void Start()
    {
        PlayBackground(defaultSound);
    }

    public void Play(string name)
    {
        Sound s = Array.Find(sounds, sound => sound.name == name);
        if (s == null)
        {
            Debug.Log("Sound: " + name + " not found!");
            return;
        }
        s.source.Play();
    }

    public void PlayBackground(string name)
    {
        Sound s = Array.Find(backgroundSounds, sound => sound.name == name);
        if (s == null)
        {
            Debug.Log("Background sound: " + name + " not found!");
            return;
        }

        backgroundSource.clip = s.clip;
        backgroundSource.volume = s.volume;
        backgroundSource.pitch = s.pitch;
        backgroundSource.Play();
    }

    public AudioSource GetBackgroundAudioSource()
    {
        return backgroundSource;
    }

    public float GetBackgroundSoundVolume(string name)
    {
        Sound s = Array.Find(backgroundSounds, sound => sound.name == name);
        if (s == null)
        {
            Debug.Log("Background sound: " + name + " not found!");
            return .5f; // Default volume
        }
        return s.volume;
    }

    public void ChangeBackgroundAmbianceVolume(float volume)
    {
        backgroundSource.volume = volume;
    }
}