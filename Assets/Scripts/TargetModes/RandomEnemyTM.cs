using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RandomEnemyTM : TargetMode
{
    public override List<EnermyView> GetTargets()
    {
        EnermyView target = EnermySystem.Instance.Enemies[Random.Range(0, EnermySystem.Instance.Enemies.Count)];
        return new() { target };
    }
}
