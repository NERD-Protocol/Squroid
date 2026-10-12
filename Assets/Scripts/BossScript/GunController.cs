using UnityEngine;
using UnityEngine.Rendering;

public class GunController : MonoBehaviour
{
    [Header("Префабы")]
    [SerializeField] private Transform gunPivot;
    [SerializeField] private Transform shootPoint;
    [SerializeField] private Transform star;
    [SerializeField] private BossController bossController;
    [SerializeField] private HelicopterChaseScript helicopterChase;

    [Header("Настройки стрельбы")]
    [SerializeField] private float aimRotateSpeed = 20f;
    [SerializeField] private float idleRotateSpeed = 180f;
    [SerializeField] private float aimTime = 0.4f;
    [SerializeField] private float idleTime = 2f;

    [Header("Настройки анимации")]
    [SerializeField] private float maxStarSize = 0.2f;

    private enum ShootState { Idle, Firing, Aiming }
    private ShootState state;
    private float shootTime;
    private Vector2 baseStarScale;
    private ShootScript shootScript;
    private EnemyVision vision;
    private Transform player;
    private float currentRotation;
    private bool isLanded => bossController != null ? bossController.isLanded : false;
    private float angleOnMove => bossController != null ? bossController.angleOnMove : helicopterChase.angleOnMove;
    static private float currentShootSpeed;

    private void Awake()
    {
        shootScript = GetComponent<ShootScript>();
        vision = GetComponent<EnemyVision>();
        player = GameObject.FindGameObjectWithTag("Player").transform;
        baseStarScale = star.localScale;
    }

    private void Update()
    {
        if (!isLanded)
        {
            shootTime = Mathf.Max(0f, shootTime - Time.deltaTime * currentShootSpeed);
            if (vision.SeePlayer(player, 100f))
            {
                AimAction();
            }
            ShootAction();
        }

    }

    private void ShootAction()
    {
        switch (state)
        {
            case ShootState.Idle:
                {
                    if (shootTime <= 0f && vision.SeePlayer(player, 100f) && vision.AimedOnPlayer(currentRotation))
                    {
                        state = ShootState.Aiming;
                        shootTime = aimTime;
                        star.gameObject.SetActive(true);
                        star.localScale = baseStarScale;
                    }
                    break;
                }
            case ShootState.Aiming:
                {
                    StarAnimation();
                    if (shootTime <= 0f)
                    {
                        shootTime = 1f;
                        shootScript.Shoot(shootPoint);
                        star.gameObject.SetActive(false);
                        state = ShootState.Firing;
                    }
                    break;
                }
            case ShootState.Firing:
                {
                    if (shootTime <= 0f)
                    {
                        shootTime = idleTime;
                        state = ShootState.Idle;
                    }
                    break;
                }
        }

    }
    private void AimAction()
    {
        Vector2 direction = player.position - transform.position;
        float rotation = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        if(rotation > 0f)
        {
            rotation = rotation > 90f ? -180f : 0f;
        }

        float aimSpeed;

        if (state == ShootState.Idle)
            aimSpeed = idleRotateSpeed;
        else if (state == ShootState.Aiming)
            aimSpeed = aimRotateSpeed;
        else
            aimSpeed = 0;

        currentRotation = Mathf.MoveTowardsAngle(currentRotation, rotation, aimSpeed * Time.deltaTime);
        currentRotation = Mathf.Clamp(currentRotation, -160f - angleOnMove, -20f - angleOnMove);

        gunPivot.localRotation = Quaternion.Euler(0f, 0f, currentRotation + angleOnMove);
    }
    private void StarAnimation()
    {
        float t = shootTime / aimTime;

        Vector2 buf = star.localScale;
        buf = Vector2.one * Mathf.Lerp(maxStarSize, baseStarScale.x, Mathf.Pow(1f - t, 2));
        star.localScale = buf;
    }

    static public void ChangeFriquencyShoot(float friquency)
    {
        currentShootSpeed = friquency;
    }
}
