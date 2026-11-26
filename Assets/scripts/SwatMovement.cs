
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class SwatMovement : MonoBehaviour
{
    private CharacterController controller;
    private Animator animator;

    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    public float sprintSpeed = 8f;
    public float gravity = -9.81f;
    public float jumpHeight = 1.2f;

    private Vector3 velocity;
    private bool isGrounded;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponentInChildren<Animator>();
    }

    void Update()
    {
        if (Keyboard.current == null) return;

        // Ground Check
        isGrounded = controller.isGrounded;

        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        // Input WASD
        float moveX = 0f;
        float moveZ = 0f;

        if (Keyboard.current.wKey.isPressed) moveZ++;
        if (Keyboard.current.sKey.isPressed) moveZ--;
        if (Keyboard.current.dKey.isPressed) moveX++;
        if (Keyboard.current.aKey.isPressed) moveX--;

        Vector3 move = new Vector3(moveX, 0, moveZ).normalized;

        // Sprint
        bool isSprinting =
            Keyboard.current.leftShiftKey.isPressed;

        float currentSpeed = isSprinting
            ? sprintSpeed
            : moveSpeed;

        // Movement
        controller.Move(
            move * currentSpeed * Time.deltaTime
        );

        // Character Rotation
        if (move.magnitude > 0.1f)
        {
            Quaternion targetRotation =
                Quaternion.LookRotation(move);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                10f * Time.deltaTime
            );
        }

        // Animation
        if (animator != null)
        {
            animator.SetFloat("Speed", move.magnitude);
            animator.SetBool(
                "IsCrouching",
                Keyboard.current.leftCtrlKey.isPressed
            );
        }

        // Jump
        if (Keyboard.current.spaceKey.wasPressedThisFrame
            && isGrounded)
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

        controller.Move(
            velocity * Time.deltaTime
        );
    }
}
