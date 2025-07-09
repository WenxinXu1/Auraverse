using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MixColorAG : GameAction
{
    public int MyIdx { get; set; }
    public List<EnermyView> Targets { get; set; }

    public MixColorAG(int idx, List<EnermyView> targets)
    {
        MyIdx = idx;
        Targets = new(targets);
    }
}
