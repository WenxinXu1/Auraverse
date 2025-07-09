using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PerformEffectAG : GameAction
{
    public Effect Effect {  get; set; }

    public List<EnermyView> Targets { get; set; }

    public PerformEffectAG(Effect effect, List<EnermyView> targets)
    {
        Effect = effect;
        Targets = targets == null? null : new(targets);
    }
}
