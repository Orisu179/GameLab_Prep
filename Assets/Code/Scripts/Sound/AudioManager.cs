using System;
using AK.Wwise;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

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
    [Header("Global Volume RTPCs")]
    public RtpcVolume masterVolume = new();
    public RtpcVolume musicVolume = new();
    public RtpcVolume sfxVolume = new();

    [SerializeField] private WwiseEventSO pauseAll;
    [SerializeField] private WwiseEventSO resumeAll;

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
        if (Keyboard.current.lKey.wasPressedThisFrame)
        {
            pauseAll.Post(gameObject);
        }
        else if (Keyboard.current.kKey.wasPressedThisFrame)
        {
            resumeAll.Post(gameObject);
        }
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

    public uint PlayOneShotAtPosition(AK.Wwise.Event wwiseEvent, Vector3 position)
    {
        // change this shit later with pooling
        AkGameObj emitter = new();
        
        emitter.transform.SetPositionAndRotation(position, Quaternion.identity);
        // so that the first frame doesn't play at prev location
        AkUnitySoundEngine.SetObjectPosition(emitter.gameObject, emitter.transform);

        uint playId = wwiseEvent.Post(emitter.gameObject);
        return playId;
    }

}
