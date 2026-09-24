using UnityEngine;
using UnityEngine.InputSystem;

//ПРИМЕЧАНИЕ
//следовало бы очистить данный скрипт, потому что там есть некоторые бесполезные штуки, которые я думал что помогут.
//всё ещё руки не дотянулись...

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
    [SerializeField] private float walkSoundFriquency = 0.4f;
    [Header("Проверка на приземление")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.2f;
    [SerializeField] private LayerMask groundLayer;

    [Header("Управление моделью")]
    [SerializeField] private Transform model;
    [SerializeField] private TrailRenderer dashTrail;

    private AbilityManager abilityManager;
    private Rigidbody2D rb;
    private float lastGroundTime = -1f;
    private float lastJumpTime = -1f;
    private int doubleJumpCounter;
    private bool isOnGround;
    private float lastDashTime = -1f;
    private float walkSoundTime = -1f;
    private float dashTimer;
    private float dashCooldownTimer;
    private bool touchingWall;
    private Vector2 normalMap;
    public Vector2 CurrentMove { get; private set; }
    public int Side { get; private set; } = 1;
    public bool SideLock { get; set; } = false;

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
        CurrentMove = Movement.action.ReadValue<Vector2>();

        if (!SideLock && CurrentMove.x != 0f)
        {
            model.transform.localScale = new Vector3((CurrentMove.x > 0 ? 1f : -1f), 1f, 1f);
        }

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
                dashTrail.emitting = false;
            }
        }
        else
        {
            dashCooldownTimer = Mathf.Max(0f, dashCooldownTimer - Time.fixedDeltaTime);
            walkSoundTime -= Time.fixedDeltaTime;

            //Код на ходьбу
            rb.linearVelocity = new Vector2(CurrentMove.x * speed * 5, rb.linearVelocity.y);
            if (isOnGround && CurrentMove != Vector2.zero && walkSoundTime <= 0)
            {
                walkSoundTime = walkSoundFriquency;
                SoundScriptManager.instance.WalkSound();
            }


            if (touchingWall && !isOnGround)
            {
                Vector2 velocity = rb.linearVelocity;
                float wallNormal = Vector2.Dot(velocity, normalMap);

                if (wallNormal < 0f)
                {
                    velocity -= wallNormal * normalMap;
                    rb.linearVelocity = velocity;
                }
            }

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
                    SoundScriptManager.instance.JumpSound();
                    lastJumpTime = -1f;
                    lastGroundTime = -1f;
                }
                else if ((doubleJumpCounter > 0) && abilityManager.DoubleJump)//сработает только после первого прыжка и если есть возможность на второй доп. прыжок
                {
                    JumpAction();
                    SoundScriptManager.instance.DoubleJumpSound();
                    ParticleSystemManager.particleManager.SpawnParticle(transform.position, Vector2.down, ParticleSystemManager.ParticleModes.DoubleJumpParticle);
                    doubleJumpCounter = 0;
                    lastJumpTime = -1f;
                }

            }
            //Конец кода на прыжок

            if (abilityManager.Dash && Time.time - lastDashTime <= dashSensitivity && dashCooldownTimer == 0)
            {
                rb.gravityScale = 0f;
                DashAction();
                SoundScriptManager.instance.DashSound();
                dashTrail.emitting = true;
                dashTimer = dashDuration;
                dashCooldownTimer = dashCooldown;
                lastDashTime = -1f;
            }
        }
        touchingWall = false;
    }

    private void JumpAction()
    {

        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpPower * 5);
    }

    private void DashAction()
    {
        rb.linearVelocity = (CurrentMove != Vector2.zero ? CurrentMove.normalized : Vector2.right) * dashPower;
    }
    private void OnCollisionStay2D(Collision2D collision)
    {
        foreach (ContactPoint2D contact in collision.contacts)
        {
            if (Mathf.Abs(contact.normal.x) > 0.5f)
            {
                touchingWall = true;
                normalMap = contact.normal;
            }
        }
    }
}
