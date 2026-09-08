using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class ChaseManager : MonoBehaviour
{
    [SerializeField] private InputActionAsset inputs;
    [SerializeField] private HelicopterChaseScript helicopterChase;
    [SerializeField] private HelicopterChaseScript helicopterChase1;
    [SerializeField] private Transform particlePointSmoke;
    [SerializeField] private Transform particlePointExplode;
    [SerializeField] private Transform finImage;
    [SerializeField] private AudioClip BattleMusic;
    private void OnEnable()
    {
        ChaseTriggerStart.StartChase += StartChase;
        LeverScript.EndGame += EndGame;
    }
    private void OnDisable()
    {
        ChaseTriggerStart.StartChase -= StartChase;
        LeverScript.EndGame -= EndGame;
    }

    private void Awake()
    {
        helicopterChase.StopEngine();
        helicopterChase1.StopEngine();
    }

    private void StartChase()
    {
        StartCoroutine(CoroutineChase());
    }

    private IEnumerator CoroutineChase()
    {
        yield return new WaitForSeconds(0.4f);
        helicopterChase.ActivateChase();
        helicopterChase1.ActivateChase();
        yield return new WaitForSeconds(0.7f);
        SoundScriptManager.instance.PlayMusic(BattleMusic);
        SoundScriptManager.instance.ExplosionSound();
        SoundScriptManager.instance.DestructionSound();
        helicopterChase.StartEngine();
        helicopterChase1.StartEngine();
        ParticleSystemManager.particleManager.SpawnParticle(particlePointSmoke.position, Vector2.right, ParticleSystemManager.ParticleModes.MedExp);
        ParticleSystemManager.particleManager.SpawnParticle(particlePointExplode.position, Vector2.one, ParticleSystemManager.ParticleModes.HelicopterExp);
        CameraControl.cameraControl.Shake(0.5f, 0.7f);
    }

    private void EndGame()
    {

        StartCoroutine(EndGameCoroutine());
        //тут кароч окончание игры с титрами там я хз
    }
    private IEnumerator EndGameCoroutine()
    {
        SoundScriptManager.instance.StopMusic();
        inputs.Disable();
        yield return FadeManager.instance.FadeIn();
        finImage.gameObject.SetActive(true);
        SoundScriptManager.instance.DudkaSound();
        yield return FadeManager.instance.FadeOut();
        yield return new WaitForSeconds(5f);
        FadeManager.instance.LoadNewScene(SceneHint.SceneHintStatus.Menu);
    }
}
