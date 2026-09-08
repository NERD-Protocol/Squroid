using UnityEngine;

public static class SoundVolumeManager
{
    public static bool MusicOn => PlayerPrefs.GetInt(SaveManager.music, 0) == 0;
    public static bool SoundOn = true;

    public static void Apply(AudioSource music, AudioSource sound)
    {
        if( music != null )
        {
            music.volume = MusicOn ? 1f : 0f;
        }

        if (music != null)
        {
            music.volume = SoundOn ? 1f : 0f;
        }
    }
}
