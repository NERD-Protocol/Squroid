using UnityEngine;

public class ChaseManager : MonoBehaviour
{
    [SerializeField] private HelicopterChaseScript helicopterChase;
    [SerializeField] private HelicopterChaseScript helicopterChase1;

    private void OnEnable()
    {
        ChaseTriggerStart.StartChase += StartChase;
    }
    private void OnDisable()
    {
        ChaseTriggerStart.StartChase -= StartChase;
    }

    private void StartChase()
    {
        helicopterChase.ActivateChase();
        helicopterChase1.ActivateChase();
    }
}
