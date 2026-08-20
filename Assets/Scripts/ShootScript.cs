using UnityEngine;

public class ShootScript : MonoBehaviour
{
    [Header("Основные настройки")]
    [SerializeField] private Transform muzzle;
    [SerializeField] private GameObject beamPrefab;
    [SerializeField] private GameObject particlePrefab;
    [SerializeField] private float maxRange = 20f;
    [SerializeField] private float fireCooldown = 1f;
    [SerializeField] private float beamThick = 0.3f;

    [Header("Настройки выстрела")]
    [SerializeField] private int damage = 1;
    [SerializeField] private float lifeTime = 0.12f;
    [SerializeField] private LayerMask hitMask;

    private float cooldownTime;


    private void Update()
    {
        cooldownTime = Mathf.Max(0f, cooldownTime - Time.deltaTime);
    }

    public void Shoot()
    {
        if (cooldownTime > 0)
            return;

        Vector2 origin = muzzle.position;
        Vector2 dir = muzzle.right;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

        RaycastHit2D hit = Physics2D.Raycast(origin, muzzle.right, maxRange, hitMask);

        float dist = hit.collider != null ? hit.distance : maxRange;

        Vector2 mid = origin + (Vector2)muzzle.right * (dist / 2);
        GameObject beam = Instantiate(beamPrefab, mid, Quaternion.Euler(0f, 0f, angle));
        beam.transform.localScale = new Vector3(dist, beamThick, 1f);
        beam.GetComponent<BeamScript>()?.Init(damage, lifeTime, hitMask);

        cooldownTime = fireCooldown;

        if (hit.collider != null)
        {
            GameObject particleBeam = Instantiate(particlePrefab, hit.point, Quaternion.identity);
            Destroy(particleBeam, 3f);
        }
    }
}
