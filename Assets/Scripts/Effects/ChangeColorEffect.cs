using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChangeColorEffect : Effect
{
    [SerializeField] private int MyIdx;

    public override GameAction GetGameAction(List<EnermyView> targets)
    {
        ChangeColorAG changeColorAG = new(MyIdx, targets);
        return changeColorAG;
    }
}
