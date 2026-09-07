using UnityEngine;

public class CombatManager : MonoBehaviour
{
    [SerializeField] private int damage;
    [SerializeField] private LayerMask layerMask;

    private CircleCollider2D hitBox;
    private ContactFilter2D filter;
    private readonly Collider2D[] result = new Collider2D[2];

    private void Awake()
    {
        hitBox = GetComponent<CircleCollider2D>();
        filter.SetLayerMask(layerMask);
        filter.useTriggers = true;
    }


    private void FixedUpdate()
    {
        int count = hitBox.Overlap(filter, result); 

        for(int i = 0; i < count; i++)
        {
            Hit(result[i].gameObject);
        }
    }

    private void Hit(GameObject collision)
    {
        Vector2 direction = (collision.transform.position - transform.position).normalized;
        collision.GetComponent<PlayerHealthManager>()?.TakeDamage(damage, direction);
    }
}
