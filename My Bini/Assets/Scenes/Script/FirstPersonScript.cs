using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class FirstPersonTestController : MonoBehaviour
{
    [Header("Referensi Kamera")]
    public Transform playerCamera;

    [Header("Pengaturan Kecepatan (Meter/Detik)")]
    public float walkSpeed = 4.5f;
    public float sprintSpeed = 8.5f;

    [Header("Pengaturan Lompat & Gravitasi")]
    public float jumpHeight = 1.2f;
    public float gravity = -19.62f;

    [Header("Pengaturan Kamera First-Person")]
    public float mouseSensitivity = 1.5f;
    public float maxLookAngle = 85f;

    private CharacterController controller;
    private Vector3 velocity;
    private float verticalRotation = 0f;

    void Start()
    {
        controller = GetComponent<CharacterController>();

        // Mengunci kursor di tengah layar saat Play
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        if (Keyboard.current == null || Mouse.current == null) return;

        // Tekan ESC untuk memunculkan kembali kursor mouse
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        HandleMouseLook();
        HandleMovement();
    }

    void HandleMouseLook()
    {
        if (playerCamera == null || Cursor.lockState != CursorLockMode.Locked) return;

        Vector2 mouseDelta = Mouse.current.delta.ReadValue() * (mouseSensitivity * 0.1f);

        // Rotasi kiri-kanan pada tubuh player
        transform.Rotate(Vector3.up * mouseDelta.x);

        // Rotasi atas-bawah hanya pada kamera
        verticalRotation -= mouseDelta.y;
        verticalRotation = Mathf.Clamp(verticalRotation, -maxLookAngle, maxLookAngle);
        playerCamera.localRotation = Quaternion.Euler(verticalRotation, 0f, 0f);
    }

    void HandleMovement()
    {
        bool isGrounded = controller.isGrounded;
        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f; // Menjaga karakter tetap menempel di permukaan tanah/turunan
        }

        // Input WASD atau Tombol Panah
        float moveX = 0f;
        float moveZ = 0f;

        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) moveX -= 1f;
        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) moveX += 1f;
        if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) moveZ += 1f;
        if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) moveZ -= 1f;

        Vector3 move = (transform.right * moveX + transform.forward * moveZ).normalized;

        // Sprint dengan Left Shift
        float currentSpeed = Keyboard.current.leftShiftKey.isPressed ? sprintSpeed : walkSpeed;
        controller.Move(move * currentSpeed * Time.deltaTime);

        // Lompat dengan Spacebar
        if (Keyboard.current.spaceKey.wasPressedThisFrame && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        // Terapkan gravitasi
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }
}