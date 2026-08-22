using System;
using UnityEngine;

public class HealthManager : MonoBehaviour, IDamageble
{
    [SerializeField] private int maxHealth = 5;
    private int currentHealth;

    private void Awake() => currentHealth = maxHealth;

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;

        if(currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        //Добавь что-нибудь ещё дополнительно, чтобы смерть противника не была простым исчезновением. Партиклы какие нибудь хз.
        Destroy(gameObject);
    }
}
