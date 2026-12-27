using System;
using AK.Wwise;
using UnityEngine;
using UnityEngine.InputSystem;

[Serializable]
public class RtpcVolume
{
    [SerializeField] private RTPC rtpc;
    [SerializeField, Range(0f, 100f)] private float volume = 100f;

    public float Value
    {
        get => volume;
        set
        {
            volume = Mathf.Clamp(value, 0f, 100f);
            rtpc.SetGlobalValue(volume);
        }
    }

    // Call from Awake/Start to push Inspector defaults to the audio engine
    public void Apply() => rtpc.SetGlobalValue(volume);
}

public class AudioManager : MonoBehaviour
{
    // singleton for the root audio manager
    public RtpcVolume masterVolume = new();
    public RtpcVolume musicVolume = new();
    public RtpcVolume sfxVolume = new();

    [SerializeField] private AK.Wwise.Event pauseAll;
    [SerializeField] private AK.Wwise.Event resumeAll;
    [SerializeField] private AK.Wwise.Event playSong;
    [SerializeField] private AK.Wwise.Event stopSong;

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
        masterVolume.Value = PlayerPrefs.GetFloat("MasterVolume", 100);
        musicVolume.Value = PlayerPrefs.GetFloat("MusicVolume", 100);
        sfxVolume.Value = PlayerPrefs.GetFloat("SFXVolume", 100);
    }


    private void Update()
    {
        if (Keyboard.current == null)
        {
            return;
        }
        if (Keyboard.current.pKey.wasPressedThisFrame)
        {
            PlayOneShot2D(playSong);
        }
        else if(Keyboard.current.oKey.wasPressedThisFrame)
        {
            PlayOneShot2D(stopSong);
        } else if (Keyboard.current.lKey.wasPressedThisFrame)
        {
            PlayOneShot2D(pauseAll);
        }
        else if (Keyboard.current.kKey.wasPressedThisFrame)
        {
            PlayOneShot2D(resumeAll);
        }
    }

    public void PlayOneShot2D(AK.Wwise.Event wwiseEvent)
    {
        wwiseEvent.Post(gameObject);
    }

    public static void PlayOneShot3D(AK.Wwise.Event wwiseEvent, GameObject playObject)
    {
        wwiseEvent.Post(playObject);
        // PlayAtPosition(wwiseEvent, playObject.transform.position);
    }

    public static void PlayAtPosition(AK.Wwise.Event wwiseEvent, Vector3 pos)
    {

    }

    public void SetGamePause(bool pause)
    {
        if (pause)
        {
            pauseAll.Post(gameObject);
        }
        else
        {
            resumeAll.Post(gameObject);
        }
    }
}
