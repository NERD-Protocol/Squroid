using Unity.VisualScripting;
using UnityEngine;

public class HealingManager : MonoBehaviour
{
    [SerializeField] private int HealCount;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            collision.GetComponent<PlayerHealthManager>()?.Heal(HealCount);
            Destroy(gameObject);
        }
    }
}
