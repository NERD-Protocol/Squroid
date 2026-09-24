using UnityEngine;

public class DoubleJumpActivator : MonoBehaviour
{
    [SerializeField] private AbilityManager abilityManager;
    [SerializeField] private HintController hintController;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player"))
        {
            abilityManager.ActivateDoubleJump();
            hintController.ShowHint(10f);
            SaveManager.SetFlag(SaveManager.doubleJump, true);
            Destroy(gameObject);
        }
    }
}
