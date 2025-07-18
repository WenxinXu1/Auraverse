using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChangeColorAG : GameAction
{
    public int MyIdx { get; set; }
    public List<EnermyView> Targets { get; set; }

    public ChangeColorAG(int idx, List<EnermyView> targets)
    {
        MyIdx = idx;
        Targets = new(targets);
    }
}
