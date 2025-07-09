using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DrawThisCardAG : GameAction
{
    public int SpriteIdx { get; set; }

    public DrawThisCardAG(int idx)
    {
        SpriteIdx = idx;
    }
}
