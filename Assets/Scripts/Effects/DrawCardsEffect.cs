using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DrawCardsEffect : Effect
{
    [SerializeField] private int drawAmount;
    public override GameAction GetGameAction(List<EnermyView> targets)
    {
        DrawCardAG drawCardAG = new(drawAmount);
        return drawCardAG;
    }
}
