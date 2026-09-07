using System;
using UnityEngine;

public class LeverScript : MonoBehaviour, IDamageble
{
    static public event Action EndGame;

    [SerializeField] private Transform lever;

    public void TakeDamage(int damage, Vector2 direction)
    {
        lever.localPosition = new Vector2(-0.837f, 0.367f);
        lever.localRotation = Quaternion.Euler(0, 0, 32.06f);
        EndGame.Invoke();

    }
}
