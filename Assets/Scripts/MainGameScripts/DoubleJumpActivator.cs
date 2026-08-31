using UnityEngine;

public class DoubleJumpActivator : MonoBehaviour
{
    [SerializeField] private AbilityManager abilityManager;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player"))
        {
            abilityManager.ActivateDoubleJump();
            SaveManager.SetFlag(SaveManager.doubleJump, true);
            Destroy(gameObject);
        }
    }
}
