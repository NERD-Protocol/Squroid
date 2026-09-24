using UnityEngine;

public class GunCollectScript : MonoBehaviour
{
    [SerializeField] private AbilityManager abilityManager;
    [SerializeField] private HintController hintController;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            abilityManager.GiveGun();
            hintController.ShowHint(10f);
            SaveManager.SetFlag(SaveManager.gun, true);
            Destroy(gameObject);
        }
    }
}
