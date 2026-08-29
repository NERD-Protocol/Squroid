using System;
using UnityEngine;

public class ChaseTriggerStart : MonoBehaviour
{
    static public event Action StartChase;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player"))
        {
            StartChase.Invoke();
            gameObject.SetActive(false);
        }
    }
}
