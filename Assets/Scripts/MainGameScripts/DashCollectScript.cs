using System;
using UnityEngine;

public class DashCollectScript : MonoBehaviour
{
    [SerializeField] private AbilityManager AbilityManager;
    [SerializeField] private HintController hintController;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player"))
        {
            AbilityManager.ActivateDash();
            hintController.ShowHint(10f);
            SaveManager.SetFlag(SaveManager.dash, true);
            Destroy(gameObject);
        }
    }
}
