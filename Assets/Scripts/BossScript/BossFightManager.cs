using UnityEngine;

public class BossFightManager : MonoBehaviour
{
    [SerializeField] private BossController bossController;
    [SerializeField] private CloseAreaGates closeAreaGates;
    [SerializeField] private Transform ruins;
    [SerializeField] private GameObject bossHelicopter;


    //Ещё бы добавить музыку какую нибудь, тряску камеры.

    private void OnEnable()
    {
        StartBossFightScript.StartBossFight += StartFight;
        BossController.FirstBossDeath += EndFight;
    }

    private void OnDisable()
    {
        StartBossFightScript.StartBossFight -= StartFight;
        BossController.FirstBossDeath -= EndFight;
    }

    private void StartFight()
    {
        bossController.ActivateBossFight();
        closeAreaGates.StartClose();
    }
    private void EndFight()
    {
        Destroy(bossHelicopter);
        ruins.gameObject.SetActive(true);
    }
}
