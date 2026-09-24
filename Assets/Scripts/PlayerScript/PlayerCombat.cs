using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCombat : MonoBehaviour
{
    static public PlayerCombat playerCombat;//Чтобы противники могли брать из свойств урон и уже его на себя зачислять

    [Header("Предметы для атаки")]
    [SerializeField] private Transform baton;
    [SerializeField] private TrailRenderer swingTrail;
    [SerializeField] private Transform sideHitBox;
    [SerializeField] private Transform upwardsHitBox;
    [SerializeField] private Transform gunPivot;
    [SerializeField] private Transform gun;
    [SerializeField] private Transform shootPoint;//////

    [Header("Управление")]
    [SerializeField] private InputActionReference attackAction;
    [SerializeField] private InputActionReference fireAction;

    [Header("Настройки удара")]
    [SerializeField] private float attackSpeed = 1f;
    [SerializeField] private float attackSensitivity = 0.17f;
    public int BatonDamage { get; private set; } = 2;

    [Header("Настройки выстрела")]
    [SerializeField] private float timeBeforeShoot = 0.3f;
    [SerializeField] private float fireCooldown = 1f;
    [SerializeField] private float aimSpeed = 4.12f;
    [SerializeField] private float recoilSpeed = 5.12f;
    public float FireDamage { get; private set; } = 3;

    [Header("Настройка анимации выстрела")]
    [SerializeField] private float startShootAngle = 47.7f;
    [SerializeField] private float startShootPosY = -0.27f;
    [SerializeField] private float startShootPosX = -0.95f;
    [SerializeField] private float recoilAngle = 61.4f;
    [SerializeField] private float recoilX = 0.94f;
    [SerializeField] private float recoilY = -0.22f;

    [Header("Настройки замаха удара влево\\вправо")]
    [SerializeField, Range(0f, 0.45f)] private float windUpSide = 0.45f;
    [SerializeField, Range(-0.45f, 0.45f)] private float swingMidSide = -0.368f;
    [SerializeField, Range(-0.45f, 0)] private float breakDownSide = -0.265f;
    [SerializeField, Range(0f, 180f)] private float windUpRotationSide = 90f;
    [SerializeField, Range(-180f, 180f)] private float swingMidRotationSide = -180f;
    [SerializeField, Range(-180f, 0f)] private float breakDownRotationSide = -106.7f;

    [Header("Настройки замаха удара вверх")]
    [SerializeField, Range(-0.45f, 0.45f)] private float windUpUpwards = -0.264f;
    [SerializeField, Range(-0.45f, 0.45f)] private float swingMidUpwards = 0.382f;
    [SerializeField, Range(-0.45f, 0.45f)] private float breakDownUpwards = 0.45f;
    [SerializeField, Range(-180f, 180f)] private float windUpRotationUpwards = 36f;
    [SerializeField, Range(-180f, 180f)] private float swingMidRotationUpwards = -140f;
    [SerializeField, Range(-180f, 180f)] private float breakDownRotationUpwards = -180f;

    private enum ShootStates { Hidden, Aim, Fire, Wait };
    private ShootStates shootState = ShootStates.Hidden;
    private ShootScript shootScript;
    private AbilityManager abilityManager;
    private PlayerMove playerMove;
    private float lastAttackBatonTime = -1f;
    private float attackTime;
    private bool isAttacking;
    private bool isAttackingUpwards;
    private float currentAngle;
    private float aimStartAngle;
    private Vector3 baseLocalPos;
    private float fireTime;
    private float fireTimeCooldown;

    private void OnEnable()
    {
        attackAction.action.Enable();
    }
    private void OnDisable()
    {
        attackAction.action.Disable();
    }

    private void Awake()
    {
        abilityManager = GetComponent<AbilityManager>();
        playerMove = GetComponent<PlayerMove>();
        shootScript = GetComponent<ShootScript>();
        baseLocalPos = gun.localPosition;
        playerCombat = this;
    }

    private void Update()
    {
        if (attackAction.action.WasPressedThisFrame())
        {
            lastAttackBatonTime = Time.time;
        }
        FireAction();
    }

    private void FixedUpdate()
    {
        if (attackTime > 0)
        {
            attackTime -= Time.fixedDeltaTime * attackSpeed;
            if (attackTime <= 0)
            {
                EndAttack();
                isAttacking = false;
                isAttackingUpwards = false;
                playerMove.SideLock = false;
            }
        }
        else if (Time.time - lastAttackBatonTime <= attackSensitivity && playerMove.CurrentMove.normalized.y != 0f)
        {
            attackTime = 1f;
            swingTrail.Clear();
            isAttackingUpwards = true;
            lastAttackBatonTime = -1f;
            playerMove.SideLock = true;
        }
        else if (Time.time - lastAttackBatonTime <= attackSensitivity)
        {
            attackTime = 1f;
            swingTrail.Clear();
            isAttacking = true;
            lastAttackBatonTime = -1f;
            playerMove.SideLock = true;
        }

        if (isAttacking)
        {
            AttackAction();
        }
        if (isAttackingUpwards)
        {
            UpAttackAction();
        }
    }

    private void AttackAction()
    {
        float t = 1f - attackTime;

        baton.localPosition = new Vector3(0.595f, 0f);

        if (t < 0.3f)
        {
            baton.gameObject.SetActive(true);
            swingTrail.emitting = false;
            sideHitBox.gameObject.SetActive(false);
            float buf = t / 0.3f;

            baton.localRotation = Quaternion.Euler(0, 0, Mathf.Lerp(0f, windUpRotationSide, buf));

            Vector3 posBuf = baton.localPosition;
            posBuf.y = Mathf.Lerp(0.1f, windUpSide, buf);
            baton.localPosition = posBuf;
        }
        else if (t < 0.7f)
        {
            swingTrail.emitting = true;
            sideHitBox.gameObject.SetActive(true);
            float buf = (t - 0.3f) / 0.4f;

            baton.localRotation = Quaternion.Euler(0, 0, Mathf.Lerp(windUpRotationSide, swingMidRotationSide, Mathf.Pow(buf, 3f)));

            Vector3 posBuf = baton.localPosition;
            posBuf.y = Mathf.Lerp(windUpSide, swingMidSide, Mathf.Pow(buf, 3f));
            baton.localPosition = posBuf;
        }
        else
        {
            swingTrail.emitting = false;
            sideHitBox.gameObject.SetActive(false);
            float buf = (t - 0.7f) / 0.3f;
            float easingBuf = 1f - (1f - buf) * (1f - buf);

            baton.localRotation = Quaternion.Euler(0, 0, Mathf.Lerp(swingMidRotationSide, breakDownRotationSide, easingBuf));

            Vector3 posBuf = baton.localPosition;
            posBuf.y = Mathf.Lerp(swingMidSide, breakDownSide, easingBuf);
            baton.localPosition = posBuf;
        }
    }

    private void UpAttackAction()
    {
        float t = 1f - attackTime;

        baton.localPosition = new Vector3(0f, 0.595f);

        if (t < 0.3f)
        {
            baton.gameObject.SetActive(true);
            swingTrail.emitting = false;
            upwardsHitBox.gameObject.SetActive(false);
            float buf = t / 0.3f;

            baton.localRotation = Quaternion.Euler(0, 0, Mathf.Lerp(90f, windUpRotationUpwards + 90f, buf));

            Vector3 posBuf = baton.localPosition;
            posBuf.x = Mathf.Lerp(0.1f, windUpUpwards, buf);
            baton.localPosition = posBuf;
        }
        else if (t < 0.7f)
        {
            swingTrail.emitting = true;
            upwardsHitBox.gameObject.SetActive(true);
            float buf = (t - 0.3f) / 0.4f;

            baton.localRotation = Quaternion.Euler(0, 0, Mathf.Lerp(windUpRotationUpwards + 90f, swingMidRotationUpwards + 90f, Mathf.Pow(buf, 3f)));

            Vector3 posBuf = baton.localPosition;
            posBuf.x = Mathf.Lerp(windUpUpwards, swingMidUpwards, Mathf.Pow(buf, 3f));
            baton.localPosition = posBuf;
        }
        else
        {
            swingTrail.emitting = false;
            upwardsHitBox.gameObject.SetActive(false);
            float buf = (t - 0.7f) / 0.3f;
            float easingBuf = 1f - (1f - buf) * (1f - buf);

            baton.localRotation = Quaternion.Euler(0, 0, Mathf.Lerp(swingMidRotationUpwards + 90f, breakDownRotationUpwards + 90f, easingBuf));

            Vector3 posBuf = baton.localPosition;
            posBuf.x = Mathf.Lerp(swingMidUpwards, breakDownUpwards, easingBuf);
            baton.localPosition = posBuf;
        }
    }
    private void EndAttack()
    {
        baton.gameObject.SetActive(false);

        Vector3 posBuf = baton.localPosition;
        posBuf.y = 0.1f;
        baton.localPosition = posBuf;
        baton.localRotation = Quaternion.identity;
    }
    private void FireAction()
    {
        if (!abilityManager.CanFiring) return;

        Vector2 mouseCurPos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        float mouseAngle = Mathf.Atan2(mouseCurPos.y - gunPivot.position.y, mouseCurPos.x - gunPivot.position.x) * Mathf.Rad2Deg;

        fireTimeCooldown = Mathf.Max(0f, fireTimeCooldown - Time.deltaTime);

        switch (shootState)
        {
            case ShootStates.Hidden:
                {
                    if (fireAction.action.WasPressedThisFrame() && fireTimeCooldown == 0)
                    {
                        shootState = ShootStates.Aim;
                        fireTime = 1f;
                        aimStartAngle = mouseAngle - startShootAngle * checkSide(mouseAngle);
                        currentAngle = aimStartAngle;
                        gun.gameObject.SetActive(true);
                        gunPivot.localRotation = Quaternion.Euler(0f, 0f, currentAngle);
                        gun.localPosition = Vector3.zero;
                        FlipGun();
                    }
                    break;
                }
            case ShootStates.Aim:
                {
                    fireTime -= Time.deltaTime * aimSpeed;
                    float buf = 1f - fireTime;
                    float easeInBuf = Mathf.Pow(buf, 2f);

                    currentAngle = Mathf.Lerp(aimStartAngle, mouseAngle, easeInBuf);
                    gunPivot.localRotation = Quaternion.Euler(0f, 0f, currentAngle);
                    gun.localPosition = Vector3.Lerp(new Vector3(0.819f + startShootPosX, startShootPosY), baseLocalPos, easeInBuf);
                    FlipGun();

                    if (buf >= 1f)
                    {
                        fireTime = timeBeforeShoot;
                        shootState = ShootStates.Wait;
                    }
                    break;
                }

            case ShootStates.Wait:
                {
                    fireTime -= Time.deltaTime;
                    float buf = timeBeforeShoot - fireTime;

                    if (buf >= timeBeforeShoot)
                    {
                        shootScript.Shoot(shootPoint);
                        fireTime = 1f;
                        shootState = ShootStates.Fire;
                    }
                    break;
                }

            case ShootStates.Fire:
                {
                    fireTime -= Time.deltaTime * recoilSpeed;
                    float buf = 1f - fireTime;
                    float easeOutBuf = 1f - Mathf.Pow(1f - buf, 3f);

                    gun.localPosition = baseLocalPos + new Vector3(-1f * recoilX * easeOutBuf, -1f * recoilY * easeOutBuf);
                    gunPivot.localRotation = Quaternion.Euler(0, 0, currentAngle + recoilAngle * easeOutBuf * checkSide(currentAngle));

                    if (easeOutBuf >= 1f)
                    {
                        gun.gameObject.SetActive(false);
                        shootState = ShootStates.Hidden;
                        fireTimeCooldown = fireCooldown;
                    }
                    break;
                }
        }
    }
    private float checkSide(float angle) => Mathf.Abs(angle) > 90f ? -0.68f : 0.68f;
    private void FlipGun()
    {
        Vector3 buf = gun.localScale;
        buf.y = Mathf.Abs(currentAngle) > 90f ? -0.68f : 0.68f;
        gun.localScale = buf;
    }
}
