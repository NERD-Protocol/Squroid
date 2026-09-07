using UnityEngine;
using UnityEngine.InputSystem;

public class ESCMenu : MonoBehaviour
{
    [SerializeField] private InputActionAsset inputs;
    [SerializeField] private InputActionReference EscButton;
    [SerializeField] private Transform mainMenu;
    [SerializeField] private Transform settingsMenu;
    [SerializeField] private Transform allMenu;
    [SerializeField] private Transform XIcon;

    private bool isOpened = false;

    private void Awake()
    {
        allMenu.gameObject.SetActive(false);
        Time.timeScale = 1;
        ChangeToMenu();
    }

    private void Update()
    {
        if (EscButton.action.WasPressedThisFrame())
        {
            ChangePause();
        }
    }

    public void ChangeToMenu()
    {
        mainMenu.gameObject.SetActive(true);
        settingsMenu.gameObject.SetActive(false);
    }
    public void ChangeToSettings()
    {
        mainMenu.gameObject.SetActive(false);
        settingsMenu.gameObject.SetActive(true);
        bool off = PlayerPrefs.GetInt(SaveManager.music, 0) == 1;
        XIcon.gameObject.SetActive(!off);
    }
    public void ExitGame()
    {
        Time.timeScale = 1;
        FadeManager.instance.LoadNewScene(SceneHint.SceneHintStatus.Menu);
    }
    public void ContinueGame()
    {
        ChangePause();
    }
    private void ChangePause()
    {
        isOpened = !isOpened;
        allMenu.gameObject.SetActive(isOpened);
        if (isOpened)
            inputs.Disable();
        else
            inputs.Enable();
        EscButton.action.Enable();
        Time.timeScale = isOpened ? 0 : 1;
        ChangeToMenu();
    }
    public void MuteMusic()
    {
        bool off = PlayerPrefs.GetInt(SaveManager.music, 0) == 1;
        SaveManager.SetFlag(SaveManager.music, !off);
        MenuManager.ApplyMusic();
        XIcon.gameObject.SetActive(off);
    }
}
