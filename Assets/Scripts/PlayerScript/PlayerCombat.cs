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

    [Header("Управление")]
    [SerializeField] private InputActionReference attackAction;
    [SerializeField] private InputActionReference fireAction;

    [Header("Настройки характеристик")]
    [SerializeField] private float attackSpeed = 1f;
    [SerializeField] private float attackSensitivity = 0.17f;
    [SerializeField] private float aimSpeed = 2000f;
    [SerializeField] private float recoilReturnSpeed = 1f;
    [SerializeField] private float maxRecoil = 1f;
    [SerializeField] private float fireSensitivity = 0.17f;
    [SerializeField] private float fireSpeed = 1f;
    [SerializeField] private float fireCooldown = 1f;
    public float FireDamage { get; private set; }
    public float BatonDamage { get; private set; }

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

    private AbilityManager abilityManager;
    private PlayerMove playerMove;
    private float lastAttackBatonTime = -1f;
    private float attackTime;
    private bool isAttacking;
    private bool isAttackingUpwards;
    private float currentAngle;
    private float recoil;
    private Vector3 localPos;
    private float lastFireTime = -1f;
    private float fireTime;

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
        playerCombat = this;
    }

    private void Update()
    {
        if (abilityManager.Firing)
        {
            Vector2 mouseCurPos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            Vector2 direction = (mouseCurPos - (Vector2)gunPivot.position).normalized;
            float targetAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

            currentAngle = Mathf.MoveTowardsAngle(currentAngle, targetAngle, aimSpeed * Time.deltaTime);
            gunPivot.localRotation = Quaternion.Euler(0, 0, currentAngle);

            gun.localScale = new Vector3(1f, Mathf.Abs(currentAngle) > 90f ? -1f : 1f, 1f);

            recoil = Mathf.MoveTowards(recoil, 0f, recoilReturnSpeed * Time.deltaTime);
            gun.localPosition = localPos + new Vector3(-recoil + 0.819f, 0f, 0f);
        }

        if (attackAction.action.WasPressedThisFrame())
        {
            lastAttackBatonTime = Time.time;
        }
        if (attackAction.action.WasPressedThisFrame())
        {
            lastFireTime = Time.time;
        }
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
        else if (Time.time - lastAttackBatonTime <= attackSensitivity && playerMove.CurrentMove.normalized.y == 1f)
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


        if (fireTime > 0)
        {
            fireTime -= Time.fixedDeltaTime * fireSpeed;
            if (fireTime <= 0)
            {
                gun.gameObject.SetActive(false);
            }
        }
        else if (Time.time - lastFireTime <= fireSensitivity)
        {
            lastFireTime = -1f;
            fireTime = fireCooldown;
            FireAttack();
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
    private void FireAttack()
    {
        gun.gameObject.SetActive(true);
        recoil = maxRecoil;
    }
}
