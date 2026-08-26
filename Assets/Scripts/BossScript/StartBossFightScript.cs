using System;
using UnityEngine;

public class StartBossFightScript : MonoBehaviour
{
    public static event Action StartBossFight;

    private bool isActivated = false;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!isActivated && collision.CompareTag("Player"))
        {
            StartBossFight.Invoke();
            isActivated = true;
        }
    }
}
