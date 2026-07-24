using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    public float walkSpeed = 5f;
    public float runSpeed = 10f;
    public float jumpHeight = 2f;
    public float gravity = -9.81f;

    public CharacterController characterController;
    public InputAction moveAction;
    public InputAction jumpAction;
    public Animator animator;

    private Vector3 velocity;

    void OnEnable()
    {
        moveAction.Enable();
        jumpAction.Enable();
    }

    void OnDisable()
    {
        moveAction.Disable();
        jumpAction.Disable();
    }
    

    void Update()
    {
        if (jumpAction.triggered)
        {
         Debug.Log("Jump Pressed");
        }
        // Di chuyển
        Vector2 input = moveAction.ReadValue<Vector2>();

        float currentSpeed = Keyboard.current.leftShiftKey.isPressed ? runSpeed : walkSpeed;

        Vector3 move = transform.forward * input.y + transform.right * input.x;
        characterController.Move(move * currentSpeed * Time.deltaTime);

        animator.SetFloat("move", input.magnitude);

        // Giữ player bám mặt đất
        if (characterController.isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        // Nhảy
        if (jumpAction.triggered && characterController.isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);

            animator.SetTrigger("Jump");
        }
        animator.SetBool("Grounded", characterController.isGrounded);

        // Trọng lực
        velocity.y += gravity * Time.deltaTime;

        // Áp dụng chuyển động theo trục Y
        characterController.Move(velocity * Time.deltaTime);
    }
}