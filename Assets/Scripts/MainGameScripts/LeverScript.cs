using System;
using UnityEngine;

public class LeverScript : MonoBehaviour, IDamageble
{
    static public event Action EndGame;

    public void TakeDamage(int damage)
    {
        EndGame.Invoke();
    }
}
