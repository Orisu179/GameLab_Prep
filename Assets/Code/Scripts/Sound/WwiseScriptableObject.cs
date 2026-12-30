using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

[CreateAssetMenu(fileName = "WwiseEventSO", menuName = "Scriptable Objects/WwiseEventSO")]
public class WwiseEventSO : ScriptableObject
{
   public enum AudioOwner
   {
      Player1,
      Player2,
      World
   }

   [SerializeField] private AK.Wwise.Event WwiseEvent;
   public AudioOwner owner;

   public uint Post(GameObject emitter)
   {
      if (WwiseEvent != null && WwiseEvent.IsValid()) return WwiseEvent.Post(emitter);

      Debug.LogError($"Invalid or null Wwise Event");
      return AkSoundEngine.AK_INVALID_PLAYING_ID;
   }

   public void Stop(GameObject emitter, int transitionDurationMs = 0)
   {
      if (WwiseEvent == null || !WwiseEvent.IsValid()) return;
      WwiseEvent.Stop(emitter, transitionDurationMs);
   }
}
