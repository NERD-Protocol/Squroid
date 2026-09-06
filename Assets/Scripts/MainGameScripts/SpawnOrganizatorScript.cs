using System;
using UnityEngine;

public class SpawnOrganizatorScript : MonoBehaviour
{
    [SerializeField] private AbilityManager abilityManager;
    [SerializeField] private Transform boss;
    [SerializeField] private Transform ruins;
    private Transform player;

    private void Awake()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }
    private void Start()
    {
        //player.position = SaveManager.GetSpawn();
        if (SaveManager.GetFlag(SaveManager.doubleJump))
            abilityManager.ActivateDoubleJump();
        if(SaveManager.GetFlag(SaveManager.keyCard))
            abilityManager.GiveKeyCard();
        //if(SaveManager.GetFlag(SaveManager.deadFirstBoss))
        //{
        //    boss.gameObject.SetActive(false);
        //    ruins.gameObject.SetActive(true);
        //}
    }
}
