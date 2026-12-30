using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class MusicManager : MonoBehaviour
{
    [SerializeField] private WwiseEventSO playSong;
    [SerializeField] private Dictionary<string, AK.Wwise.Event> sceneMusicMap;
    private AK.Wwise.State _musicState;
    private uint _playingId = AkUnitySoundEngine.AK_INVALID_PLAYING_ID;
    private void Update()
    {
        if (Keyboard.current == null)
        {
            return;
        }
        if (Keyboard.current.pKey.wasPressedThisFrame)
        {
            playSong.Post(gameObject);
        }
        else if(Keyboard.current.oKey.wasPressedThisFrame)
        {
            playSong.Stop(gameObject);
        } 
    }

    private void HandleSceneLoaded(Scene scene, LoadSceneMode sceneMode)
    {
        if (sceneMode == LoadSceneMode.Additive)
        {
            return;
        }

        if (!sceneMusicMap.TryGetValue(scene.name, out AK.Wwise.Event musicEvent) || !musicEvent.IsValid()) return;
        _musicState.SetValue();

        if (_playingId == AkUnitySoundEngine.AK_INVALID_PLAYING_ID)
            _playingId = musicEvent.Post(gameObject);
    }
}
