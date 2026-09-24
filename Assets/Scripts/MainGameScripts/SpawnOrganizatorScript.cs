using UnityEngine;
using UnityEngine.InputSystem;

public class SpawnOrganizatorScript : MonoBehaviour
{
    [SerializeField] private InputActionAsset inputs;
    [SerializeField] private AbilityManager abilityManager;
    [SerializeField] private Transform boss;
    [SerializeField] private Transform ruins;
    [SerializeField] private AudioClip baseMusic;
    private Transform player;

    private void Awake()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }
    private void Start()
    {
        SoundScriptManager.instance.PlayMusic(baseMusic);
        inputs.Enable();
        player.position = SaveManager.GetSpawn();
        if (SaveManager.GetFlag(SaveManager.doubleJump))
            abilityManager.ActivateDoubleJump();
        if(SaveManager.GetFlag(SaveManager.keyCard))
            abilityManager.GiveKeyCard();
        if(SaveManager.GetFlag(SaveManager.gun))
            abilityManager.GiveGun();
        if(SaveManager.GetFlag(SaveManager.dash))
            abilityManager.ActivateDash();
        if (SaveManager.GetFlag(SaveManager.deadFirstBoss))
        {
            boss.gameObject.SetActive(false);
            ruins.gameObject.SetActive(true);
        }
    }
}
