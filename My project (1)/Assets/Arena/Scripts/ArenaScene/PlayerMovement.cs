using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("��������")]
    public float moveSpeed = 8f;
    public float sprintSpeed = 14f;
    public float crouchSpeed = 4f;

    [Header("������")]
    public float jumpForce = 7f;
    public float gravityMultiplier = 3f;

    [Header("����������")]
    public float crouchHeight = 0.5f;
    public float normalHeight = 2f;

    private Rigidbody rb;
    private Vector3 moveDirection;
    private Camera mainCamera;
    private CapsuleCollider col;
    private bool isGrounded;
    private bool isCrouching;
    private float currentSpeed;

    public float CurrentSpeed => moveDirection.magnitude > 0.1f ? currentSpeed : 0f;
    public bool IsGrounded => isGrounded;
    public Vector3 MoveDirection => moveDirection;

    [Header("�������")]
    public float deathYLevel = -20f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        mainCamera = Camera.main;
        col = GetComponent<CapsuleCollider>();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        CheckGrounded();
        HandleMovement();
        HandleJump();
        HandleCrouch();
        CheckFallDeath();
    }

    void FixedUpdate()
    {
        rb.MovePosition(rb.position + moveDirection * currentSpeed * Time.fixedDeltaTime);

        // ����������� ���������� ����� ������ ��� ������
        if (!isGrounded)
        {
            rb.AddForce(Vector3.down * gravityMultiplier, ForceMode.Acceleration);
        }
    }

    void CheckGrounded()
    {
        isGrounded = Physics.Raycast(transform.position, Vector3.down, 1.2f);
    }

    void HandleMovement()
    {
        float horizontal = 0f;
        float vertical = 0f;

        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) horizontal = -1f;
        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) horizontal = 1f;
        if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) vertical = -1f;
        if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) vertical = 1f;

        Vector3 camForward = mainCamera.transform.forward;
        Vector3 camRight = mainCamera.transform.right;
        camForward.y = 0f;
        camRight.y = 0f;

        moveDirection = (camForward * vertical + camRight * horizontal).normalized;

        currentSpeed = moveSpeed;
        if (Keyboard.current.leftShiftKey.isPressed && !isCrouching) currentSpeed = sprintSpeed;
        if (isCrouching) currentSpeed = crouchSpeed;
    }

    void HandleJump()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame && isGrounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }
    }

    void HandleCrouch()
    {
        if (Keyboard.current.leftCtrlKey.wasPressedThisFrame)
        {
            isCrouching = !isCrouching;
            col.height = isCrouching ? crouchHeight : normalHeight;
            col.center = isCrouching ? new Vector3(0, -0.5f, 0) : Vector3.zero;
        }
    }

    void CheckFallDeath()
    {
        if (transform.position.y < deathYLevel)
        {
            Health health = GetComponent<Health>();
            if (health != null)
            {
                health.TakeDamage(health.maxHealth);
            }
        }
    }
}