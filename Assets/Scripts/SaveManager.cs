using UnityEngine;

public static class SaveManager
{
    //Главные ключи сохранения
    public static readonly string doubleJump = "doubleJump";
    public static readonly string keyCard = "keyCard";
    public static readonly string gun = "gun";
    public static readonly string deadFirstBoss = "deadFirstBoss";
    public static readonly string music = "music";
    public static readonly string dash = "dash";


    public static void SetSpawn(Vector2 pos)
    {
        PlayerPrefs.SetFloat("spawnX", pos.x);
        PlayerPrefs.SetFloat("spawnY", pos.y);
        PlayerPrefs.Save();
    }

    public static bool HaveSpawn()
    {
        return PlayerPrefs.HasKey("spawnX");
    }

    public static Vector2 GetSpawn()
    {
        return new Vector2(PlayerPrefs.GetFloat("spawnX"), PlayerPrefs.GetFloat("spawnY"));
    }

    public static void SetFlag(string key, bool value)
    {
        PlayerPrefs.SetInt(key, value ? 1 : 0);
        PlayerPrefs.Save();
    }

    public static bool GetFlag(string key)
    {
        return PlayerPrefs.GetInt(key, 0) == 1;
    }

    public static void EraseAll()
    {
        int buf = PlayerPrefs.GetInt(music, 0);
        PlayerPrefs.DeleteAll();
        PlayerPrefs.SetInt(music, buf);
        PlayerPrefs.Save();
    }
}
