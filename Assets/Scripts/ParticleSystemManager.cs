using UnityEngine;

public class ParticleSystemManager : MonoBehaviour
{
    public static ParticleSystemManager particleManager;
    public enum ParticleModes { HelicopterExp, SmallExp, MedExp, killParticle }
    [SerializeField] private GameObject helicopterExp;
    [SerializeField] private GameObject smallExp;
    [SerializeField] private GameObject medExp;
    [SerializeField] private GameObject killParticle;

    private void Awake() => particleManager = this;

    public void SpawnParticle(Vector2 pos, Vector2 dir, ParticleModes mode)
    {
        Vector3 direction = dir.sqrMagnitude > 0.001f ? dir : Vector3.up;
        Quaternion rot = Quaternion.FromToRotation(Vector3.forward, direction);
        
        switch(mode)
        {
            case ParticleModes.HelicopterExp:
                {
                    Destroy(Instantiate(helicopterExp, pos, rot), 10f);
                    break;
                }
            case ParticleModes.SmallExp:
                {
                    Destroy(Instantiate(smallExp, pos, rot), 10f);
                    break;
                }
            case ParticleModes.MedExp:
                {
                    Destroy(Instantiate(medExp, pos, rot), 10f);
                    break;
                }
            case ParticleModes.killParticle:
                {
                    Destroy(Instantiate(killParticle, pos, rot), 10f);
                    break;
                }
        }
    }
}
