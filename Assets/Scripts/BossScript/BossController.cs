using UnityEngine;

public class BossController : MonoBehaviour, IDamageble
{
    [Header("Привязка к объектам")]
    [SerializeField] private Transform helicopterModel;
    [SerializeField] private Transform[] positionsA;
    [SerializeField] private Transform[] positionsB;
    [SerializeField] private Transform[] recoveryPoints;

    [Header("Настройки визуала")]
    [SerializeField] private float maxFlyAmplitude = 0.5f;
    [SerializeField] private float flyFriquency = 1f;
    [SerializeField] private float anglePerSpeed = 1.5f;
    [SerializeField] private float maxAngle = 50f;

    [Header("Настройки полёта")]
    [SerializeField] private float maxFlySpeed = 6f;
    [SerializeField] private float landDuraction = 4f;
    [SerializeField] private float steerAccel = 10f;

    [Header("Настройки первой атаки")]
    [SerializeField] private float distanceToChangePointFA = 2f; //FA - First Attack
    [SerializeField] private float firstAttackDuration = 15f;
    [SerializeField] private float firstAttackMaxFlySpeed = 6f;
    [SerializeField] private float firstAttackSteerAccel = 20f;

    [Header("Настройки второй атаки")]
    [SerializeField] private float distanceToChangePointSA = 1.5f; //SA - Second Attack
    [SerializeField] private float secondAttackDuration = 10f;
    [SerializeField] private float secondAttackMaxFlySpeed = 6f;
    [SerializeField] private float secondAttackSteerAccel = 40f;

    public enum BossStates { Wait, Fight, Recovery, Death }
    public BossStates State { get; private set; }

    private float currentSteerAccel;
    private float currentFlySpeed;
    private float stateTimer;
    private int AttackPattern = 0;
    private int health = 3;
    private Transform[] currentPoints;
    private Vector2 flyVelocity;
    private bool isOnUpPosition;
    private bool isLanded;
    private bool firstEncounter = false;
    private Vector2 baseModelPos;

    public void TakeDamage(int damage)
    {
        if (isLanded)
        {
            health--;
            Debug.Log("Я босс и я получил пизды");
            if (health == 0)
            {
                State = BossStates.Death;
            }
            else
            {
                SetPositions(positionsA);
                stateTimer = firstAttackDuration;
                currentSteerAccel = firstAttackSteerAccel;
                isLanded = false;
            }
        }

    }

    public void ActivateBossFight()
    {
        SetPositions(positionsA);
        stateTimer = firstAttackDuration;
        currentFlySpeed = 20f;
        currentSteerAccel = firstAttackSteerAccel;
        isOnUpPosition = false;
        firstEncounter = true;
    }

    private void Awake()
    {
        State = BossStates.Wait;
        baseModelPos = helicopterModel.localPosition;
    }

    private void SetPositions(Transform[] pos)
    {
        currentPoints = pos;
        AttackPattern = 0;
        State = BossStates.Fight;
    }

    private void SteerTo(Vector2 target, float speed, float stopRadius )
    {
        Vector2 toTarget = target - (Vector2)transform.position;
        float range = toTarget.magnitude;
        float desireSpeed = speed;

        if (stopRadius > 0f && range < stopRadius)
        {
            desireSpeed = speed * (range / stopRadius);
        }

        Vector2 desired = toTarget.normalized * desireSpeed;
        flyVelocity = Vector2.MoveTowards(flyVelocity, desired, currentSteerAccel * Time.deltaTime);
        transform.position += (Vector3)(flyVelocity * Time.deltaTime);
    }

    private void Update()
    {
        switch (State)
        {
            case BossStates.Fight:
                {
                    FlyOnPoints();
                    stateTimer -= Time.deltaTime;
                    if (stateTimer < 0)
                    {
                        if (currentPoints == positionsA)
                        {
                            SetPositions(positionsB);
                            stateTimer = secondAttackDuration;
                            currentFlySpeed = secondAttackMaxFlySpeed;
                            currentSteerAccel = secondAttackSteerAccel;
                        }
                        else
                        {
                            State = BossStates.Recovery;
                            isOnUpPosition = false;

                        }

                    }
                    break;
                }
            case BossStates.Recovery:
                {
                    FlyOnRecoveryPoints();
                    stateTimer -= Time.deltaTime;

                    if (stateTimer < 0 && isLanded)
                    {
                        SetPositions(positionsA);
                        currentFlySpeed = firstAttackMaxFlySpeed;
                        currentSteerAccel = firstAttackSteerAccel;
                        isLanded = false;
                    }
                    break;
                }
            case BossStates.Death:
                {
                    Death();
                    break;
                }


        }
        if (!isLanded)
        {
            ModelVisualMove();
        }
    }
    private void FlyOnPoints()
    {
        Vector2 position = currentPoints[AttackPattern].position;
        SteerTo(position, currentFlySpeed, (firstEncounter ? 1f : 0f));
        if (Vector2.Distance(transform.position, position) < (currentPoints == positionsA ? distanceToChangePointFA : distanceToChangePointSA))
        {
            AttackPattern = (AttackPattern + 1) % currentPoints.Length;
            if (firstEncounter)
            {
                firstEncounter = false;
                currentFlySpeed = firstAttackMaxFlySpeed;
            }

        }
    }
    private void FlyOnRecoveryPoints()//Да простит меня господь, если этот метод хуёво был написан...
    {
        if (isOnUpPosition)
        {
            SteerTo(currentPoints[AttackPattern].position, maxFlySpeed, 1f);
            if (Vector2.Distance(transform.position, currentPoints[AttackPattern].position) < 0.1f && !isLanded)
            {
                flyVelocity = Vector2.zero;
                stateTimer = landDuraction;
                isLanded = true;
            }
        }
        else
        {
            Vector2 position = recoveryPoints[0].position;
            SteerTo(position, maxFlySpeed, 0.3f);
            if (Vector2.Distance(transform.position, recoveryPoints[0].position) < 0.5f)
            {
                isOnUpPosition = true;
                currentPoints = new[] { recoveryPoints[Random.Range(1, recoveryPoints.Length)] };
                AttackPattern = 0;
            }
        }

    }

    private void ModelVisualMove()
    {
        float flying = Mathf.Sin(Time.time * flyFriquency) * maxFlyAmplitude;
        float angleOnMove = Mathf.Clamp(flyVelocity.x * anglePerSpeed, -maxAngle, maxAngle);

        helicopterModel.localPosition = baseModelPos + Vector2.up * flying;
        helicopterModel.localRotation = Quaternion.Euler(0, 0, -angleOnMove);
    }

    private void Death()
    {
        Debug.Log("Я босс и я умер");
    }
}
