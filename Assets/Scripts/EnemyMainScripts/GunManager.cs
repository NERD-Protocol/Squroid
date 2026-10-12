using UnityEngine;

public class GunManager : MonoBehaviour
{
    [Header("Ссылки на объекты")]
    [SerializeField] private Transform gun;
    [SerializeField] private Transform gunPivot;
    [SerializeField] private Transform shootPoint;
    [SerializeField] private Transform star;
    [Header("Настройки ружья")]
    [SerializeField] private float maxRange = 20f;
    [SerializeField] private float shootSpeed = 1f;
    [SerializeField] private float idleAimSpeed = 720f;
    [SerializeField] private float telegraphAimSpeed = 180f;
    [Header("Настройки анимации")]
    [SerializeField] private float maxRecoilRotation = 60f;
    [SerializeField] private float maxRecoilX = 0.7f;
    [SerializeField] private float minScaleStar = 0.2f;

    private enum ShootState { Idle, Telegraph, Fire }
    private ShootState state = ShootState.Idle;
    private ShootScript shootScript;
    private EnemyVision vision;
    private Transform player;
    private float shootTime;
    private float baseGunRot;
    private float currentAngle;
    private Vector2 baseStarScale;
    private Vector2 baseGunPos;

    private void Awake()
    {
        shootScript = GetComponent<ShootScript>();
        vision = GetComponent<EnemyVision>();
        player = GameObject.FindGameObjectWithTag("Player").transform;
        baseGunRot = gun.localEulerAngles.z;
        baseGunPos = gun.localPosition;
        baseStarScale = star.localScale;
        currentAngle = gunPivot.localEulerAngles.z;
    }

    private void Update()
    {
        shootTime = Mathf.Max(0f, shootTime - Time.deltaTime * shootSpeed);
        if (vision.SeePlayer(player, maxRange))
            AimAction();
        ShootAction();
    }

    private void ShootAction()
    {
        switch (state)
        {
            case ShootState.Idle:
                {
                    if (shootTime <= 0f && vision.SeePlayer(player, maxRange) && vision.AimedOnPlayer(currentAngle))
                    {
                        shootTime = 1f;
                        state = ShootState.Telegraph;
                        star.gameObject.SetActive(true);
                        star.localScale = baseStarScale;
                    }
                    break;
                }
            case ShootState.Telegraph:
                {
                    StarTelegraph();
                    if (shootTime <= 0f)
                    {
                        shootTime = 1f;
                        shootScript.Shoot(shootPoint);
                        star.gameObject.SetActive(false);
                        state = ShootState.Fire;
                    }
                    break;
                }
            case ShootState.Fire:
                {
                    Animation();
                    if (shootTime <= 0f)
                    {
                        shootTime = shootSpeed;
                        state = ShootState.Idle;
                    }
                    break;
                }
        }

    }
    private void AimAction()
    {
        Vector2 direction = player.position - gunPivot.position;
        float rotation = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        float aimSpeed;

        if (state == ShootState.Idle)
            aimSpeed = idleAimSpeed;
        else if (state == ShootState.Telegraph)
            aimSpeed = telegraphAimSpeed;
        else
            aimSpeed = 0f;

        currentAngle = Mathf.MoveTowardsAngle(currentAngle, rotation, aimSpeed * Time.deltaTime);

        gunPivot.localRotation = Quaternion.Euler(0f, 0f, currentAngle);
        Vector2 buf = gun.localScale;
        buf.y = Mathf.Abs(rotation) > 90f ? -0.68f : 0.68f;
        gun.localScale = buf;
    }
    private void Animation()
    {
        float t = 1f - shootTime;
        float pingPongT = Mathf.PingPong(t * 2f, 1f);
        float easingBuf = 1f - (1f - pingPongT) * (1f - pingPongT);

        gun.localRotation = Quaternion.Euler(0, 0, baseGunRot + maxRecoilRotation * easingBuf);
        gun.localPosition = baseGunPos + Vector2.right * (maxRecoilX * easingBuf);
    }
    private void StarTelegraph()
    {

        float t = 1f - shootTime;
        float easingBuf = 1f - Mathf.Pow(1f - t ,2);

        Vector2 buf = Vector2.one;
        buf *= Mathf.Lerp(baseStarScale.x, minScaleStar, easingBuf);
        star.localScale = buf;
    }
}
