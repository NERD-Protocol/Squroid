using UnityEngine;

public class CameraControl : MonoBehaviour
{
    [SerializeField] private float smooth = 7f;
    private Transform player;
    private Rect borders;

    private void Awake()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }
    public void SetBorders(Rect border)
    {
        this.borders = border;
    }

    private void LateUpdate()
    {
        float halfH = Camera.main.orthographicSize;
        float halfW = halfH * Camera.main.aspect;
        float x = Mathf.Clamp(player.position.x, borders.xMin + halfW, borders.xMax - halfW);
        float y = Mathf.Clamp(player.position.y, borders.yMin + halfH, borders.yMax - halfH);
        transform.position = Vector3.Lerp(transform.position, new Vector3(x, y, -10f), smooth * Time.deltaTime);
    }
}
