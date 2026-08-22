using UnityEngine;

public class EnemyVision : MonoBehaviour
{
    [SerializeField] private LayerMask layerMask;

    public bool SeePlayer(Transform player, float detectionRange)
    {
        Vector2 direction = player.position - transform.position;
        float distance = direction.magnitude;
        if (distance > detectionRange)
            return false;
        RaycastHit2D hit = Physics2D.Raycast(transform.position, direction.normalized, distance, layerMask);
        return hit.collider == null || hit.collider.CompareTag("Player");
    }
}
