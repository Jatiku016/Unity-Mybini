using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public CharacterController controller;

    [Header("Movement")]
    public float speed = 12f;
    public float sprintSpeed = 20f;

    [Header("Jump & Gravity")]
    public float gravity = -9.81f * 2;
    public float jumpHeight = 3f;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundDistance = 0.4f;
    public LayerMask groundMask;

    [Header("Animation")]
    public Animator animator;

    Vector3 velocity;
    bool isGrounded;
    bool isSprinting;
    bool isDead;
    float actualHorizontalSpeed;

    public bool IsGrounded => isGrounded;
    public bool IsSprinting => isSprinting;
    public bool IsDead => isDead;
    public float VerticalVelocity => velocity.y;
    public float HorizontalSpeed => actualHorizontalSpeed;

    void Update()
    {
        if (isDead)
        {
            actualHorizontalSpeed = 0f;
            UpdateMovementAnimations(false, false);
            return;
        }

        // Ground Check (CheckSphere + fallback CharacterController.isGrounded saat tidak sedang melonjak)
        bool sphereGrounded = groundCheck != null && Physics.CheckSphere(
            groundCheck.position,
            groundDistance,
            groundMask
        );
        bool controllerGrounded = controller != null && controller.isGrounded && velocity.y <= 0.1f;
        isGrounded = sphereGrounded || controllerGrounded;

        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        // Movement Input
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Vector3 move = transform.right * x +
                       transform.forward * z;

        bool isMoving = new Vector2(x, z).sqrMagnitude > 0.01f;

        // Sprint Check (hanya lari kalau tombol gerak ditekan)
        isSprinting = isMoving && Input.GetKey(KeyCode.LeftShift);
        float currentSpeed = isSprinting ? sprintSpeed : speed;

        // Update Animator
        bool isWalking = isMoving && !isSprinting;
        bool isRunning = isMoving && isSprinting;
        UpdateMovementAnimations(isWalking, isRunning);

        // Jump
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            velocity.y = Mathf.Sqrt(
                jumpHeight * -2f * gravity
            );

            if (animator != null)
            {
                animator.SetTrigger("Jump");
            }
        }

        // Gravity
        velocity.y += gravity * Time.deltaTime;

        // Gabungkan gerak horizontal + vertikal dalam SATU Move() agar velocity X/Z tidak tertimpa 0
        Vector3 horizontalMove = move * currentSpeed;
        Vector3 totalMove = new Vector3(horizontalMove.x, velocity.y, horizontalMove.z);

        if (controller != null)
        {
            Vector3 posBefore = transform.position;
            controller.Move(totalMove * Time.deltaTime);

            if (Time.deltaTime > 0f)
            {
                Vector3 delta = transform.position - posBefore;
                actualHorizontalSpeed = new Vector3(delta.x, 0f, delta.z).magnitude / Time.deltaTime;
            }
            else
            {
                actualHorizontalSpeed = 0f;
            }
        }
        else
        {
            actualHorizontalSpeed = 0f;
        }
    }

    void UpdateMovementAnimations(bool isWalking, bool isRunning)
    {
        if (animator == null) return;

        animator.SetBool("isWalking", isWalking);
        animator.SetBool("isRunning", isRunning);
    }

    // Panggil dari script jatuh/hazard saat pemain mati
    public void TriggerDeath()
    {
        if (isDead) return;

        isDead = true;
        actualHorizontalSpeed = 0f;
        UpdateMovementAnimations(false, false);

        if (animator != null)
        {
            animator.ResetTrigger("Jump");
            animator.SetTrigger("Die");
        }
    }

    // Reset Movement
    public void ResetMovement()
    {
        velocity = Vector3.zero;
        actualHorizontalSpeed = 0f;
    }

    // Panggil saat respawn jika karakter ingin kembali hidup
    public void ResetDeath()
    {
        isDead = false;
        velocity = Vector3.zero;
        actualHorizontalSpeed = 0f;

        if (animator != null)
        {
            animator.ResetTrigger("Die");
            animator.Play("B_Idle", 0, 0f);
        }
    }
}