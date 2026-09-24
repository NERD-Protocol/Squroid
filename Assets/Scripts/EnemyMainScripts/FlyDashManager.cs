using System.Runtime.CompilerServices;
using UnityEngine;

public class FlyDashManager : MonoBehaviour
{
    [Header("Зрение")]
    [SerializeField] private float maxRange = 10f;
    [Header("Общие настройки")]
    [SerializeField] private float prepareForce = 1f;
    [SerializeField] private float dashForce = 2f;
    [SerializeField] private float dashTime = 1f;
    [SerializeField] private float prepareTime = 0.3f;
    [SerializeField] private float stillTime = 4f;
    [Header("Настройки анимации полёта")]
    [SerializeField] private Transform model;
    [SerializeField] private float flyingAmplitude = 1f;
    [SerializeField] private float flyingFriquency = 2f;
    [Header("Моделька")]
    [SerializeField] private Transform enemyModel;

    private EnemyVision vision;
    private enum AttackStates { Idle, Prepare, Dash };
    private AttackStates state = AttackStates.Idle;
    private Rigidbody2D rb;
    private Transform player;
    private float stateTimer;
    private Vector2 direction;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        player = GameObject.FindGameObjectWithTag("Player").transform;
        vision = GetComponent<EnemyVision>();
    }

    private void Update()
    {
        stateTimer -= Time.deltaTime;


        switch (state)
        {
            case AttackStates.Idle:
                {

                    FlyingAnimation();
                    if (stateTimer <= 0f && vision.SeePlayer(player, maxRange))
                    {
                        Turn();
                        direction = (player.position - transform.position).normalized;
                        stateTimer = prepareTime;
                        state = AttackStates.Prepare;
                        rb.AddForce(-direction * prepareForce, ForceMode2D.Impulse);
                        model.localPosition = Vector2.zero;
                    }
                    break;
                }
            case AttackStates.Prepare:
                {
                    if (stateTimer <= 0f)
                    {
                        rb.linearVelocity = Vector2.zero;
                        stateTimer = dashTime;
                        state = AttackStates.Dash;
                        rb.AddForce(direction * dashForce, ForceMode2D.Impulse);
                    }
                    break;
                }
            case AttackStates.Dash:
                {
                    if (stateTimer <= 0f)
                    {
                        stateTimer = stillTime;
                        state = AttackStates.Idle;
                    }
                    break;
                }
        }

    }
    private void FlyingAnimation()
    {
        float flying = Mathf.Sin(Time.time * flyingFriquency) * flyingAmplitude;
        model.localPosition = Vector2.zero + Vector2.up * flying;
    }

    private void Turn()
    {
        enemyModel.localScale = direction.x > 0f ? Vector2.one : new Vector2(-1, 1);
    }
}