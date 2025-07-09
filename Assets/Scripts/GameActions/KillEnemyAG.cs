using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KillEnemyAG : GameAction
{
    public EnermyView EnermyView {  get; private set; }
    public KillEnemyAG(EnermyView enermyView)
    {
        EnermyView = enermyView;
    }
}
