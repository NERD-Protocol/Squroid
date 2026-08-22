using UnityEngine;

public class GunManager : MonoBehaviour
{
    [SerializeField] private Transform gun;
    [SerializeField] private Transform gunPivot;
    [SerializeField] private Transform shootPoint;
    [SerializeField] private float maxRange = 20f;
    [SerializeField] private float shootSpeed = 1f;

    [SerializeField] private float maxRecoilRotation = 60f;
    [SerializeField] private float maxRecoilX = 0.7f;

    private ShootScript shootScript;
    private EnemyVision vision;
    private Transform player;
    private float shootCooldown;
    private float shootTime;
    private float baseGunRot;
    private Vector2 baseGunPos;

    private void Awake()
    {
        shootScript = GetComponent<ShootScript>();
        vision = GetComponent<EnemyVision>();
        player = GameObject.FindGameObjectWithTag("Player").transform;
        baseGunRot = gun.localEulerAngles.z;
        baseGunPos = gun.localPosition;
    }

    private void Update()
    {
        shootCooldown = Mathf.Max(0f, shootCooldown - Time.deltaTime);
        shootTime = Mathf.Max(0f, shootTime - Time.deltaTime * shootSpeed);
        RotateToPlayer();
        ShootAction();
        Animation();

    }

    private void ShootAction()
    {
        if (shootCooldown <= 0f && vision.SeePlayer(player, maxRange))
        {
            shootTime = 1f;
            shootCooldown = shootSpeed;
            shootScript.Shoot(shootPoint);
        }
    }
    private void RotateToPlayer()
    {
        Vector2 direction = player.position - gunPivot.position;
        float rotation = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        gunPivot.localRotation = Quaternion.Euler(0f, 0f, rotation);
        Vector2 buf = gun.localScale;
        buf.y = Mathf.Abs(rotation) > 90 ? -1f : 1f;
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
}
