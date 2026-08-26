using UnityEngine;

public class CloseAreaGates : MonoBehaviour
{
    [SerializeField] private float closeSpeed = 1f;
    [SerializeField] private float openY = 10f;
    [SerializeField] private float closeY = 5.9f;

    private float closeTime;
    private bool closing;

    private void Awake()
    {
        closing = false;
    }
    private void Update()
    {
        if (closing)
        {
            CloseGate();
        }
        if (closeTime >= 1 && closing)
        {
            closing = false;
        }
    }
    private void CloseGate()
    {
        closeTime += Time.deltaTime * closeSpeed;

        Vector2 buf = transform.localPosition;
        buf.y = Mathf.Lerp(openY, closeY, Mathf.Pow(closeTime, 2));
        transform.localPosition = buf;
    }
    public void StartClose()
    {
        closing = true;
        closeTime = 0;
    }
}
