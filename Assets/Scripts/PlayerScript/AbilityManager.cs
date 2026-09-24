using NUnit.Framework.Constraints;
using UnityEngine;

public class AbilityManager : MonoBehaviour
{
    public bool DoubleJump { get; private set; } = false;
    public bool Dash { get; private set; } = false;
    public bool CanFiring { get; private set; } = false;
    public bool HaveKeyCard { get; private set; } = false;

    public void ActivateDoubleJump() => DoubleJump = true;
    public void ActivateDash() => Dash = true;
    public void GiveGun() => CanFiring = true;
    public void GiveKeyCard() => HaveKeyCard = true;

    void Start()
    {
        //Debug
        //По умолчанию со старта false
        DoubleJump = true;
        Dash = false;
        CanFiring = false;
        HaveKeyCard = false;
    }
}
