using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]  // automatically adds rigid body to player

public class ThirdPersonController : MonoBehaviour
{
    public Transform Cam;

    public float MoveSpeed = 6f;
    public float JumpForce = 7f;

    public float MouseSensitivity = 0.12f;
    public float CameraDistance = 5f;
    public float CameraHeight = 1.6f;

    private Rigidbody _rb;
    private float _yaw;
    private float _pitch;

    // sprinting stuff
    private bool _isSprinting = false;
    public float SprintSpeed = 4.0f;

    // gets rigidbody and freezes rotation so player doesnt fall over,  lock cursor in the middle of screen
    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _rb.freezeRotation = true;              
        Cursor.lockState = CursorLockMode.Locked;
    }

    // Update is called once per frame -- handles camera and jumps
    void Update()
    {
        Look();
        Jump();
    }

    // updates at a fixed interval -- handles physics updates 
    private void FixedUpdate()
    {
        _isSprinting = SprintCheck();
        Move();
    }

    // updates after other updates -- handles the camera position
    private void LateUpdate()
    {
        PositionCamera();
    }

    // handles the looking of the camera with the movement of the mouse
    void Look()
    {
        Vector2 mouseDelta = Mouse.current.delta.ReadValue();
        _yaw += mouseDelta.x * MouseSensitivity;
        _pitch -= mouseDelta.y * MouseSensitivity;
        _pitch = Mathf.Clamp(_pitch, -40f, 70f);   // range you can look up or down

        transform.rotation = Quaternion.Euler(0f, _yaw, 0f);
    }

    // gets player movement input from the keyboard (uses WASD)
    Vector3 GetMoveInput()
    {
        var kb = Keyboard.current;

        float x = 0f, z = 0f;
        if (kb.wKey.isPressed) z += 1f;
        if (kb.sKey.isPressed) z -= 1f;
        if (kb.dKey.isPressed) x += 1f; 
        if (kb.aKey.isPressed) x -= 1f;
        return new Vector3(x, 0f, z).normalized;

    }

    // handles jump -- checks the player is grounded
    void Jump()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame && IsGrounded())
            _rb.AddForce(Vector3.up * JumpForce, ForceMode.Impulse);
    }

    // returns true or false depending on if the player is grounded,
    // player is considered grounded if there is something under the player
    bool IsGrounded()
    {
        return Physics.Raycast(transform.position, Vector3.down, 1.1f);
    }

    // checks if sprint keyboard button (shift) is pressed, returns true if it is
    bool SprintCheck()
    {
        var kb = Keyboard.current;
        return (kb.shiftKey.isPressed);
    }

    // handles the position and rotation of the camera 
    void PositionCamera()
    {
        Quaternion camRotation = Quaternion.Euler(_pitch, _yaw, 0f);
        Vector3 focusPoint = transform.position + Vector3.up * CameraHeight;

        Cam.position = focusPoint - camRotation * Vector3.forward * CameraDistance;
        Cam.rotation = camRotation;
    }

    // moves the player by calling GetMoveInput() and updating velocity
    void Move()
    {
        Vector3 input = GetMoveInput();
        Vector3 moveDir = transform.forward * input.z + transform.right * input.x;

        Vector3 velocity = moveDir * MoveSpeed;
        velocity.y = _rb.linearVelocity.y;

        if (_isSprinting)
        {
            velocity.x = velocity.x * SprintSpeed;
            velocity.z = velocity.z * SprintSpeed;
        }
        _rb.linearVelocity = velocity;
    }
}
