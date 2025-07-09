using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EffectSystem : MonoBehaviour
{
    void OnEnable()
    {
        ActionSystem.AttachPerformer<PerformEffectAG>(PerformEffectPerformer);
    }

    void OnDisable()
    {
        ActionSystem.DetachPerformer<PerformEffectAG>();   
    }

    private IEnumerator PerformEffectPerformer(PerformEffectAG performEffectAG)
    {
        GameAction effectAction = performEffectAG.Effect.GetGameAction(performEffectAG.Targets);
        ActionSystem.Instance.AddReaction(effectAction);
        yield return null;
    }
}
