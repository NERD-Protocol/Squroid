using System.Collections.Generic;
using UnityEngine;

public class BeamScript : MonoBehaviour
{
    private int damage;
    private float lifeTime;
    private int hitMask;
    private readonly HashSet<GameObject> uniqueObjects = new();

    public void Init(int damage, float lifeTime, int hitMask)
    {
        this.damage = damage;
        this.lifeTime = lifeTime;
        this.hitMask = hitMask;
    }

    void Update()
    {
        lifeTime -= Time.deltaTime;
        if (lifeTime <= 0)
            Destroy(gameObject);
    }
    private void OnTriggerEnter2D (Collider2D collision)
    {
        if ((hitMask & (1 << collision.gameObject.layer)) == 0 || !uniqueObjects.Add(collision.gameObject))
            return;
        collision.GetComponent<IDamageble>()?.TakeDamage(damage);
    }
}
