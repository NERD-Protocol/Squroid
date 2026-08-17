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
    [SerializeField] private float dashSensitivity = 0.17f;
    [SerializeField] private float dashCooldown = 1f;
    [SerializeField] private float dashDuration = 0.3f;
    [Header("Проверка на приземление")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.2f;
    [SerializeField] private LayerMask groundLayer;

    private AbilityManager abilityManager;
    private Rigidbody2D rb;
    private float lastGroundTime = -1f;
    private float lastJumpTime = -1f;
    private int doubleJumpCounter;
    private bool isOnGround;
    private float lastDashTime = -1f;
    private float dashTimer;
    private float dashCooldownTimer;

    public Vector2 CurrentMove { get; private set; }
    public Vector2 CurrentFacing { get; private set; }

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

    void Update()
    {
        if (Movement.action.ReadValue<Vector2>() == Vector2.zero)
            CurrentFacing = CurrentMove;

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
        if (dashTimer > 0f)
        {
            dashTimer -= Time.fixedDeltaTime;
            if (dashTimer <= 0f)
            {
                rb.gravityScale = 1f;
                rb.linearVelocity = Vector2.zero;
            }
        }
        else
        {
            dashCooldownTimer = Mathf.Max(0f, dashCooldownTimer - Time.fixedDeltaTime);

            //Код на ходьбу
            rb.linearVelocity = new Vector2(CurrentMove.x * speed * 5, rb.linearVelocity.y);

            //Код на прыжок (там вместе с двойным прыжком)
            isOnGround = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

            if (isOnGround)
            {
                lastGroundTime = Time.fixedTime;
                doubleJumpCounter = 1;
            }

            if (Time.time - lastJumpTime <= jumpSensitivity) //прыгает он сейчас или нет
            {
                if (isOnGround || (Time.fixedTime - lastGroundTime <= coyoteTime))//срабатывает только если игрок на земле или если небольшая задержка после прыжка не просрочлась
                {
                    JumpAction();
                    lastJumpTime = -1f;
                    lastGroundTime = -1f;
                }
                else if ((doubleJumpCounter > 0) && abilityManager.DoubleJump)//сработает только после первого прыжка и если есть возможность на второй доп. прыжок
                    {
                        JumpAction();
                        doubleJumpCounter = 0;
                        lastJumpTime = -1f;
                    }

            }
            //Конец кода на прыжок

            if (abilityManager.Dash && Time.time - lastDashTime <= dashSensitivity && dashCooldownTimer == 0)
            {
                rb.gravityScale = 0f;
                DashAction();
                dashTimer = dashDuration;
                dashCooldownTimer = dashCooldown;
                lastDashTime = -1f;
            }
        }
    }

    private void JumpAction() => rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpPower * 5);

    private void DashAction()
    {
        //Vector2 dashDuraction = CurrentMove != Vector2.zero ? CurrentMove.normalized : Vector2.right;
        //rb.linearVelocity = dashDuraction * dashPower;

        rb.linearVelocity = (CurrentMove != Vector2.zero ? CurrentMove.normalized : Vector2.right) * dashPower;
    }
}
