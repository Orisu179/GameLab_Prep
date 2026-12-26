using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class MenuCameraController : MonoBehaviour
{
    [Header("Camera Positions")]
    public Transform MainMenuPosition;
    public Transform OptionsMenuPosition;
    public Transform CreditsMenuPosition;
    public Transform LevelSelectMenuPosition;

    [Header("Animation")]
    public float TransitionDuration = 1.5f;

    private Vector3 _startPosition;
    private Quaternion _startRotation;
    private Transform _target;
    private float _elapsedTime;


    /*
     * Start():
     *      -> purpose: sets the camera to the start position at MainMenuPosition
     */
    void Start()
    {
        transform.SetPositionAndRotation(MainMenuPosition.position, MainMenuPosition.rotation);
    }

    /*
     * Update():
     *      -> purpose: update the camera position to its target destination with movement easing
     */
    void Update()
    {
        if (_target == null)
        {
            return;
        }

        _elapsedTime += Time.unscaledDeltaTime;
        
        float t = Mathf.Clamp01(_elapsedTime/TransitionDuration);
        t = Mathf.SmoothStep(0f, 1f, t); // smooth acceleration and deceleration
        
        transform.position = Vector3.Lerp(_startPosition, _target.position, t); // interpolate the camera's positions
        transform.rotation = Quaternion.Slerp(_startRotation, _target.rotation, t); // smoothly interpolate its rotation

        if (_elapsedTime > TransitionDuration)
        {
            _target = null;
        }
    }

    /*
     * MoveCamera():
     *      -> purpose: displaces main camera to a target destination
     *      -> parameters: 
     *          -> Transform destination: setting the target destination to one of the menu sections (main menu, game options, credits, or level select)
     */
    public void MoveCamera(Transform destination)
    {
        _startPosition = transform.position;
        _startRotation = transform.rotation;

        _target = destination;
        _elapsedTime = 0f;
    }

    /*
     * OpenMainMenu():
     *      -> purpose: moves the camera to the MainMenuPosition when player wants to back out of other menus, return to main
     */
    public void OpenMainMenu()
    {
        MoveCamera(MainMenuPosition);
    }

    /*
     * OpenOptionsMenu():
     *      -> purpose: moves the camera to the OptionsMenuPosition when player wants to open the game settings options menu
     */
    public void OpenOptionsMenu()
    {
        MoveCamera(OptionsMenuPosition);
    }

    /*
     * OpenCreditsMenu():
     *      -> purpose: moves the camera to the CreditsMenuPosition when player wants to open the game credits
     */
    public void OpenCreditsMenu()
    {
        MoveCamera(CreditsMenuPosition);
    }

    /*
     * OpenLevelSelectMenu():
     *      -> purpose: moves the camera to the LevelSelectMenuPositin when player wants to open the level selector
     */
    public void OpenLevelSelectMenu()
    {
        MoveCamera(LevelSelectMenuPosition);
    }
}
