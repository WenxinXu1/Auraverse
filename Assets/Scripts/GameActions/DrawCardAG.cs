using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DrawCardAG : GameAction
{
    public int Amount {  get; set; }

    public DrawCardAG(int amount)
    {
        Amount = amount;
    }
}
