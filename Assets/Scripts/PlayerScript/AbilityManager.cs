using UnityEngine;

public class AbilityManager : MonoBehaviour
{
    public bool DoubleJump {  get; private set; }
    public bool Dash { get; private set; }
    public bool Firing { get; private set; }
    public bool HaveKeyCard { get; private set; }

    public void ActivateDoubleJump() => DoubleJump = true;
    public void ActivateDash() => Dash = true;
    public void ActivateFiring() => Firing = true;
    public void GiveKeyCard() => HaveKeyCard = true;

    void Start()
    {
        //Debug
        //По умолчанию со старта false
        DoubleJump = true;
        Dash = true;
        Firing = true;
        HaveKeyCard = false;
    }
}
