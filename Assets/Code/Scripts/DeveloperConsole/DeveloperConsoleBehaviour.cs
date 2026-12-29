using DeveloperConsole.Commands;
using TMPro;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace DeveloperConsole
{
    public partial class DeveloperConsoleBehaviour : MonoBehaviour
    {
        [SerializeField] private string prefix = string.Empty;
        [SerializeField] private ConsoleCommand[] commands = new ConsoleCommand[0];

        [Header("UI")]
        [SerializeField] private GameObject uiCanvas = null;
        [SerializeField] private TMP_InputField inputField = null;

        private float pausedTimeScale;
        [AutoStaticsCleanup] private static DeveloperConsoleBehaviour instance;
        private DeveloperConsole developerConsole;
        private DeveloperConsole Console => developerConsole ??= new DeveloperConsole(prefix, commands);

        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }

            instance = this;
            DontDestroyOnLoad(gameObject);
        }

        public void Toggle(InputAction.CallbackContext context)
        {
            if (!context.action.triggered) return;

            if (uiCanvas.activeSelf)
            {
                Time.timeScale = pausedTimeScale;
                uiCanvas.SetActive(false);
            }
            else
            {
                pausedTimeScale = Time.timeScale;
                Time.timeScale = 0;
                uiCanvas.SetActive(true);
                inputField.ActivateInputField();
            }
        }

        public void ProcessCommand(string inputValue)
        {
            inputField.text = string.Empty;
            if (string.IsNullOrWhiteSpace(inputValue)) return;

            if (!SceneCommandContext.TryGetCurrent(out var context))
            {
                Debug.LogWarning("Multiple SceneCommandContext components are enabled in the active scene.");
                return;
            }

            var result = Console.ProcessCommand(inputValue, context);
            if (result.Success)
                Debug.Log(result.Message);
            else
                Debug.LogWarning(result.Message);
        }
    }
}
