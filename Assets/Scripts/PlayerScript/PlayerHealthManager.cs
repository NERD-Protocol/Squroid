using System;
using UnityEngine;

public class PlayerHealthManager : MonoBehaviour, IDamageble
{
    [Header("Общие настройки")]
    [SerializeField] private int maxHealth = 20;
    [SerializeField] private float iFramesDuraction = 2f;
    [SerializeField] private float iFramesFlickFriquency = 0.2f;

    [Header("Управление моделями")]
    [SerializeField] private SpriteRenderer playerModel;


    public static event Action Death;
    private int currentHealth;
    private float currentIFrames;
    private float currentIFramesFlick;
    private bool isDead = false;

    private void Awake()
    {
        currentHealth = maxHealth;
    }

    public void Heal(int healingValue)
    {
        currentHealth = Mathf.Min(currentHealth + healingValue, maxHealth);
    }
    public void TakeDamage(int damage)
    {
        if (currentIFrames > 0f || isDead)
            return;

        currentHealth -= damage;

        if (currentHealth <= 0)
        {
            Debug.Log("Я здох");
            isDead = true;
            Death?.Invoke();
            gameObject.SetActive(false);
        }

        currentIFrames = iFramesDuraction;
        currentIFramesFlick = iFramesFlickFriquency;

        Debug.Log($"Я получил пизды в размере {damage}, сейчас у меня {currentHealth} здоровья");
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
