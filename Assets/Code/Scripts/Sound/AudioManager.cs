using System;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    // singleton for the root audio manager
    private float _masterVolume;
    private float _musicVolume;
    private float _sfxVolume;
    public static AudioManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        // same object in new scenes
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        _masterVolume = PlayerPrefs.GetFloat("MasterVolume", 100);
        _musicVolume = PlayerPrefs.GetFloat("MusicVolume", 100);
        _sfxVolume = PlayerPrefs.GetFloat("SFXVolume", 100);
    }

    public static void Play2D(AK.Wwise.Event wwiseEvent)
    {

    }

    public static void Play3D(AK.Wwise.Event wwiseEvent, GameObject playObject)
    {
        PlayAtPosition(wwiseEvent, playObject.transform.position);
    }

    public static void PlayAtPosition(AK.Wwise.Event wwiseEvent, Vector3 pos)
    {

    }

    public void PauseSound()
    {

    }

    public void ResumeSound()
    {

    }
}
