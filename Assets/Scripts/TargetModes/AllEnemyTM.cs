using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AllEnemyTM : TargetMode
{
    public override List<EnermyView> GetTargets()
    {
        return new(EnermySystem.Instance.Enemies);
    }
}
