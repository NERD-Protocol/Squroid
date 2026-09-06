using UnityEngine;

public class OpenCeilScript : MonoBehaviour
{
    [SerializeField] private float SpeedOfFall = 1f;
    [SerializeField] private Transform ceilParticleSmoke;
    private Vector2 basePos;
    private float baseRot;
    private float timer;
    private bool isFalling;

    private void Awake()
    {
        basePos = transform.localPosition;
        baseRot = transform.localEulerAngles.z;
    }
    public void ChangePositions()
    {
        isFalling = true;
        ParticleSystemManager.particleManager.SpawnParticle(ceilParticleSmoke.position, Vector2.down, ParticleSystemManager.ParticleModes.MedExp);
        CameraControl.cameraControl.Shake(0.5f, 0.3f);
        timer = 1f;
    }

    public void Update()
    {
        if (isFalling)
        {
            timer -= Time.deltaTime *SpeedOfFall;
            float t = 1f - timer;
            transform.localPosition = Vector2.Lerp(new Vector2(-4.26f, 13.8f), basePos, Mathf.Pow(1f - t, 2));
            transform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(23f, baseRot, Mathf.Pow(1f - t, 2)));

            if (timer <= 0f)
            {
                isFalling = false;
            }
        }
    }
}
