using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MixColorEffect : Effect
{
    [SerializeField] private int MyIdx;

    public override GameAction GetGameAction(List<EnermyView> targets)
    {
        MixColorAG mixColorAG = new(MyIdx, targets);
        return mixColorAG;
    }
}
