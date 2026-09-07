using UnityEngine;

public class HeartSystemManager : MonoBehaviour
{
    [SerializeField] private PlayerHealthManager healthManager;
    [SerializeField] private GameObject[] Hearts;

    private void Update()
    {
        for(int i = 0; i < Hearts.Length; i++)
        {
            Hearts[i].SetActive(i < healthManager.CurrentHealth);
        }
    }
}
