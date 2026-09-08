using UnityEngine;

public class HelicopterChaseScript : MonoBehaviour
{
    [Header("Привязка к объектам")]
    [SerializeField] private Transform helicopterModel;
    [SerializeField] private Transform propeller;
    [SerializeField] private Transform[] chasePositions;
    [SerializeField] private AudioSource helicopterEngine;

    [Header("Настройки визуала")]
    [SerializeField] private float maxFlyAmplitude = 0.5f;
    [SerializeField] private float flyFriquency = 1f;
    [SerializeField] private float anglePerSpeed = 1.5f;
    [SerializeField] private float maxAngle = 50f;
    [SerializeField] private float propellerSpinFriquency = 10f;

    [Header("Настройки погони")]
    [SerializeField] private float maxFlySpeed = 6f;
    [SerializeField] private float steerAccel = 20f;

    [Header("Настройки скорости и агрессивности выстрелов")]
    [SerializeField] private float fireSpeed = 1.2f;

    private Vector2 flyVelocity;
    public float angleOnMove { get; private set; }
    private Vector2 baseModelPos;
    private bool chaseStart = false;
    private Transform player;
    private int currentPoint = 0;

    private void Awake()
    {
        baseModelPos = helicopterModel.localPosition;
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    public void ActivateChase()
    {
        chaseStart = true;
        GunController.ChangeFriquencyShoot(fireSpeed);
    }



    private void SteerTo(Vector2 target, float speed, float stopRadius)
    {
        Vector2 toTarget = target - (Vector2)transform.position;
        float range = toTarget.magnitude;
        float desireSpeed = speed;

        if (stopRadius > 0f && range < stopRadius)
        {
            desireSpeed = speed * (range / stopRadius);
        }

        Vector2 desired = toTarget.normalized * desireSpeed;
        flyVelocity = Vector2.MoveTowards(flyVelocity, desired, steerAccel * Time.deltaTime);
        transform.position += (Vector3)(flyVelocity * Time.deltaTime);
    }

    private void Update()
    {
        if (!chaseStart) return;

        if (Vector2.Distance(transform.position, chasePositions[currentPoint].position) <= 1f)
        {
            if (player.position.x > transform.position.x)
            {
                currentPoint = Mathf.Min(currentPoint + 1, chasePositions.Length - 1);
            }
            else
            {
                currentPoint = Mathf.Max(0, currentPoint - 1);
            }
        }
        SteerTo(chasePositions[currentPoint].position, maxFlySpeed, 1f);

        ModelVisualMove();
        SpinPropeller();
        ModelVisualRotate();
    }

    public void StartEngine()
    {
        if(!helicopterEngine.isPlaying) helicopterEngine.Play();
    }

    public void StopEngine()
    {
        helicopterEngine.Stop();
    }

    private void ModelVisualMove()
    {
        float flying = Mathf.Sin(Time.time * flyFriquency) * maxFlyAmplitude;
        helicopterModel.localPosition = baseModelPos + Vector2.up * flying;
    }

    private void SpinPropeller()
    {
        float propellerSpin = Mathf.Sin(Time.time * propellerSpinFriquency);

        Vector2 buf = propeller.localScale;
        buf.x = propellerSpin;
        propeller.localScale = buf;
    }

    private void ModelVisualRotate()
    {
        angleOnMove = Mathf.Clamp(flyVelocity.x * anglePerSpeed, -maxAngle, maxAngle);
        helicopterModel.localRotation = Quaternion.Euler(0, 0, -angleOnMove);
    }
}
