using System.Collections.Generic;
using UnityEngine;

public class BeamScript : MonoBehaviour
{
    private int damage;
    private float lifeTime;
    private int hitMask;
    private readonly HashSet<GameObject> uniqueObjects = new();
    private float currentTime;
    private float startThick;
    private Vector2 direction;


    public void Init(int damage, float lifeTime, int hitMask, Vector2 direction)
    {
        this.damage = damage;
        this.lifeTime = lifeTime;
        this.hitMask = hitMask;
        this.direction = direction;
        startThick = transform.localScale.y;
    }

    void Update()
    {
        currentTime += Time.deltaTime;
        if (currentTime >= lifeTime)
        {
            Destroy(gameObject);
            return;
        }

        float t = currentTime / lifeTime;
        float easeOut = Mathf.Pow(1f - t, 2);

        Vector2 bufScale = transform.localScale;
        bufScale.y = Mathf.Lerp(0f, startThick, easeOut);
        transform.localScale = bufScale;
    }
    private void OnTriggerEnter2D (Collider2D collision)
    {
        if ((hitMask & (1 << collision.gameObject.layer)) == 0 || !uniqueObjects.Add(collision.gameObject))
            return;
        collision.GetComponent<IDamageble>()?.TakeDamage(damage, direction);
    }
}
