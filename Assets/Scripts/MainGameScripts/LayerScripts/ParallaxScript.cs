using UnityEngine;

public class ParallaxScript : MonoBehaviour
{
    [SerializeField] private Transform zone;
    [SerializeField] private float strength;
    [SerializeField] private float smooth;

    private Vector3 BasePos;

    private void Awake()
    {
        BasePos = transform.position;
    }

    private void LateUpdate()
    {
        Vector3 target = BasePos + (Camera.main.transform.position - zone.position) * strength;
        target.z = zone.position.z;
        transform.position = smooth > 0f ? Vector3.Lerp(transform.position, target, Time.deltaTime * smooth) : target;
    }
}
