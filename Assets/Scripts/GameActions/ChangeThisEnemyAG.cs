using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChangeThisEnemyAG : GameAction
{
    public int MyIdx { get; set; }
    public EnermyView Target { get; set; }

    public ChangeThisEnemyAG(int idx, EnermyView target)
    {
        MyIdx = idx;
        Target = target;
    }
}
