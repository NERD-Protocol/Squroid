using UnityEngine;

public class CameraControl : MonoBehaviour
{
    public static CameraControl cameraControl;
    [SerializeField] private float smooth = 7f;
    private Transform player;
    private Rect borders;
    private float timeDuration;
    private float shakeTime;
    private float shakeStrenght;

    private void Awake()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        cameraControl = this;
    }
    public void Shake(float timeDuration, float strenght)
    {
        this.timeDuration = timeDuration;
        shakeStrenght = strenght;
        shakeTime = Mathf.Max(shakeTime, timeDuration);
    }

    public void SetBorders(Rect border)
    {
        this.borders = border;
    }

    private void FixedUpdate()
    {
        float halfH = Camera.main.orthographicSize;
        float halfW = halfH * Camera.main.aspect;
        float x = Mathf.Clamp(player.position.x, borders.xMin + halfW, borders.xMax - halfW);
        float y = Mathf.Clamp(player.position.y, borders.yMin + halfH, borders.yMax - halfH);
        transform.position = Vector3.Lerp(transform.position, new Vector3(x, y, -10f), smooth * Time.fixedDeltaTime);

        if (shakeTime > 0)
        {
            shakeTime -= Time.fixedDeltaTime;
            float t = Mathf.Clamp01(shakeTime / timeDuration);
            transform.position += (Vector3)(Random.insideUnitCircle * shakeStrenght * t);
        }
    }
}
