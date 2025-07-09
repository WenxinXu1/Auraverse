using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Data/Enemy")]

public class EnermyData : ScriptableObject
{
    [field: SerializeField] public Sprite Image { get; private set; }

    [field: SerializeField] public float Health { get; private set; }

    [field: SerializeField] public float AttackPower { get; private set; }

    [field: SerializeField] public int SpriteIdx { get; private set; }
}
