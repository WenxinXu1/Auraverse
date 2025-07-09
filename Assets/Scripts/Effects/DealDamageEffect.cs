using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DealDamageEffect : Effect
{
    [SerializeField] private int damageAmount;

    public override GameAction GetGameAction(List<EnermyView> targets)
    {
        DealDamageAG dealDamageAG = new(damageAmount, targets);
        return dealDamageAG;
    }
}
