using UnityEngine;

public class HitManager : MonoBehaviour, IDamageble
{

    public void TakeDamage(int damage)
    {
        Debug.Log($"Получил пизды с уроном {damage}");
    }
}
