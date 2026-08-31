using UnityEngine;

public static class SaveManager
{
    //Главные ключи сохранения
    public static readonly string doubleJump = "doubleJump";
    public static readonly string keyCard = "keyCard";
    public static readonly string deadFirstBoss = "deadFirstBoss";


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
        PlayerPrefs.DeleteAll();
    }
}
