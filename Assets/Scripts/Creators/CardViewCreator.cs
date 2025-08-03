using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class CardViewCreator : Singleton<CardViewCreator>
{
    [SerializeField] private CardView cardViewPrefab;
    [SerializeField] private List<Transform> slots;
    public Transform parent;
    public Transform parent1;
    public Transform parent2;


    public CardView CreateCardView(Card card, Vector3 position, Quaternion rotation)
    {
        CardView cardView = Instantiate(cardViewPrefab, position, rotation);
        if(TurnManageSystem.state == 0)
        {
            cardView.transform.SetParent(parent);
        }
        else if(TurnManageSystem.state == -1)
        {
            cardView.transform.SetParent(parent1);
        }

        cardView.transform.localScale = Vector3.zero;
        cardView.transform.DOScale(Vector3.one, 0.15f);
        cardView.Setup(card);
        return cardView;
    }

    public CardView ShowEndCardView(Card card, int i)
    {
        Transform slot = slots[i];
        CardView cardView = Instantiate(cardViewPrefab, slot.position, slot.rotation);
        if(TurnManageSystem.state == 2)
        {
            cardView.transform.SetParent(parent2);
        }
        cardView.Setup(card);
        return cardView;
    }

}
