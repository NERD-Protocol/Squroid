using System;
using UnityEngine;

public class PlayerHealthManager : MonoBehaviour, IDamageble
{
    [Header("Общие настройки")]
    [SerializeField] private int maxHealth = 5;
    [SerializeField] private float iFramesDuraction = 2f;
    [SerializeField] private float iFramesFlickFriquency = 0.2f;

    [Header("Управление моделями")]
    [SerializeField] private SpriteRenderer playerModel;

    public static event Action Death;
    public int CurrentHealth { get; set; }
    private float currentIFrames;
    private float currentIFramesFlick;
    private bool isDead = false;

    private void Awake()
    {
        CurrentHealth = maxHealth;
    }

    public void Heal(int healingValue)
    {
        CurrentHealth = Mathf.Min(CurrentHealth + healingValue, maxHealth);
    }
    public void TakeDamage(int damage, Vector2 direcion)
    {
        if (currentIFrames > 0f || isDead)
            return;

        CurrentHealth -= damage;
        SoundScriptManager.instance.HurtPlayerSound();

        if (CurrentHealth <= 0)
        {
            Debug.Log("Я здох");
            isDead = true;
            Death?.Invoke();
            gameObject.SetActive(false);
            ParticleSystemManager.particleManager.SpawnParticle(transform.position, direcion, ParticleSystemManager.ParticleModes.KillParticle);
        }

        currentIFrames = iFramesDuraction;
        currentIFramesFlick = iFramesFlickFriquency;

        Debug.Log($"Я получил пизды в размере {damage}, сейчас у меня {CurrentHealth} здоровья");
    }

    private void Update()
    {

        if (currentIFrames <= 0)
            return;

        currentIFrames = Mathf.Max(0f, currentIFrames -= Time.deltaTime);

        currentIFramesFlick -= Time.deltaTime;

        if (currentIFramesFlick <= 0)
        {
            playerModel.enabled = !playerModel.enabled;
            currentIFramesFlick = iFramesFlickFriquency;
        }

        if (currentIFrames <= 0)
            playerModel.enabled = true;
    }
}
