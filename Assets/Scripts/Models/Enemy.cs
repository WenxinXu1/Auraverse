using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy
{
    public string Title => data.name;
    public Sprite Image => data.Image;

    public float Health => data.Health;

    public float AttackPower => data.AttackPower;

    public int SpriteIdx => data.SpriteIdx;

    private readonly EnermyData data;

    public Enemy(EnermyData enermyData)
    {
        data = enermyData;
    }
}
