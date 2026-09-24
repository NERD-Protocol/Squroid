using Unity.VisualScripting;
using UnityEngine;

public class BackroundManager : MonoBehaviour
{
    public static BackroundManager Backround;
    [SerializeField] private float fadeSpeed = 3f;
    [Header("Цвета зон")]
    [SerializeField] private Color zone1;
    [SerializeField] private Color zone2;
    [SerializeField] private Color Zone3;// Изначально нужно было сделать 3 зоны, но из за времени пришлось срезать слегка эту зону. Добавлю потом
    [SerializeField] private Color zone4;
    private Camera cam;
    private Color currentZone;

    private void Awake()
    {
        cam = GetComponent<Camera>();
        Backround = this;
        zone1 = cam.backgroundColor;
    }

    //Всего зон 3 (пока что): от 0 до 2.
    public void ChangeBackround(int zone)
    {
        switch(zone)
        {
            case 0: currentZone = zone1; break;
            case 1: currentZone = zone2; break;
            case 2: currentZone = Zone3; break;
            case 3: currentZone = zone4; break;
        }
    }
    private void Update()
    {
        cam.backgroundColor = Color.Lerp(cam.backgroundColor, currentZone, fadeSpeed * Time.deltaTime);
    }
}
