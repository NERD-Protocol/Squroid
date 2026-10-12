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
    public bool AimedOnPlayer(float rotation, float detectionRange = 100)
    {
        rotation *= Mathf.Deg2Rad;
        Vector2 direction = new Vector2(Mathf.Cos(rotation), Mathf.Sin(rotation));
        RaycastHit2D hit = Physics2D.Raycast(transform.position, direction.normalized, detectionRange, layerMask);
        return hit.collider != null && hit.collider.CompareTag("Player");
    }
}
