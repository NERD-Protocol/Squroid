using UnityEngine;

public class BossFightManager : MonoBehaviour
{
    [SerializeField] private BossController bossController;
    [SerializeField] private CloseAreaGates closeAreaGates;
    //Ещё бы добавить музыку какую нибудь, тряску камеры.

    private void OnEnable()
    {
        StartBossFightScript.StartBossFight += StartFight;
    }

    private void OnDisable()
    {
        StartBossFightScript.StartBossFight += StartFight;
    }

    private void StartFight()
    {
        bossController.ActivateBossFight();
        closeAreaGates.StartClose();
    }
}
