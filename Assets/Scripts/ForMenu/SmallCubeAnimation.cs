using UnityEngine;

public class SmallCubeAnimation : MonoBehaviour
{
    [SerializeField] private float spinSpeed;

    private void Update()
    {
        transform.rotation = Quaternion.Euler(0, 0, transform.eulerAngles.z + spinSpeed * Time.deltaTime);
    }
}
