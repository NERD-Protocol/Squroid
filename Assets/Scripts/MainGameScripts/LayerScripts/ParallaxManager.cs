using UnityEngine;

public class ParallaxManager : MonoBehaviour
{
    public static ParallaxManager instance;
    [SerializeField] private GameObject[] zones;
    private int currentZone = -1;

    private void Awake()
    {
        instance = this;
    }

    public void SwitchBackground(int zone)
    {
        if( zone == currentZone) return;
        currentZone = zone;
        for (int i = 0; i < zones.Length; i++)
        {
            zones[i].SetActive(i == zone);
        }
    }
}
