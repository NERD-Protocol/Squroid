using UnityEngine;

public class HealthManager : MonoBehaviour, IDamageble
{
    [SerializeField] private int maxHealth = 5;
    private int currentHealth;

    private void Awake() => currentHealth = maxHealth;

    public void TakeDamage(int damage, Vector2 direction)
    {
        currentHealth -= damage;

        if(currentHealth <= 0)
        {
            Die(direction);
        }
    }

    private void Die(Vector2 direction)
    {
        ParticleSystemManager.particleManager.SpawnParticle(transform.position, direction, ParticleSystemManager.ParticleModes.KillParticle);
        //Добавь что-нибудь ещё дополнительно, чтобы смерть противника не была простым исчезновением. Партиклы какие нибудь хз.
        Destroy(gameObject);
    }
}
