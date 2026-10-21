using System;
using UnityEngine;

public class BossController : MonoBehaviour, IDamageble
{
    static public event Action FirstBossDeath;

    [Header("Привязка к объектам")]
    [SerializeField] private Transform bossHitBox;
    [SerializeField] private Transform helicopterModel;
    [SerializeField] private Transform propeller;
    [SerializeField] private Transform[] positionsA;
    [SerializeField] private Transform[] positionsB;
    [SerializeField] private Transform[] recoveryPoints;
    [SerializeField] private Transform[] deathPoints;
    [SerializeField] private OpenCeilScript openCeilScript;
    [SerializeField] private Transform helicopterSmoke;
    [SerializeField] private AudioSource helicopterEngine;
    [SerializeField] private GunController gun1Control;
    [SerializeField] private GunController gun2Control;

    [Header("Настройки визуала")]
    [SerializeField] private float maxFlyAmplitude = 0.5f;
    [SerializeField] private float flyFriquency = 1f;
    [SerializeField] private float anglePerSpeed = 1.5f;
    [SerializeField] private float maxAngle = 50f;
    [SerializeField] private float propellerSpinFriquency = 10f;

    [Header("Настройки полёта")]
    [SerializeField] private float maxFlySpeed = 6f;
    [SerializeField] private float landDuraction = 4f;
    [SerializeField] private float hitBoxGrace = 0.7f;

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

    [Header("Настройки скорости и агрессивности выстрелов")]
    [SerializeField] private float firstAttackFireSpeed = 1.2f;
    [SerializeField] private float secondAttackFireSpeed = 0.7f;
    [SerializeField] private float changeAgressiveAfterHit = 0.1f;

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
    public bool isLanded { get; private set; }
    public float angleOnMove { get; private set; }
    private bool firstEncounter = false;
    private Vector2 baseModelPos;
    private float hitBoxTimer;
    private float currentAgressiveChange = 0f;
    private bool isDead = false;

    public void TakeDamage(int damage, Vector2 direction)
    {
        if (State == BossStates.Death) return;
        if (isLanded)
        {
            health--;
            SoundScriptManager.instance.HelicopterHitSound();
            Debug.Log("Я босс и я получил пизды");
            currentAgressiveChange += changeAgressiveAfterHit;
            ParticleSystemManager.particleManager.SpawnParticle(transform.position, direction, ParticleSystemManager.ParticleModes.KillParticle);
            if (health == 1)
                helicopterSmoke.gameObject.SetActive(true);

            if (health == 0)
            {
                State = BossStates.Death;
                AttackPattern = 0;
            }
            else
            {
                SetPositions(positionsA, firstAttackFireSpeed + currentAgressiveChange);
                stateTimer = firstAttackDuration;
                currentFlySpeed = firstAttackMaxFlySpeed + currentAgressiveChange * 5f;
                currentSteerAccel = firstAttackSteerAccel + currentAgressiveChange * 5f;
                isLanded = false;
                hitBoxTimer = hitBoxGrace;
            }
        }

    }

    public void ActivateBossFight()
    {
        SetPositions(positionsA, firstAttackFireSpeed + currentAgressiveChange);
        stateTimer = firstAttackDuration;
        currentFlySpeed = 15f;
        currentSteerAccel = firstAttackSteerAccel + currentAgressiveChange * 5f;
        isOnUpPosition = false;
        firstEncounter = true;
        hitBoxTimer = hitBoxGrace;
    }

    private void Awake()
    {
        State = BossStates.Wait;
        baseModelPos = helicopterModel.localPosition;
        helicopterSmoke.gameObject.SetActive(false);
        StopEngineSound();
    }

    private void SetPositions(Transform[] pos, float friquency)
    {
        currentPoints = pos;
        AttackPattern = 0;
        State = BossStates.Fight;
        gun1Control.ChangeFriquencyShoot(friquency);
        gun2Control.ChangeFriquencyShoot(friquency);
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
        flyVelocity = Vector2.MoveTowards(flyVelocity, desired, currentSteerAccel * Time.deltaTime);
        transform.position += (Vector3)(flyVelocity * Time.deltaTime);
    }

    private void Update()
    {
        hitBoxTimer = Mathf.Max(0f, hitBoxTimer - Time.deltaTime);
        bossHitBox.gameObject.SetActive(!isLanded && hitBoxTimer <= 0 && !(State == BossStates.Death));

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
                            SetPositions(positionsB, secondAttackFireSpeed + currentAgressiveChange);
                            stateTimer = secondAttackDuration;
                            currentFlySpeed = secondAttackMaxFlySpeed + currentAgressiveChange * 10f;
                            currentSteerAccel = secondAttackSteerAccel + currentAgressiveChange * 10f;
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
                        SetPositions(positionsA, firstAttackFireSpeed + currentAgressiveChange);
                        currentFlySpeed = firstAttackMaxFlySpeed + currentAgressiveChange * 5f;
                        currentSteerAccel = firstAttackSteerAccel + currentAgressiveChange * 5f;
                        isLanded = false;
                        hitBoxTimer = hitBoxGrace;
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
        ModelVisualRotate();
        SpinPropeller();
        if (helicopterSmoke.gameObject.activeSelf)
            helicopterSmoke.position = helicopterModel.position;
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
                bossHitBox.gameObject.SetActive(true);
            }
        }
        else
        {
            Vector2 position = recoveryPoints[0].position;
            SteerTo(position, maxFlySpeed, 0.3f);
            if (Vector2.Distance(transform.position, recoveryPoints[0].position) < 0.5f)
            {
                isOnUpPosition = true;
                currentPoints = new[] { recoveryPoints[UnityEngine.Random.Range(1, recoveryPoints.Length)] };
                AttackPattern = 0;
            }
        }

    }

    public void StartEngineSound()
    {
        if (!helicopterEngine.isPlaying) helicopterEngine.Play();
    }

    public void StopEngineSound()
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

    private void Death()
    {
        Vector2 position = deathPoints[AttackPattern].position;
        if (AttackPattern != 0)
        {
            SteerTo(position, 30, 0f);
            if(Vector2.Distance(transform.position, position) < 2f && !isDead)
            {
                FirstBossDeath.Invoke();
                isDead = true;
                helicopterSmoke.gameObject.SetActive(false);
                SaveManager.SetFlag(SaveManager.deadFirstBoss, isDead);
            }
        }
        else
        {
            if (Vector2.Distance(transform.position, position) < 0.5f)
            {
                AttackPattern++;
                openCeilScript.ChangePositions();
                SoundScriptManager.instance.DestructionSound();
            }
            SteerTo(position, 20f, 1f);
        }


    }
}
