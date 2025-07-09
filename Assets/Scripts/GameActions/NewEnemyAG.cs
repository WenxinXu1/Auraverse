using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NewEnemyAG : GameAction
{
    public int Amount { get; set; }

    public NewEnemyAG(int amount)
    {
        Amount = amount;
    }
}
