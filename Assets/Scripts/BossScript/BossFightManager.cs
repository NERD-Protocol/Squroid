using System.Collections;
using UnityEngine;

public class BossFightManager : MonoBehaviour
{
    [SerializeField] private BossController bossController;
    [SerializeField] private CloseAreaGates closeAreaGates;
    [SerializeField] private Transform ruins;
    [SerializeField] private GameObject bossHelicopter;
    [SerializeField] private Transform doubleJumpBoost;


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
        StartCoroutine(DropBoots());
    }
    private IEnumerator DropBoots()
    {
        yield return new WaitForSeconds(5f);
        doubleJumpBoost.gameObject.SetActive(true);
    }
}
