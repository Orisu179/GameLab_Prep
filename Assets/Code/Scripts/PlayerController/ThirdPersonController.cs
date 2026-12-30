using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Cinemachine;

[RequireComponent(typeof(Rigidbody))]  // automatically adds rigid body to player

public class ThirdPersonController : MonoBehaviour
{
    public Transform Cam;

    public float MoveSpeed = 6f;
    public float JumpForce = 7f;

    // rotation direction variables
    private float _playerRotateDampening = 0.1f;
    private float _turnSmoothingVelocity;

    private Rigidbody _rb;
 
    // sprinting 
    private bool _isSprinting = false;
    public float SprintSpeed = 4.0f;

    //input actions
    public InputActionAsset InputActions;
    private InputAction _sprintAction;
    private InputAction _moveAction;
    private InputAction _jumpAction;
    private InputAction _cameraSwitchAction;

    // screen shake 
    private InputAction _shakeAction;
    [SerializeField] private CamShake _camShake;

    // double jump
    private bool _doubleJump = false;
    public float DoubleJumpForce = 6f;

    // cameras
    [SerializeField] public CinemachineCamera FirstPersonCamera;
    [SerializeField] public CinemachineCamera ThirdPersonCamera;
    private bool _isThirdPersonActive = true;

    private void OnEnable()
    {
        InputActions.FindActionMap("Player").Enable();
    }

    private void OnDisable()
    {
        InputActions.FindActionMap("Player").Disable();
    }

    // gets rigidbody,  lock cursor in the middle of screen
    // sets up input actions
    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _rb.freezeRotation = true;                  // so the player doesnt fall over          
        Cursor.lockState = CursorLockMode.Locked;

        // set up input actions
        var playerMap = InputActions.FindActionMap("Player");
        _moveAction = playerMap.FindAction("Move");
        _sprintAction = playerMap.FindAction("Sprint");
        _jumpAction = playerMap.FindAction("Jump");
        _shakeAction = playerMap.FindAction("Shake");
        _cameraSwitchAction = playerMap.FindAction("ToggleCamera");
    }

    // Update is called once per frame -- handles camera and jumps
    void Update()
    {
        Jump();
        Shake();
        SwitchCameras();
    }

    // updates at a fixed interval -- handles physics updates 
    private void FixedUpdate()
    {
        _isSprinting = _sprintAction.IsPressed();
        Move();
    }

    // gets player movement input from input actions
    Vector3 GetMoveInput()
    {

        float x = 0f, z = 0f;
        Vector2 moveInput = _moveAction.ReadValue<Vector2>();
        if (moveInput.x > 0f) x += 1f;  // right/d button
        if (moveInput.x < 0f) x -= 1f;  // left/a button
        if (moveInput.y > 0) z += 1f;   // up/w button
        if (moveInput.y < 0) z -= 1f;   // down/s button
        
        return new Vector3(x, 0f, z).normalized;

    }

    // handles jump and double -- checks the player is grounded or can double jump
    void Jump()
    {
        if (_jumpAction.WasPressedThisFrame())
        {
            if (IsGrounded())
            {

                _rb.AddForce(Vector3.up * JumpForce, ForceMode.Impulse);
                _doubleJump = true;
            }
            else if (_doubleJump)
            {
                _rb.AddForce(Vector3.up * DoubleJumpForce, ForceMode.Impulse);
                _doubleJump = false;
            }
        }
    }

    // returns true or false depending on if the player is grounded,
    // player is considered grounded if there is something under the player
    bool IsGrounded()
    {
        return Physics.Raycast(transform.position, Vector3.down, 1.1f);
    }

    void Move()
    {
        Vector3 input = GetMoveInput();
        // handle rotation -- check if any movement input
        if (input.magnitude >= 0.1f) { 
        
            float targetAngle = Mathf.Atan2(input.x, input.z) * Mathf.Rad2Deg + Cam.eulerAngles.y;
            float smoothTargetAngle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref _turnSmoothingVelocity, _playerRotateDampening);

            transform.rotation = Quaternion.Euler(0f, smoothTargetAngle, 0f);

            Vector3 moveDir = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;

            Vector3 velocity = moveDir * MoveSpeed;
            velocity.y = _rb.linearVelocity.y;

            // multiply by sprinting speed if sprint key is pressed -- can only sprint if grounded
            if (_isSprinting && IsGrounded())
            {
                   velocity.x = velocity.x * SprintSpeed;
                velocity.z = velocity.z * SprintSpeed;
            }
            _rb.linearVelocity = velocity;

        }
     }

    // calls camera shake when the shake action is performed (pressing T)
    void Shake()
    {
        if (_shakeAction.WasPressedThisFrame())
        {
            _camShake.TriggerScreenShake();
        }

    }

    // checks which camera is currently enabled and switches to the other (between first and third pov)
    void SwitchCameras()
    {
        if (_cameraSwitchAction.WasPressedThisFrame())
        {
            // if current first person camera switch to third
            //if (CinemachineCore.IsLive(FirstPersonCamera))
            //{
            //    FirstPersonCamera.
            //}

            _isThirdPersonActive = !_isThirdPersonActive;
            FirstPersonCamera.gameObject.SetActive(_isThirdPersonActive);
            ThirdPersonCamera.gameObject.SetActive(!_isThirdPersonActive);

        }
    }
}
