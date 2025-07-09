using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardSetupSystem : MonoBehaviour
{
    [SerializeField] private List<CardData> deckData;
    void Start()
    {
        CardSystem.Instance.Setup(deckData);
        DrawCardAG drawCardAG = new(5);
        ActionSystem.Instance.Perform(drawCardAG);
    }

}
