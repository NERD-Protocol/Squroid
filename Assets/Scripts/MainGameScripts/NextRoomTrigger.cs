using UnityEngine;

public class NextRoomTrigger : MonoBehaviour
{
    [SerializeField] private Transform spawnPoint;
    private Collider2D zoneCollider;

    private void Awake()
    {
        zoneCollider = GetComponent<Collider2D>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            SaveManager.SetSpawn(spawnPoint.transform.position);
            Bounds bounds = zoneCollider.bounds;
            Rect roomRect = new Rect(bounds.min.x, bounds.min.y, bounds.size.x, bounds.size.y);
            Camera.main.GetComponent<CameraControl>()?.SetBorders(roomRect);
        }
    }
}
