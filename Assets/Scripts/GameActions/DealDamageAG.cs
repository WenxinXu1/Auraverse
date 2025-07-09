using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DealDamageAG : GameAction
{
    public float Amount { get; set; }
    public List<EnermyView> Targets { get; set; }

    public DealDamageAG(float amount, List<EnermyView> targets)
    {
        Amount = amount;
        Targets = new(targets);
    }

}
