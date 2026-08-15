using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class PlayerMove : MonoBehaviour
{
    [Header("Управление")]
    [SerializeField] private InputActionReference Jump;
    [SerializeField] private InputActionReference Movement;
    [Header("Настройки персонажа")]
    [SerializeField] private float coyoteTime = 0.12f;
    [SerializeField] private float jumpSensitivity = 0.17f;
    [SerializeField] private float speed = 1f;
    [SerializeField] private float jumpPower = 1f;
    [Header("Проверка на приземление")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.2f;
    [SerializeField] private LayerMask groundLayer;

    private Vector2 CurrentMove;
    private float lastGroundTime = -1f;
    private float lastJumpTime = -1f;
    private Rigidbody2D rb;
    private bool isOnGround;

    private void OnEnable()
    {
        Jump.action.Enable();
        Movement.action.Enable();
    }

    private void OnDisable()
    {
        Jump.action.Disable();
        Movement.action.Disable();
    }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {

    }

    void Update()
    {
        CurrentMove = Movement.action.ReadValue<Vector2>();

        if (Jump.action.WasPressedThisFrame())
        {
            lastJumpTime = Time.time;
        }
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(CurrentMove.x * speed * 5, rb.linearVelocity.y);

        isOnGround = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        if (isOnGround)
        {
            lastGroundTime = Time.fixedTime;
        }

        bool isJumping = Time.fixedTime - lastJumpTime <= jumpSensitivity;
        bool coyoteJump = isOnGround || (Time.fixedTime - lastGroundTime <= coyoteTime);

        if(isJumping && coyoteJump)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpPower * 5);
            lastJumpTime = -1f;
            lastGroundTime = -1f;
        }
    }

}
