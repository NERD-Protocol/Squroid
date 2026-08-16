using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMove : MonoBehaviour
{
    [Header("Управление")]
    [SerializeField] private InputActionReference Jump;
    [SerializeField] private InputActionReference Movement;
    [SerializeField] private InputActionReference Dash;
    [Header("Настройки персонажа")]
    [SerializeField] private float coyoteTime = 0.12f;
    [SerializeField] private float jumpSensitivity = 0.17f;
    [SerializeField] private float speed = 1f;
    [SerializeField] private float jumpPower = 1f;
    [SerializeField] private float dashPower = 1f;
    [SerializeField] private float dashSensitivity = 1f;
    [SerializeField] private float dashCooldown = 1f;
    [Header("Проверка на приземление")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.2f;
    [SerializeField] private LayerMask groundLayer;

    private Vector2 CurrentMove;
    private float lastGroundTime = -1f;
    private float lastJumpTime = -1f;
    private float lastDashTime = -1f;
    private float dashCooldownBuffer = -1f;
    private Rigidbody2D rb;
    private bool isOnGround;
    private int doubleJumpCounter;
    private AbilityManager abilityManager;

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
        abilityManager = GetComponent<AbilityManager>();
    }

    void Start()
    {

    }

    void Update()
    {
        CurrentMove = Movement.action.ReadValue<Vector2>();

        if (Dash.action.WasPressedThisFrame())
        {
            lastDashTime = Time.time;
        }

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
            doubleJumpCounter = 1;
        }

        bool isJumping = Time.fixedTime - lastJumpTime <= jumpSensitivity;
        bool coyoteJump = isOnGround || (Time.fixedTime - lastGroundTime <= coyoteTime);

        if (isJumping)
        {
            if (coyoteJump)
            {
                JumpAction();
                lastJumpTime = -1f;
                lastGroundTime = -1f;
            }
            else
            {
                if ((doubleJumpCounter > 0) && abilityManager.DoubleJump)
                {
                    JumpAction();
                    doubleJumpCounter = 0;
                    lastJumpTime = -1f;
                }
            }
        }

        bool isDashing = Time.fixedTime - lastDashTime <= dashSensitivity;

        if (dashCooldownBuffer > 0)
        {
            dashCooldownBuffer -= Time.fixedDeltaTime;
            isDashing = false;
        }

        if (isDashing && dashCooldownBuffer <= 0)
        {
            DashAction();
            lastDashTime = -1f;
            dashCooldownBuffer = dashCooldown;
        }


    }

    private void JumpAction() => rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpPower * 5);

    private void DashAction()
    {
        rb.gravityScale = 0f;
        rb.linearVelocity = new Vector2(CurrentMove.x * dashPower, CurrentMove.y * dashPower);
        rb.gravityScale = 1f;
    }
}
