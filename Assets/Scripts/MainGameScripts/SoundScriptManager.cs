using JetBrains.Annotations;
using UnityEngine;

public class SoundScriptManager : MonoBehaviour
{
    public static SoundScriptManager instance;

    [SerializeField] private AudioSource musicSourse;
    [SerializeField] private AudioSource soundSourse;

    //тут все звуки... многовато вышло, не представляю что будет на более серьёзных проектах
    [SerializeField] private AudioClip[] shoot;
    [SerializeField] private AudioClip[] hitEnemy;
    [SerializeField] private AudioClip[] hurtPlayer;
    [SerializeField] private AudioClip[] jump;
    [SerializeField] private AudioClip[] walk;
    [SerializeField] private AudioClip[] destruction;
    [SerializeField] private AudioClip[] explosion;
    [SerializeField] private AudioClip[] helicopterHit;
    [SerializeField] private AudioClip[] dudka;
    [SerializeField] private AudioClip[] dash;
    [SerializeField] private AudioClip[] doubleJump;

    [SerializeField] private Vector2 pitch = new Vector2(0.7f, 1.4f);

    private void Awake()
    {
        instance = this;
        SoundVolumeManager.Apply(musicSourse, soundSourse);
    }

    private void PlaySound(AudioClip[] sound)
    {
        soundSourse.pitch = Random.Range(pitch.x, pitch.y);
        soundSourse.PlayOneShot(sound[Random.Range(0, sound.Length)]);
    }

    public void ShootSound() => PlaySound(shoot);
    public void HitEnemySound() => PlaySound(hitEnemy);
    public void HurtPlayerSound() => PlaySound(hurtPlayer);
    public void JumpSound() => PlaySound(jump);
    public void WalkSound() => PlaySound(walk);
    public void DestructionSound() => PlaySound(destruction);
    public void ExplosionSound() => PlaySound(explosion);
    public void HelicopterHitSound() => PlaySound(helicopterHit);
    public void DudkaSound() => PlaySound(dudka);
    public void DashSound() => PlaySound(dash);
    public void DoubleJumpSound() => PlaySound(doubleJump);

    public void StopMusic()
    {
        musicSourse.Stop();
    }

    public void PlayMusic(AudioClip music)
    {
        musicSourse.clip = music;
        musicSourse.loop = true;
        musicSourse.Play();
    }
}
