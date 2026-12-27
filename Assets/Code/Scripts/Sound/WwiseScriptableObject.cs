using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "WwiseScriptableObject", menuName = "Scriptable Objects/WwiseScriptableObject")]
public class WwiseScriptableObject : ScriptableObject
{
   public enum AudioOwner
   {
      Player1,
      Player2,
      World
   }

   [SerializeField]
   public Dictionary<string, AK.Wwise.Event> WwiseEvents;
}
