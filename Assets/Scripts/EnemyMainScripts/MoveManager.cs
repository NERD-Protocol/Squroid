using UnityEngine;

public class MoveManager : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private float detectionRange;
    private Transform player;
    private Rigidbody2D rb;
    private EnemyVision vision;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        vision = GetComponent<EnemyVision>();
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    private void Update()
    {
        float distance = Vector2.Distance(transform.position, player.position);
        if (distance <= detectionRange && vision.SeePlayer(player, detectionRange))
        {
            Vector2 direction = (player.position - transform.position).normalized;
            rb.linearVelocityX = direction.x * speed;
        }
    }
}
