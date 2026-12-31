using UnityEngine;

namespace DeveloperConsole
{
    [CreateAssetMenu(fileName = "NewCommand", menuName = "Developer Console/New Command")]
    public sealed class CommandDefinition : ScriptableObject
    {
        [SerializeField] private string commandWord = string.Empty;
        [SerializeField, TextArea] private string description = string.Empty;
        [SerializeReference] private ICommandLogic logic;

        public string CommandWord => commandWord;
        public string Description => description;
        public ICommandLogic Logic => logic;
    }
}
