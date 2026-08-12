using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class PlayerMovement : MonoBehaviour
{
    // =========================================================
    // MOVEMENT
    // =========================================================

    [Header("Movement")]
    public float walkSpeed = 5f;
    public float runSpeed = 10f;


    // =========================================================
    // JUMP
    // =========================================================

    [Header("Jump")]
    public float jumpHeight = 2f;
    public float gravity = -9.81f;


    // =========================================================
    // REFERENCES
    // =========================================================

    [Header("References")]
    public CharacterController characterController;
    public Transform cameraTransform;
    public Animator animator;


    // =========================================================
    // INPUT
    // =========================================================

    [Header("Input")]
    public InputAction moveAction;
    public InputAction jumpAction;
    public InputAction attackAction;


    // =========================================================
    // ATTACK
    // =========================================================

    [Header("Attack")]
    public float attackCooldown = 0.5f;

    [Tooltip("Khoảng cách Player có thể đánh trúng Enemy")]
    public float attackRange = 2f;

    [Tooltip("Sát thương mỗi đòn")]
    public int attackDamage = 20;

    [Tooltip("Thời gian từ lúc bắt đầu animation đến lúc kiếm chém trúng")]
    public float attackHitDelay = 0.15f;


    // =========================================================
    // ENEMY DETECTION
    // =========================================================

    [Header("Attack Detection")]
    public LayerMask enemyLayer;


    // =========================================================
    // SWORD SOUND
    // =========================================================

    [Header("Sword Sound")]
    public AudioSource audioSource;

    public AudioClip swordSlashSound;


    // =========================================================
    // PRIVATE VARIABLES
    // =========================================================

    private Vector3 velocity;

    private float lastAttackTime = -999f;

    private bool isAttacking = false;


    // =========================================================
    // ENABLE / DISABLE
    // =========================================================

    private void OnEnable()
    {
        moveAction.Enable();
        jumpAction.Enable();
        attackAction.Enable();
    }

    private void OnDisable()
    {
        moveAction.Disable();
        jumpAction.Disable();
        attackAction.Disable();
    }


    // =========================================================
    // UPDATE
    // =========================================================

    private void Update()
    {
        Move();

        Jump();

        Gravity();

        UpdateAnimator();

        Attack();
    }


    // =========================================================
    // MOVEMENT
    // =========================================================

    void Move()
    {
        // Nếu đang đánh thì vẫn cho phép di chuyển
        Vector2 input = moveAction.ReadValue<Vector2>();

        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;

        forward.y = 0;
        right.y = 0;

        forward.Normalize();
        right.Normalize();

        Vector3 move =
            forward * input.y +
            right * input.x;

        float speed;

        if (Keyboard.current != null &&
            Keyboard.current.leftShiftKey.isPressed)
        {
            speed = runSpeed;
        }
        else
        {
            speed = walkSpeed;
        }

        characterController.Move(
            move * speed * Time.deltaTime
        );
    }


    // =========================================================
    // JUMP
    // =========================================================

    void Jump()
    {
        if (jumpAction.triggered &&
            characterController.isGrounded &&
            !isAttacking)
        {
            velocity.y =
                Mathf.Sqrt(
                    jumpHeight * -2f * gravity
                );

            if (animator != null)
            {
                animator.SetTrigger("Jump");
            }
        }
    }


    // =========================================================
    // GRAVITY
    // =========================================================

    void Gravity()
    {
        if (characterController.isGrounded &&
            velocity.y < 0)
        {
            velocity.y = -2f;
        }

        velocity.y += gravity * Time.deltaTime;

        characterController.Move(
            velocity * Time.deltaTime
        );
    }


    // =========================================================
    // ATTACK
    // =========================================================

    void Attack()
    {
        // Không bấm chuột trái
        if (!attackAction.WasPressedThisFrame())
            return;


        // Chưa đủ 0.5 giây
        if (Time.time - lastAttackTime < attackCooldown)
            return;


        // Lưu thời gian đánh
        lastAttackTime = Time.time;


        Debug.Log("⚔️ PLAYER THỰC HIỆN ĐÒN ĐÁNH!");


        // Không cho chạy nhiều Coroutine attack cùng lúc
        if (isAttacking)
            return;


        StartCoroutine(AttackCoroutine());
    }


    // =========================================================
    // ATTACK COROUTINE
    // =========================================================

    IEnumerator AttackCoroutine()
    {
        isAttacking = true;


        // -----------------------------------------------------
        // CHẠY ANIMATION
        // -----------------------------------------------------

        if (animator != null)
        {
            animator.SetTrigger("Attack");
        }


        // -----------------------------------------------------
        // CHỜ ĐẾN LÚC KIẾM CHÉM
        // -----------------------------------------------------

        yield return new WaitForSeconds(attackHitDelay);


        // -----------------------------------------------------
        // PHÁT ÂM THANH KIẾM
        // -----------------------------------------------------

        PlaySwordSound();


        // -----------------------------------------------------
        // GÂY DAMAGE
        // -----------------------------------------------------

        DoDamage();


        // -----------------------------------------------------
        // CHỜ MỘT CHÚT CHO ANIMATION
        // -----------------------------------------------------

        yield return new WaitForSeconds(0.2f);


        isAttacking = false;
    }


    // =========================================================
    // SWORD SOUND
    // =========================================================

    void PlaySwordSound()
    {
        if (audioSource == null)
        {
            Debug.LogWarning(
                "⚠️ Chưa gán AudioSource cho Player!"
            );

            return;
        }

        if (swordSlashSound == null)
        {
            Debug.LogWarning(
                "⚠️ Chưa gán Sword Slash Sound!"
            );

            return;
        }


        audioSource.PlayOneShot(
            swordSlashSound
        );
    }


    // =========================================================
    // DAMAGE ENEMY
    // =========================================================

    void DoDamage()
    {
        // Điểm bắt đầu của Ray
        Vector3 origin =
            transform.position +
            Vector3.up * 1f;


        RaycastHit hit;


        Debug.Log(
            "🔵 Đang kiểm tra Enemy phía trước..."
        );


        // -----------------------------------------------------
        // RAYCAST
        // -----------------------------------------------------

        if (Physics.Raycast(
            origin,
            transform.forward,
            out hit,
            attackRange,
            enemyLayer))
        {
            Debug.Log(
                "💥 ĐÁNH TRÚNG ENEMY: " +
                hit.collider.name
            );


            // Tìm EnemyHealth ở object cha
            EnemyHealth enemy =
                hit.collider.GetComponentInParent<EnemyHealth>();


            if (enemy != null)
            {
                enemy.TakeDamage(attackDamage);


                Debug.Log(
                    "🩸 Enemy bị trừ " +
                    attackDamage +
                    " HP!"
                );
            }
            else
            {
                Debug.LogWarning(
                    "⚠️ Đã Raycast trúng object Enemy " +
                    "nhưng không tìm thấy EnemyHealth!"
                );
            }
        }
        else
        {
            Debug.Log(
                "❌ Đòn đánh không trúng Enemy!"
            );
        }


        // -----------------------------------------------------
        // HIỆN RAY TRONG SCENE
        // -----------------------------------------------------

        Debug.DrawRay(
            origin,
            transform.forward * attackRange,
            Color.red,
            0.5f
        );
    }


    // =========================================================
    // ANIMATION
    // =========================================================

    void UpdateAnimator()
    {
        if (animator == null)
            return;


        Vector2 input =
            moveAction.ReadValue<Vector2>();


        // Animation chạy
        animator.SetFloat(
            "move",
            input.magnitude
        );


        // Animation grounded
        animator.SetBool(
            "Grounded",
            characterController.isGrounded
        );
    }
}