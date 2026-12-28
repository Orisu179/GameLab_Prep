using UnityEngine;

public class MenuManager : MonoBehaviour
{
    [Header("Menu UI Panels")]
    public GameObject MainMenuPanel;
    public GameObject OptionsPanel;
    public GameObject CreditsPanel;
    public GameObject LevelSelectorPanel;

    [Header("Camera Controller")]
    public MenuCameraController cameraController;

    void Start()
    {
        ShowMainMenu();
    }

    /*
     * ShowPanel():
     *      -> purpose: enables the panel for the selected menu
     *      -> parameters: 
     *          -> GameObject panel: passes in the TARGET menu panel
     */
    private void ShowPanel(GameObject panel)
    {
        MainMenuPanel.SetActive(false);
        OptionsPanel.SetActive(false);
        CreditsPanel.SetActive(false);
        LevelSelectorPanel.SetActive(false);

        panel.SetActive(true);
    }

    /*
     * ShowMainMenu():
     *      -> purpose: 1. enables the main menu panel, 2. moves the camera towards the mainmenu camera position
     */

    public void ShowMainMenu()
    {
        ShowPanel(MainMenuPanel);
        cameraController.OpenMainMenu();
    }

    /*
     * ShowOptions():
     *      -> purpose: 1. enables the option menu panel, 2. moves the camera towards the options camera position
     */
    public void ShowOptions()
    {
        ShowPanel(OptionsPanel);
        cameraController.OpenOptionsMenu();
    }

    /*
     * ShowCredits():
     *      -> purpose: 1. enables the credits menu panel, 2. moves the camera towards the credits menu camera position
     */
    public void ShowCredits()
    {
        ShowPanel(CreditsPanel);
        cameraController.OpenCreditsMenu();
    }

    /*
     * ShowLevelSelector():
     *      -> purpose: 1. enables the level selector panel, 2. moves the camera towards the level selector camera position
     */
    public void ShowLevelSelector()
    {
        ShowPanel(LevelSelectorPanel);
        cameraController.OpenLevelSelectMenu();
    }

    /*
     * QuitGame():
     *      -> purpose: close the application instance
     */
    public void QuitGame()
    {
        Application.Quit();
    }
}
