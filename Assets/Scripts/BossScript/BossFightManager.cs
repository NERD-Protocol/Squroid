using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine;

public class BossFightManager : MonoBehaviour
{
    [SerializeField] private BossController bossController;
    [SerializeField] private CloseAreaGates closeAreaGates;
    [SerializeField] private Transform ruins;
    [SerializeField] private GameObject bossHelicopter;
    [SerializeField] private Transform doubleJumpBoost;
    [SerializeField] private Transform encounterExpl;
    [SerializeField] private Transform encounterSmokeSmall;
    [SerializeField] private Transform bossDeathSmokeMid;
    [SerializeField] private Transform bossDeathExpl;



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
        StartCoroutine(SpawnParticle());
    }
    private void EndFight()
    {
        Destroy(bossHelicopter);
        ruins.gameObject.SetActive(true);
        ParticleSystemManager.particleManager.SpawnParticle(bossDeathSmokeMid.position, new Vector2(1f, 1f), ParticleSystemManager.ParticleModes.MedExp);
        ParticleSystemManager.particleManager.SpawnParticle(bossDeathExpl.position, new Vector2(1f, 1f), ParticleSystemManager.ParticleModes.HelicopterExp);
        CameraControl.cameraControl.Shake(1f, 0.7f);
        StartCoroutine(DropBoots());
    }
    private IEnumerator DropBoots()
    {
        yield return new WaitForSeconds(5f);
        doubleJumpBoost.gameObject.SetActive(true);
    }

    private IEnumerator SpawnParticle()
    {
        yield return new WaitForSeconds(0.8f);
        CameraControl.cameraControl.Shake(0.5f, 1f);
        ParticleSystemManager.particleManager.SpawnParticle(encounterSmokeSmall.position, Vector2.left, ParticleSystemManager.ParticleModes.SmallExp);
        ParticleSystemManager.particleManager.SpawnParticle(encounterExpl.position, Vector2.left, ParticleSystemManager.ParticleModes.HelicopterExp);
    }
}
