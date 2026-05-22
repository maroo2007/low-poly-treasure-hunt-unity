using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 8f;
    public float jumpForce = 12f;
    private Rigidbody rb;

    [Header("Camera & Look")]
    public Transform playerCamera; // We will plug the camera in here!
    public float mouseSensitivity = 2f;
    private float cameraVerticalRotation = 0f;

    [Header("Ground Check")]
    public float playerHeight = 2f;
    private bool isGrounded;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        // Lock the mouse cursor to the center of the screen so it doesn't wander off!
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        // --- MOUSE LOOK ---
        float inputX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float inputY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        // Look Left/Right (Rotates the capsule body)
        transform.Rotate(Vector3.up * inputX);

        // Look Up/Down (Rotates ONLY the camera)
        cameraVerticalRotation -= inputY;
        cameraVerticalRotation = Mathf.Clamp(cameraVerticalRotation, -90f, 90f); // Stops you from breaking your neck!
        playerCamera.localEulerAngles = Vector3.right * cameraVerticalRotation;

        // --- WALKING (WASD) ---
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveZ = Input.GetAxisRaw("Vertical");

        // Calculate direction based on where we are currently looking
        Vector3 move = transform.right * moveX + transform.forward * moveZ;
        Vector3 targetVelocity = move.normalized * moveSpeed;

        // Keep the current falling speed so gravity still works
        targetVelocity.y = rb.linearVelocity.y;
        rb.linearVelocity = targetVelocity;

        // --- JUMPING ---
        // Shoot an invisible laser down to check if we are touching the floor (prevents infinite flying)
        isGrounded = Physics.Raycast(transform.position, Vector3.down, (playerHeight / 2) + 0.2f);

        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            // Push the player up!
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }
    }
}