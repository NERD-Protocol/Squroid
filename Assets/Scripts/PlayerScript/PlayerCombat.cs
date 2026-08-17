using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCombat : MonoBehaviour
{
    static public PlayerCombat playerCombat;//Чтобы противники могли брать из свойств урон и уже его на себя зачислять

    [Header("Предметы для атаки")]
    [SerializeField] private Transform baton;
    [SerializeField] private TrailRenderer swingTrail;
    [SerializeField] private Transform sideHitBox;

    [Header("Управление")]
    [SerializeField] private InputActionReference attackAction;

    [Header("Настройки характеристик")]
    [SerializeField] private float attackSpeed = 1f;
    [SerializeField] private float attackSensitivity = 0.17f;
    public float batonDamage { get; private set; }

    [Header("Настройки замаха удара")]
    [SerializeField, Range(0f, 0.45f)] private float windUp = 0.3f;
    [SerializeField, Range(-0.45f, 0.45f)] private float swingMid = -0.15f;
    [SerializeField, Range(-0.45f, 0)] private float breakDown = -0.3f;
    [SerializeField, Range(0f, 180f)] private float windUpRotation = 70f;
    [SerializeField, Range(-180f, 180f)] private float swingMidRotation = 0f;
    [SerializeField, Range(-180f, 0f)] private float breakDownRotation = -80f;


    private PlayerMove playerMove;
    private float lastAttackBatonTime = -1f;
    private float attackTime;
    private bool isAttacking;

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
        playerMove = GetComponent<PlayerMove>();
        playerCombat = this;
    }

    private void Update()
    {
        if (attackAction.action.WasPressedThisFrame())
        {
            lastAttackBatonTime = Time.time;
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
            }
        }
        else if (Time.time - lastAttackBatonTime <= attackSensitivity)
        {
            attackTime = 1f;
            swingTrail.Clear();
            swingTrail.emitting = false;
            isAttacking = true;
            lastAttackBatonTime = -1f;
        }

        if(isAttacking)
        {
            AttackAction();
        }
    }

    private void AttackAction()
    {
        float t = 1f - attackTime;

        if (t < 0.3f)
        {
            baton.gameObject.SetActive(true);
            swingTrail.emitting = false;
            sideHitBox.gameObject.SetActive(false);
            float buf = t / 0.3f;

            baton.localRotation = Quaternion.Euler(0, 0, Mathf.Lerp(0f, windUpRotation, buf));

            Vector3 posBuf = baton.localPosition;
            posBuf.y = Mathf.Lerp(0.1f, windUp, buf);
            baton.localPosition = posBuf;
        }
        else if (t < 0.7f)
        {
            swingTrail.emitting = true;
            sideHitBox.gameObject.SetActive(true);
            float buf = (t - 0.3f) / 0.4f;

            baton.localRotation = Quaternion.Euler(0, 0, Mathf.Lerp(windUpRotation, swingMidRotation, Mathf.Pow(buf, 3f)));

            Vector3 posBuf = baton.localPosition;
            posBuf.y = Mathf.Lerp(windUp, swingMid, Mathf.Pow(buf, 3f));
            baton.localPosition = posBuf;
        }
        else
        {
            swingTrail.emitting = false;
            sideHitBox.gameObject.SetActive(false);
            float buf = (t - 0.7f) / 0.3f;
            float easingBuf = 1f - (1f - buf) * (1f - buf);

            baton.localRotation = Quaternion.Euler(0, 0, Mathf.Lerp(swingMidRotation, breakDownRotation, easingBuf));

            Vector3 posBuf = baton.localPosition;
            posBuf.y = Mathf.Lerp(swingMid, breakDown, easingBuf);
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
}
