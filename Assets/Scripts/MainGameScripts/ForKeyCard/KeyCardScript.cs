using UnityEngine;

public class KeyCardScript : MonoBehaviour
{
    [SerializeField] private AbilityManager abilityManager;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player"))
        {
            abilityManager.GiveKeyCard();
            SaveManager.SetFlag(SaveManager.keyCard, true);
            Destroy(gameObject);
        }
    }
}
