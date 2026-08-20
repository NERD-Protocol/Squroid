using System.Collections.Generic;
using UnityEngine;

public class HitBoxDamageManager : MonoBehaviour
{
    [SerializeField] private int damage = 1;
    [SerializeField] LayerMask layerMask;
    private HashSet<GameObject> uniqueObjects = new();


    private void OnEnable()
    {
        uniqueObjects.Clear();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if ((layerMask.value & (1 << collision.gameObject.layer)) == 0 || !uniqueObjects.Add(collision.gameObject))
            return;
        collision.GetComponent<IDamageble>()?.TakeDamage(damage);
    }
}
