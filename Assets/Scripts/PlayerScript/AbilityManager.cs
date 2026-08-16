using UnityEngine;

public class AbilityManager : MonoBehaviour
{
    public bool DoubleJump {  get; private set; }
    public bool Dash { get; private set; }

    public void ActivateDoubleJump() => DoubleJump = true;
    public void ActivateDash() => Dash = true;

    void Start()
    {
        //Debug
        //По умолчанию со старта false
        DoubleJump = true;
        Dash = true;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
