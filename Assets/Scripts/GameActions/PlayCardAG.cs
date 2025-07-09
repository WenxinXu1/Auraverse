using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayCardAG : GameAction
{
    public EnermyView ManualTarget {  get; private set; }
    public Card Card {  get; set; }

    public PlayCardAG(Card card)
    {
        Card = card;
        ManualTarget = null;
    }

    public PlayCardAG(Card card, EnermyView target)
    {
        Card = card;
        ManualTarget = target;
    }
}
