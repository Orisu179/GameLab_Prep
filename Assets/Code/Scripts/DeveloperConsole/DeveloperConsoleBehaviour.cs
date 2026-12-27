using DeveloperConsole.Commands;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace DeveloperConsole
{
    public class DeveloperConsoleBehaviour : MonoBehaviour {
        [SerializeField] private string prefix = string.Empty;
        [SerializeField] private ConsoleCommand[] commands = new ConsoleCommand[0];

        [Header("UI")]
        [SerializeField] private GameObject uiCanvas = null;
        [SerializeField] private TMP_InputField inputField = null;
        //to pause game when dev console then return to the state when not there
        private float pausedTimeScale;
        private static DeveloperConsoleBehaviour instance;
        private DeveloperConsole developerConsole;
        private DeveloperConsole Console => developerConsole ??= new DeveloperConsole(prefix, commands);

        private void Awake()
        {
            if(instance!=null && instance!= this)
            {
                Destroy(gameObject);
                return;
            }

            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        public void Toggle(InputAction.CallbackContext context)
        {
            if(!context.action.triggered) { return; }

            //Canvas for developer console.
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
            Console.ProcessCommand(inputValue);
            inputField.text = string.Empty;
        }
    }
}
