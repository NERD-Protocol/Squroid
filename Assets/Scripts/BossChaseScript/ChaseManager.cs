using UnityEngine;

public class ChaseManager : MonoBehaviour
{
    [SerializeField] private HelicopterChaseScript helicopterChase;
    [SerializeField] private HelicopterChaseScript helicopterChase1;

    private void OnEnable()
    {
        ChaseTriggerStart.StartChase += StartChase;
        LeverScript.EndGame += EndGame;
    }
    private void OnDisable()
    {
        ChaseTriggerStart.StartChase -= StartChase;
        LeverScript.EndGame -= EndGame;
    }

    private void StartChase()
    {
        helicopterChase.ActivateChase();
        helicopterChase1.ActivateChase();
    }

    private void EndGame()
    {
        //тут кароч окончание игры с титрами там я хз
    }
}
