using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    [SerializeField] private Transform mainMenuText;
    [SerializeField] private Transform settingsText;
    [SerializeField] private Transform XIcon;
    [SerializeField] private Transform XFrameIcon;
    [SerializeField] private Transform CubeIcon;

    public void StartNewGame()
    {
        SaveManager.EraseAll();
        FadeManager.instance.LoadNewScene(SceneHint.SceneHintStatus.Game);
    }
    public void ContinueGame()
    {
        FadeManager.instance.LoadNewScene(SceneHint.SceneHintStatus.Game);
    }
    public void Settings()
    {
        mainMenuText.gameObject.SetActive(false);
        CubeIcon.gameObject.SetActive(false);
        settingsText.gameObject.SetActive(true);
        XFrameIcon.gameObject.SetActive(true);
        bool off = PlayerPrefs.GetInt(SaveManager.music, 0) == 1;
        XIcon.gameObject.SetActive(!off);
        //В теории здесь просто прячем основные кнопки с названием и врубаем кнопки настроек
        //В настройках будет только звук какой нибудь и... всё, потом сделаешь, я думаю.
    }
    public void ExitSettings()
    {
        mainMenuText.gameObject.SetActive(true);
        CubeIcon.gameObject.SetActive(true);
        settingsText.gameObject.SetActive(false);
        XFrameIcon.gameObject.SetActive(false);
    }
    public void ExitAction()
    {
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
    public void MuteMusic()
    {
        bool off = PlayerPrefs.GetInt(SaveManager.music, 0) == 1;
        SaveManager.SetFlag(SaveManager.music, !off);
        ApplyMusic();
        XIcon.gameObject.SetActive(off);
    }
    public static void ApplyMusic()
    {
        AudioListener.volume = PlayerPrefs.GetInt(SaveManager.music, 0) == 1 ? 0f : 1f;
    }
}