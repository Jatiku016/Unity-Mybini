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

    void Update()
    {
        if (isDead)
        {
            UpdateMovementAnimations(false, false);
            return;
        }

        // Ground Check
        isGrounded = Physics.CheckSphere(
            groundCheck.position,
            groundDistance,
            groundMask
        );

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
        animator.SetBool("isGrounded", isGrounded);

        // Apply Movement
        controller.Move(
            move * currentSpeed * Time.deltaTime
        );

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

        controller.Move(velocity * Time.deltaTime);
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
    }

    // Panggil saat respawn jika karakter ingin kembali hidup
    public void ResetDeath()
    {
        isDead = false;
        velocity = Vector3.zero;

        if (animator != null)
        {
            animator.ResetTrigger("Die");
            animator.Play("B_Idle", 0, 0f);
        }
    }
}