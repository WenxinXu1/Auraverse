using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AttackHeroAG : GameAction
{
    public EnermyView Attacker {  get; private set; }
    public AttackHeroAG(EnermyView attacker)
    {
        Attacker = attacker;
    }
}
