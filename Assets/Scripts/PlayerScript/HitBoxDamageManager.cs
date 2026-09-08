using System.Collections.Generic;
using UnityEngine;

public class HitBoxDamageManager : MonoBehaviour
{
    [SerializeField] LayerMask layerMask;
    private HashSet<GameObject> uniqueObjects = new();

    private BoxCollider2D hitBox;
    private ContactFilter2D filter;
    private readonly Collider2D[] result = new Collider2D[8];

    private void Awake()
    {
        hitBox = GetComponent<BoxCollider2D>();
        filter.SetLayerMask(layerMask);
        filter.useTriggers = true;
    }


    private void OnEnable()
    {
        uniqueObjects.Clear();
    }

    private void FixedUpdate()
    {
        int count = hitBox.Overlap(filter, result);
        for (int i = 0; i < count; i++)
        {
            Hit(result[i].gameObject);
        }

    }
    private void Hit(GameObject collision)
    {
        Vector2 direction = (collision.transform.position - transform.position).normalized;
        if (uniqueObjects.Add(collision.gameObject))
        {
            collision.GetComponent<IDamageble>()?.TakeDamage(PlayerCombat.playerCombat.BatonDamage, direction);
            SoundScriptManager.instance.HitEnemySound();
        }

    }
}