using UnityEngine;

public class KeyCardDoorManager : MonoBehaviour
{
    [SerializeField] private Transform door;
    [SerializeField] private AbilityManager abilityManager;
    [SerializeField] private float openSpeed = 1f;
    private bool open = false;
    private float timer = 1f;
    private Vector2 baseDoorPos;

    private void Awake()
    {
        baseDoorPos = transform.position;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player") && abilityManager.HaveKeyCard == true)
        {
            open = true;
        }
    }

    private void Update()
    {
        if(open)
        {
            timer -= Time.deltaTime * openSpeed;
            float t = 1f - timer;

            Vector2 buf = door.position;
            buf.y = Mathf.Lerp(baseDoorPos.y, baseDoorPos.y + 4, t);
            door.position = buf;

            if (timer <= 0f)
            {
                open = false;
                gameObject.SetActive(false);
            }
        }
    }
}
